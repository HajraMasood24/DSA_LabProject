using LabProject.DL;
using LabProject.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace LabProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            signUp s = new signUp();
            s.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
            s.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            LoginCRUD l = new LoginCRUD();
            User userInfo = l.LogIn(username, password);  // Now stores User object instead of string

            if (userInfo != null)  
            {
                // Store user info in global session
                UserSession.Login(
                    userInfo.UserID,
                    userInfo.Username,
                    userInfo.Email,
                    userInfo.FullName,
                    userInfo.Bio

                );

                Profile pr = new Profile();
                pr.StartPosition = FormStartPosition.CenterScreen;
                pr.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Login failed!");
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            ForgetPassword pr = new ForgetPassword();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
            this.Hide();
        }
    }
}
