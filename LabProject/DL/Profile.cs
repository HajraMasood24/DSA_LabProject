using Final_Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject.DL
{
    internal class Profile
    {
        public void EditProfile( string email,string fullName, string bio,string contact)
        {

            foreach (char c in fullName)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("Name can only contain alphabets and spaces.");
                    return;
                }
            }
            

            if (!email.Contains("@"))
            {
                MessageBox.Show("Email must contain '@'.");
                return;
            }

            if (contact.Length != 11 || !contact.All(char.IsDigit))
            {
                MessageBox.Show("Contact must be exactly 11 digits.");
                return;
            }

            else
            {
                string query = $"UPDATE users SET  bio = '{bio}' ,email = '{email}',contact='{contact}' WHERE username='{UserSession.CurrentUsername}'";

                int rowsAffected = DatabaseHelper.Instance.Update(query);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Profile edited successfully");
                }
            }
                


        }
    }
}
