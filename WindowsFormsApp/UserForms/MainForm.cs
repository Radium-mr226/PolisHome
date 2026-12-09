using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.UserForms;

namespace WindowsFormsApp.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            FillFields();
        }

        private void FillFields()
        {
            
            var t1 = Program.context.tarifs.FirstOrDefault(p => p.id_tarif == 1);
            var t2 = Program.context.tarifs.FirstOrDefault(p => p.id_tarif == 2);
            var t3 = Program.context.tarifs.FirstOrDefault(p => p.id_tarif == 3);

            textBox1.Text = t1.tarif_cost.ToString();
            textBox2.Text = t1.tarif_defence.ToString();
            var fire1 = t1.is_fire;
            if (fire1) { textBox3.Text = "+"; } else { textBox3.Text = "-"; }
            var water1 = t1.is_water;
            if (water1) { textBox4.Text = "+"; } else textBox4.Text = "-";  
            var steal1 = t1.is_steal;
            if (steal1) textBox5.Text = "+"; else textBox5.Text = "-";
            var nature1 = t1.is_nature;
            if (nature1) { textBox6.Text = "+";} else textBox6.Text = "-";
            textBox7.Text = "нет";
            textBox8.Text = "нет";
            textBox9.Text = "нет";

            textBox10.Text = t2.tarif_cost.ToString();
            textBox11.Text = t2.tarif_defence.ToString();
            var fire2 = t2.is_fire;
            if (fire2) { textBox12.Text = "+"; } else { textBox12.Text = "-"; }
            var water2 = t2.is_water;
            if (water2) { textBox13.Text = "+"; } else textBox13.Text = "-";
            var steal2= t2.is_steal;
            if (steal2) textBox14.Text = "+"; else textBox14.Text = "-";
            var nature2 = t2.is_nature;
            if (nature2) { textBox15.Text = "+"; } else textBox15.Text = "-";
            textBox16.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t2.id_tarif && p.additional_service_id == 1).cost.ToString() ;
            textBox17.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t2.id_tarif && p.additional_service_id == 2).cost.ToString();
            textBox18.Text = "нет";

            textBox19.Text = t3.tarif_cost.ToString();
            textBox20.Text = t3.tarif_defence.ToString();
            var fire3 = t3.is_fire;
            if (fire3) { textBox21.Text = "+"; } else { textBox21.Text = "-"; }
            var water3 = t3.is_water;
            if (water3) { textBox22.Text = "+"; } else textBox22.Text = "-";
            var steal3= t3.is_steal;
            if (steal3) textBox23.Text = "+"; else textBox23.Text = "-";
            var nature3 = t3.is_nature;
            if (nature3) { textBox24.Text = "+"; } else textBox24.Text = "-";
            textBox25.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t3.id_tarif && p.additional_service_id == 1).cost.ToString();
            textBox26.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t3.id_tarif && p.additional_service_id == 2).cost.ToString();
            textBox27.Text = Program.context.servise_in_tarifs.First(p => p.tarif_id == t3.id_tarif && p.additional_service_id == 3).cost.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var calcForm = new CalcForm();
            calcForm.ShowDialog();
        }
    }
}
