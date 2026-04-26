using LabProject.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.BL
{
    public class Posts
    {
        public int PostID { get; set; }
        public int userid {  get; set; }
        public string Username { get; set; }
        public string Content {  get; set; }
        public int Likes {  get; set; }
        public int views {  get; set; }
        public DateTime TimeStamp {  get; set; }
        public string resturant {  get; set; }
        public int rating {  get; set; }
        public bool IsLikedByCurrentUser { get; set; } 
        public bool IsViewedByCurrentUser { get; set; }
        public Posts()
        {
            
        }
        public Posts(int postId, string username, string content, int likes,DateTime TimeStamp,  string resturant, int rating ,int views  )
        {
            PostID = postId;
            Username = username;
            Content = content;
            Likes = likes;
            this.TimeStamp = TimeStamp;
            this.resturant = resturant;
            this.rating = rating;
            this.views = views;
        }
        
    }

    
}
