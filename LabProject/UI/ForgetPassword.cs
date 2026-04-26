using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject.UI
{
    public partial class ForgetPassword : Form
    {
        public ForgetPassword()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 pr = new Form1();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username=textBox1.Text;
            string password=textBox4.Text;
            string email=textBox2.Text;
            signup sign = new signup();
            sign.ForgetPassword(username, email, password);

        }
    }
}
