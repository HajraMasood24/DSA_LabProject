using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject
{
    public partial class signUp : Form
    {
        public signUp()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string email = textBox4.Text;
            string password = textBox2.Text;
            string fullName = textBox3.Text;
            signup sign = new signup();
            sign.SignUp(username, password,email, fullName);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 pr = new Form1();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
            this.Hide();
        }
    }
}
