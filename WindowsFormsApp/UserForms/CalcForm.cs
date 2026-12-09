using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp.UserForms
{
    public partial class CalcForm : Form
    {
        public CalcForm()
        {
            InitializeComponent();
            var tarif = Program.context.tarifs.ToList();
            tarif.Insert(0, new Models.tarifs { id_tarif = 0, tarif_name = "Выберите тариф" });

            comboBox1.DataSource = tarif;
            comboBox1.DisplayMember= "tarif_name";
            comboBox1.ValueMember = "id_tarif";
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox7.Text = string.Empty;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            try
            {

                if (comboBox1.SelectedIndex != 0 ) 
                {
                    
                    if (comboBox1.SelectedIndex == 1)
                    {
                        var t1 = Program.context.tarifs.FirstOrDefault(p => p.id_tarif == 1);
                        checkBox1.Checked = false;
                        checkBox2.Checked = false;
                        checkBox3.Checked = false;
                        checkBox1.Enabled = false;
                        checkBox2.Enabled = false;
                        checkBox3.Enabled = false;
                        
                        textBox1.Text = t1.tarif_cost.ToString();
                        textBox2.Text = t1.tarif_defence.ToString();
                        textBox6.Text = t1.tarif_cost.ToString();
                        textBox7.Text = t1.tarif_defence.ToString();
                    }
                    else if(comboBox1.SelectedIndex == 2)
                    {
                        var t2 = Program.context.tarifs.FirstOrDefault(p => p.id_tarif == 2);
                        checkBox1.Checked = false;
                        checkBox2.Checked = false;
                        checkBox3.Checked = false;
                        checkBox1.Enabled = true;
                        checkBox2.Enabled = true;
                        checkBox3.Enabled = false;

                        textBox1.Text = t2.tarif_cost.ToString();
                        textBox2.Text = t2.tarif_defence.ToString() ;

                        if (checkBox1.Checked) textBox3.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t2.id_tarif && p.additional_service_id == 1).cost.ToString();
                        else textBox3.Text = string.Empty;
                        if (checkBox2.Checked) textBox4.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t2.id_tarif && p.additional_service_id == 2).cost.ToString();
                        else textBox4.Text = string.Empty;
                        textBox6.Text = CalcTotalCost().ToString() ;
                        textBox7.Text = t2.tarif_defence.ToString();
                    }
                    else
                    {
                        checkBox1.Checked = false;
                        checkBox2.Checked = false;
                        checkBox3.Checked = false;
                        checkBox1.Enabled = true;
                        checkBox2.Enabled = true;
                        checkBox3.Enabled = true;
                        var t3 = Program.context.tarifs.FirstOrDefault(p => p.id_tarif == 3);
                        textBox1.Text = t3.tarif_cost.ToString();
                        textBox2.Text = t3.tarif_defence.ToString();
                        if (checkBox1.Checked) textBox3.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t3.id_tarif && p.additional_service_id == 1).cost.ToString();
                        else textBox3.Text = string.Empty;
                        if (checkBox2.Checked) textBox4.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t3.id_tarif && p.additional_service_id == 2).cost.ToString();
                        else textBox4.Text = string.Empty;
                        if (checkBox3.Checked) textBox5.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t3.id_tarif && p.additional_service_id == 3).cost.ToString();
                        else textBox5.Text = string.Empty;
                        textBox6.Text = CalcTotalCost().ToString();
                        textBox7.Text = t3.tarif_defence.ToString();
                    }
                }
                
            }
            catch( Exception ex) { MessageBox.Show(ex.Message); }
        }

        private decimal CalcTotalCost()
        {
            try
            {
                if (comboBox1.SelectedIndex != 0 && comboBox2.SelectedIndex != 0)
                {
                    decimal totalCost = 0;
                    decimal tech = 0;
                    decimal yurist = 0;
                    decimal master = 0;
                    int duration = 0;
                    var t = Program.context.tarifs.First(p => p.id_tarif == (int)comboBox1.SelectedValue);
                    if (t != null)
                    {
                        if (checkBox1.Checked)
                        {
                            var s1 = Program.context.servise_in_tarifs.First(p => p.tarif_id == t.id_tarif && p.additional_service_id == 1);
                            if (s1 != null) { tech = s1.cost; }
                        }
                        if (checkBox2.Checked)
                        {
                            var s2 = Program.context.servise_in_tarifs.First(p => p.tarif_id == t.id_tarif && p.additional_service_id == 2);
                            if (s2 != null) { yurist = s2.cost; }
                        }
                        if (checkBox3.Checked)
                        {
                            var s3 = Program.context.servise_in_tarifs.First(p => p.tarif_id == t.id_tarif && p.additional_service_id == 3);
                            if (s3 != null) { master = s3.cost; }
                        }
                        totalCost = t.tarif_cost + yurist + tech + master;
                        switch (comboBox2.SelectedIndex)
                        {
                            case 0:
                                duration = 0;
                                break;
                            case 1:
                                duration = 1;
                                break;
                            case 2:
                                duration = 3;
                                break;
                            case 3:
                                duration = 6;
                                break;
                            case 4:
                                duration = 12;
                                break;
                            default: break;
                        }
                        totalCost *= duration;
                        if (duration == 12)
                            totalCost = totalCost - totalCost * (decimal)0.1;
                    }
                    textBox6.Text = totalCost.ToString();
                    return totalCost;
                }
                else
                {
                    return 0;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return 0;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CompareForm compareForm = new CompareForm();
            compareForm.ShowDialog();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalcTotalCost();
        }

        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            CalcTotalCost();
            UpdateServiceFields();
        }

        private void UpdateServiceFields()
        {
            try
            {
                if (comboBox1.SelectedIndex == 0) return;

                int tarifIndex = comboBox1.SelectedIndex;
                int tarifId = tarifIndex;

                if (tarifIndex == 1)
                {
                    textBox3.Text = string.Empty;
                    textBox4.Text = string.Empty;
                    textBox5.Text = string.Empty;
                }
                else if (tarifIndex == 2)
                {
                    if (checkBox1.Checked)
                        textBox3.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == tarifId && p.additional_service_id == 1).cost.ToString();
                    else
                        textBox3.Text = string.Empty;

                    if (checkBox2.Checked)
                        textBox4.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == tarifId && p.additional_service_id == 2).cost.ToString();
                    else
                        textBox4.Text = string.Empty;

                    textBox5.Text = string.Empty;
                }
                else if (tarifIndex == 3)
                {
                    if (checkBox1.Checked)
                        textBox3.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == tarifId && p.additional_service_id == 1).cost.ToString();
                    else
                        textBox3.Text = string.Empty;

                    if (checkBox2.Checked)
                        textBox4.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == tarifId && p.additional_service_id == 2).cost.ToString();
                    else
                        textBox4.Text = string.Empty;

                    if (checkBox3.Checked)
                        textBox5.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == tarifId && p.additional_service_id == 3).cost.ToString();
                    else
                        textBox5.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    MessageBox.Show("Выберите тариф");
                    return;
                }    
                if (comboBox2.SelectedIndex == 0)
                {
                    MessageBox.Show("Выберите продолжительность");
                    return;
                }
                decimal tech = 0;
                decimal yurist = 0;
                decimal master = 0;
                int duration = 0;
                var t = Program.context.tarifs.First(p => p.id_tarif == (int)comboBox1.SelectedValue);
                if (t != null)
                {
                    if (checkBox1.Checked)
                    {
                        var s1 = Program.context.servise_in_tarifs.First(p => p.tarif_id == t.id_tarif && p.additional_service_id == 1);
                        if (s1 != null) { tech = s1.cost; }
                    }
                    if (checkBox2.Checked)
                    {
                        var s2 = Program.context.servise_in_tarifs.First(p => p.tarif_id == t.id_tarif && p.additional_service_id == 2);
                        if (s2 != null) { yurist = s2.cost; }
                    }
                    if (checkBox3.Checked)
                    {
                        var s3 = Program.context.servise_in_tarifs.First(p => p.tarif_id == t.id_tarif && p.additional_service_id == 3);
                        if (s3 != null) { master = s3.cost; }
                    }
                    switch (comboBox2.SelectedIndex)
                    {
                        case 0:
                            duration = 0;
                            break;
                        case 1:
                            duration = 1;
                            break;
                        case 2:
                            duration = 3;
                            break;
                        case 3:
                            duration = 6;
                            break;
                        case 4:
                            duration = 12;
                            break;
                        default: break;
                    }

                }

                CompareItems item = new CompareItems
                {
                    id_tarif = t.id_tarif,
                    tarif_name = t.tarif_name,
                    totalCost = CalcTotalCost(),
                    tech = tech,
                    master = master,
                    yurist = yurist,
                    duration = duration
                };
                CompareStorage.Items.Add(item);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            CalcTotalCost();
            UpdateServiceFields();
        }
    }
}
