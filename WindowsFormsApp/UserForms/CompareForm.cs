using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.CustomUserControl;

namespace WindowsFormsApp.UserForms
{
    public partial class CompareForm : Form
    {
        private bool is_desc = true;
        public CompareForm()
        {
            InitializeComponent();
            
            FillList();
        }

        private void FillList()
        {
            var tarifs = CompareStorage.Items.ToList();
            foreach ( var item in tarifs )
            {
                flowLayoutPanel1.Controls.Add(new CompareItem(item));
            }
        }

        public void ReFillList()
        {
            flowLayoutPanel1.Controls.Clear();
            FillList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (is_desc) CompareStorage.Items = CompareStorage.Items.OrderBy(p => p.totalCost).ToList();
            else CompareStorage.Items = CompareStorage.Items.OrderByDescending(p => p.totalCost).ToList();
            is_desc = !is_desc;
            ReFillList();
        }
    }
}
