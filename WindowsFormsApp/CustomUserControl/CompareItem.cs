using System;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp.UserForms;

namespace WindowsFormsApp.CustomUserControl
{
    public partial class CompareItem : UserControl
    {
        private CompareItems _item;
        public CompareItem(CompareItems item)
        {
            InitializeComponent();
            _item = item;
            fillFields();
        }

        private void fillFields()
        {
            textBox1.Text = _item.tarif_name;
            textBox2.Text = Program.context.tarifs.First(p=>p.id_tarif == _item.id_tarif).tarif_cost.ToString();
            if (_item.tech == 0) textBox3.Text = "нет";
            else textBox3.Text = _item.tech.ToString();
            if (_item.master == 0) textBox4.Text = "нет";
            else textBox4.Text = _item.master.ToString();
            if (_item.yurist == 0) textBox5.Text = "нет";
            else textBox5.Text = _item.yurist.ToString();
            textBox6.Text = _item.duration.ToString();
            textBox7.Text = _item.totalCost.ToString();
            textBox8.Text = Program.context.tarifs.First(p=> p.id_tarif == _item.id_tarif).tarif_defence.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CompareStorage.Items.Remove(_item);
            CompareForm compareForm = this.FindForm() as CompareForm;
            compareForm.ReFillList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AuthForm authForm  = new AuthForm(_item);
            authForm.ShowDialog();
        }
    }
}
