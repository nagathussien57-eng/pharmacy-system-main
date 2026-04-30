using pharmacy_system;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace oop_project
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password = "12345";

            if (textBox1.Text == password)
            {
                this.Hide();
                Medicine_Form main = new Medicine_Form();
                main.Show();
            }
            else
            {
                MessageBox.Show("Wrong Password ❌");
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
    
}
