using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject
{
    public static class UserSession
    {
        public static int CurrentUserID { get; set; }
        public static string CurrentUsername { get; set; }
        public static string CurrentEmail { get; set; }
        public static string CurrentFullName { get; set; }
        public static string CurrentBio { get; set; }



        public static void Login(int userId, string username, string email, string fullName = "", string Bio="")
        {
            CurrentUserID = userId;
            CurrentUsername = username;
            CurrentEmail = email;
            CurrentFullName = fullName;
            CurrentBio = Bio;
            
        }

        public static void Logout()
        {
            CurrentUserID = 0;
            CurrentUsername = string.Empty;
            CurrentEmail = string.Empty;
            CurrentFullName = string.Empty;
            CurrentBio= string.Empty;
        }

        public static void UpdateProfile(string email, string fullName, string bio)
        {
            CurrentEmail = email;
            CurrentFullName = fullName;
            CurrentBio = bio;
        }
    }
}

