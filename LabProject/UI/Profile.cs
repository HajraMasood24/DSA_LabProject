using Final_Project;
using LabProject.BL;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LabProject
{
    public partial class Profile : Form
    {
        private UndoStack undoStack = new UndoStack();
        public Profile()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }

        

        private void Profile_Load(object sender, EventArgs e)
        {
            lblUsername.Text = UserSession.CurrentUsername;    // Display in label
            lblemail.Text = UserSession.CurrentEmail;
            lblBio.Text = UserSession.CurrentBio;
        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string email = textBox2.Text;
            string bio = textBox3.Text;
            string contact = textBox4.Text;
            DL.Profile p = new DL.Profile();
            p.EditProfile(email, name, bio, contact);

            UserSession.UpdateProfile(email, name, bio);

            lblUsername.Text = UserSession.CurrentUsername;
            lblemail.Text = UserSession.CurrentEmail;
            lblBio.Text = UserSession.CurrentBio;
            label7.Text = UserSession.CurrentUsername;

            panel2.Visible = false;

            MessageBox.Show("Profile updated successfully!", "Success");
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            NavigationStack.Clear();
            LikeBL.Clear();
            Form1 pr = new Form1();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
            LoadCompleteUserProfile();

        }
        private void LoadCompleteUserProfile()
        {
            try
            {
                string query = $"SELECT username,fullName, email, bio, contact FROM users WHERE username = '{UserSession.CurrentUsername}'";
                var reader = DatabaseHelper.Instance.getData(query);

                if (reader.Read())
                {
                    label7.Text = reader["username"]?.ToString();
                    label12.Text = reader["fullName"]?.ToString();
                    label13.Text = reader["email"]?.ToString();
                    label15.Text = reader["bio"]?.ToString();
                    label14.Text = reader["contact"]?.ToString() ?? "Not provided";
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel4.Visible=false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        

        private void label6_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Home());

        }
        
        private void label17_Click(object sender, EventArgs e)
        {
            NavigateToForm(new PostUI());
        }

        private void label18_Click(object sender, EventArgs e)
        {
            NavigateToForm(new FriendsUI());
        }
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.StartPosition = FormStartPosition.CenterScreen;
            newForm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form previousFormData = NavigationStack.Pop();

            if (previousFormData != null)
            {
                this.Hide();
                previousFormData.Show(); // Show the stored instance
                previousFormData.BringToFront();
            }
            else
            {
                MessageBox.Show("No previous page!");
            }

        }
    }
}
