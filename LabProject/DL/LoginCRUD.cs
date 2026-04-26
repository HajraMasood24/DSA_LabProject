using Final_Project;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject.DL
{
    internal class LoginCRUD
    {
        public User LogIn(string username, string password)  
        {
            string query = $"SELECT * FROM users WHERE username = '{username}'";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.Read())
            {
                string storedHash = reader["password_hash"].ToString();
                int userId = Convert.ToInt32(reader["user_id"]);  // Extract user_id from reader
                string email = reader["email"].ToString(); // Get email from current reader
                string fullName = reader["fullName"].ToString();
                string bio= reader["bio"].ToString();

                if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                {
                    reader.Close();


                    return new User
                    {
                        UserID = userId,
                        Username = username,
                        Email = email,
                        FullName = fullName,
                        Bio = bio
                    };
                }
                else
                {
                    reader.Close();
                    MessageBox.Show("Invalid password.");
                    return null;  
                }
            }
            else
            {
                MessageBox.Show("User not found.");
                return null;  
            }
        }
        private int currentUserId = 0;
            public int GetUserID(string username, string password)
            {
                string query = $"SELECT user_id FROM users WHERE username = '{username}';";
                var reader = DatabaseHelper.Instance.getData(query);
                if (reader != null && reader.Read())
                {
                    currentUserId = reader.GetInt32(0);
                    return currentUserId;
                }
                return 0;
            }

        }
    
}
