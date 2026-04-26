using Final_Project;
using LabProject.BL;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace LabProject.DL
{
    internal class PostDL
    {
        private BL.PostQueue postQueue = new BL.PostQueue();  //BL class jis ma queue ha

        public bool AddPost(string content, string restaurant, int rating)
        {
            if (rating > 5)
            {
                MessageBox.Show("rating must be b/w 1 to 5");
                return false;
            }
            else
            {
                try
                {
                    string query = $@"INSERT INTO Posts (user_id,username, content, resturant_name, rating, Likes)
            VALUES ({UserSession.CurrentUserID},'{UserSession.CurrentUsername}', '{content}', '{restaurant}', {rating},  0);";


                    
                    // Execute query and get the new PostID
                    var result = DatabaseHelper.Instance.getData(query);
                    if (result.Read())
                    {
                        int newPostId = Convert.ToInt32(result[0]);
                        result.Close();


                        string username = UserSession.CurrentUsername;

                        BL.Posts newPost = new BL.Posts();
                        newPost.PostID = newPostId;
                        newPost.Username = username;
                        newPost.Content = content;
                        newPost.Likes = 0;
                        newPost.TimeStamp = DateTime.Now;
                        newPost.resturant = restaurant;
                        newPost.rating = rating;

                        postQueue.Enqueue(newPost);
                        MessageBox.Show("Succesfully posted");
                        return true;

                    }
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding post to database: " + ex.Message);
                    return false;
                }
            }
        }

        public void editPost(int id,string content,int rating,string name)
        {
            if (rating>5 ||rating<0)
            {
                MessageBox.Show("Rating must be b/w 1 to 5");
                return;
            }

            else
            {
                string query = $"UPDATE posts SET  content = '{content}' ,rating = '{rating}', resturant_name='{name}' WHERE post_id='{id}'";

                int rowsAffected = DatabaseHelper.Instance.Update(query);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Post edited successfully");
                }
            }


        }
        
        public void deletePost(int id)
        {
            string queryGet = $"SELECT * FROM posts WHERE post_id = {id}";
            var r = DatabaseHelper.Instance.getData(queryGet);

            if (r.Read())
            {
                BL.Posts p = new BL.Posts();
                p.PostID = id;
                p.Username = r["username"].ToString();
                p.Content = r["content"].ToString();
                p.Likes = Convert.ToInt32(r["Likes"]);
                p.TimeStamp = Convert.ToDateTime(r["TimeStamp"]);
                p.resturant = r["resturant_name"].ToString();
                p.rating = Convert.ToInt32(r["rating"]);

                // Save action for undo
                ActionObject a = new ActionObject();
                a.ActionType = "DELETE";
                a.PostData = p;

                UndoManager.Stack.Push(a);
            }
            r.Close();
            string query = $"DELETE FROM posts WHERE post_id = '{id}'";
            int rowsAffected = DatabaseHelper.Instance.Update(query);
            if (rowsAffected > 0)
            {
                MessageBox.Show("Post deleted successfully!");
            }
            else
            {
                MessageBox.Show("Post does not exist in the database.");
            }
        }
        public void LoadMyPoststoQueue()
        {
            postQueue = new PostQueue(); // Clear existing queue

            string query = $@"
                SELECT p.post_id, u.username, p.content, p.Likes, p.TimeStamp, p.resturant_name, p.rating,p.views
                FROM Posts p
                INNER JOIN Users u ON p.user_id = u.user_id
                WHERE u.username = '{UserSession.CurrentUsername}'
                ORDER BY p.TimeStamp DESC";

            var reader = DatabaseHelper.Instance.getData(query);

            while (reader.Read())
            {
                // Use the constructor with parameters
                BL.Posts post = new BL.Posts(
                    Convert.ToInt32(reader["post_id"]),
                    reader["username"].ToString(),
                    reader["content"].ToString(),
                    Convert.ToInt32(reader["Likes"]),
                    Convert.ToDateTime(reader["TimeStamp"]),
                    reader["resturant_name"].ToString(),
                    Convert.ToInt32(reader["rating"]),
                    Convert.ToInt32(reader["views"])
                );

                postQueue.Enqueue(post);
            }
            reader.Close();
        }

        public void LoadPostsToQueue()
        {
            postQueue = new PostQueue(); // Clear existing queue

            string query = @"
            SELECT p.post_id, u.username, p.content, p.Likes, p.TimeStamp, p.resturant_name, p.rating
            FROM Posts p
            JOIN Users u ON p.user_id = u.user_id
            ORDER BY p.TimeStamp DESC";

            var reader = DatabaseHelper.Instance.getData(query);

            while (reader.Read())
            {
                BL.Posts post = new BL.Posts();

                post.PostID = Convert.ToInt32(reader["post_id"]); 
                post.Username = reader["username"].ToString();
                post.Content = reader["content"].ToString();
                post.Likes = Convert.ToInt32(reader["Likes"]);
                post.TimeStamp = Convert.ToDateTime(reader["TimeStamp"]);
                post.resturant = reader["resturant_name"].ToString();
                post.rating = Convert.ToInt32(reader["rating"]);

                postQueue.Enqueue(post);
            }
            reader.Close();
        }

        // Get the queue for UI display
        public PostQueue GetPostQueue()
        {
            return postQueue;
        }
        public void UpdateLikes(int postId, int likes)
        {
            string query = $"UPDATE Posts SET Likes = {likes} WHERE post_id = {postId}";
            DatabaseHelper.Instance.Update(query);

            string query2 = $@"INSERT INTO likes (user_id,post_id)
            VALUES ({UserSession.CurrentUserID},'{postId}');";

        }
        public void InsertPost(Posts post)
        {
            string query = $@"
            INSERT INTO Posts (post_id, user_id, username, content, resturant_name,
                               rating, Likes, TimeStamp)
            VALUES ({post.PostID}, {post.userid}, '{post.Username}', 
                    '{post.Content}', '{post.resturant}', {post.rating}, 
                    {post.Likes}, '{post.TimeStamp:yyyy-MM-dd HH:mm:ss}')";
            DatabaseHelper.Instance.Update(query);
        }
        public void AddComment(int postId, string comment)
        {
            string query =
                $"INSERT INTO Comments(post_id, comment_text, user_id) VALUES ({postId}, '{comment}', {UserSession.CurrentUserID})";
            DatabaseHelper.Instance.Update(query);
        }
        
    }

}

