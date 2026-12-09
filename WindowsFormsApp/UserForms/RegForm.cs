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
    public partial class RegForm : Form
    {
        public RegForm()
        {
            InitializeComponent();
            dateTimePicker1.MaxDate = DateTime.Today;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if( textBox1.Text != string.Empty 
                    && textBox2.Text != string.Empty
                    && textBox3.Text != string.Empty
                    && textBox4.Text != string.Empty
                    && textBox5.Text != string.Empty
                    && textBox6.Text != string.Empty
                    && textBox7.Text != string.Empty
                    && maskedTextBox1.MaskCompleted 
                    && maskedTextBox2.MaskCompleted
                    && maskedTextBox3.MaskCompleted)
                {
                    
                    var user = new users
                    {
                        surname = textBox3.Text,
                        name = textBox4.Text,
                        last_name = textBox5.Text,
                        birthday = dateTimePicker1.Value,
                        passport_number = maskedTextBox2.Text,
                        passport_series = maskedTextBox1.Text,
                        phone_number = maskedTextBox3.Text,
                        login = textBox1.Text,
                        password = textBox2.Text,
                        address_reg = textBox6.Text,
                        email = textBox7.Text
                    };
                    Program.context.users.Add(user);
                    Program.context.SaveChanges();
                    MessageBox.Show("Вы успешно зарегистрировались");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Заполните все поля");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
