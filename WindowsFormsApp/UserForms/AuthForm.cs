using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.Models;

namespace WindowsFormsApp.UserForms
{
    public partial class AuthForm : Form
    {
        private CompareItems _item;
        public AuthForm(CompareItems item)
        {
            InitializeComponent();
            _item = item;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != string.Empty)
                {
                    var user = Program.context.users.First(p => p.login == textBox1.Text && p.password == textBox2.Text);

                    if (user != null)
                    {
                        contracts contracts = new contracts
                        {
                            tarif_id = _item.id_tarif,
                            user_id = user.id_user,
                            contract_date = DateTime.Today,
                            during = _item.duration,
                            total_cost = _item.totalCost
                        };
                        Program.context.contracts.Add(contracts);
                        Program.context.SaveChanges();
                        MessageBox.Show("Договор заключен");
                    }
                    else
                    {
                        MessageBox.Show("Логин или пароль неверный");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Введите логин и пароль");
                }
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RegForm regForm = new RegForm();
            regForm.ShowDialog();
        }
    }
}
