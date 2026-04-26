using Final_Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject
{
    internal class signup
    {
        public void SignUp(string name, string password, string email, string fullName)
        {
            string checkQuery = $"SELECT COUNT(*) FROM users WHERE email = '{email}'";

            int itemExists = DatabaseHelper.Instance.GetScalarValue(checkQuery);

            if (itemExists > 0)
            {
                MessageBox.Show("Email already exists! Cannot add again.");
            }
            else
            {
                foreach (char c in fullName)
                {
                    if (!char.IsLetter(c) && c != ' ')
                    {
                        MessageBox.Show("Name can only contain alphabets and spaces.");
                        return;
                    }
                }
                if (password.Length < 8 )
                {
                    MessageBox.Show("Password must have at least 8 char.");
                    return;
                }


                if (!email.Contains("@"))
                {
                    MessageBox.Show("Email must contain '@'.");
                    return;
                }


                else
                {
                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
                    

                    string query = $"INSERT INTO users (username, email, password_hash,fullName) VALUES ('{name}', '{email}','{hashedPassword}','{fullName}')";
                    int rowsAffected = DatabaseHelper.Instance.Update(query);
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("You have signed up successfully");
                    }
                }
            }
        }
        public void ForgetPassword(string name, string email, string password)
        {

            if (password.Length < 8)
            {
                MessageBox.Show("Password must have at least 8 char.");
                return;
            }

            else
            {
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
             

                string query = $"UPDATE users SET  password_hash = '{hashedPassword}' WHERE email = '{email}' && username='{name}'";

                int rowsAffected = DatabaseHelper.Instance.Update(query);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Information Updated successfully");
                }
            }
        }
    }
}
