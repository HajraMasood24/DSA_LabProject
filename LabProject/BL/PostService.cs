using LabProject.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project;

namespace LabProject.BL
{
    internal class PostService
    {
        private PostDL postDL = new PostDL();
       

    public bool LikePost(Posts post, int currentUserId)
    {
        try
        {
            // Check if user already liked this post
            string checkQuery = $"SELECT COUNT(*) FROM likes WHERE user_id = {currentUserId} AND post_id = {post.PostID}";
            int alreadyLiked = DatabaseHelper.Instance.GetScalarValue(checkQuery);
            
            if (alreadyLiked > 0)
            {
                // User already liked - unlike the post
                return UnlikePost(post, currentUserId);
            }
            else
            {
                // User hasn't liked - like the post
                return AddLike(post, currentUserId);
            }
        }
        catch (Exception ex)
        {
            
            return false;
        }
    }
    
    private bool AddLike(Posts post, int currentUserId)
    {
        // Store action for undo
        ActionObject action = new ActionObject
        {
            ActionType = "LIKE",
            PostData = new Posts 
            { 
                PostID = post.PostID,
                Likes = post.Likes,
                IsLikedByCurrentUser = false
            },
            CurrentUserID = currentUserId
        };
        UndoManager.Stack.Push(action);
        
        // Add like to database
        string insertQuery = $"INSERT INTO likes (user_id, post_id) VALUES ({currentUserId}, {post.PostID})";
        string updateQuery = $"UPDATE Posts SET Likes = Likes + 1 WHERE post_id = {post.PostID}";
        
        DatabaseHelper.Instance.Update(insertQuery);
        DatabaseHelper.Instance.Update(updateQuery);
        
        // Update post object
        post.Likes++;
        post.IsLikedByCurrentUser = true;

        return true;
    }
    
    private bool UnlikePost(Posts post, int currentUserId)
    {
        // Store action for undo
        ActionObject action = new ActionObject
        {
            ActionType = "UNLIKE",
            PostData = new Posts 
            { 
                PostID = post.PostID,
                Likes = post.Likes,
                IsLikedByCurrentUser = true
            },
            CurrentUserID = currentUserId
        };
        UndoManager.Stack.Push(action);
        
        // Remove like from database
        string deleteQuery = $"DELETE FROM likes WHERE user_id = {currentUserId} AND post_id = {post.PostID}";
        string updateQuery = $"UPDATE Posts SET Likes = Likes - 1 WHERE post_id = {post.PostID}";
        
        DatabaseHelper.Instance.Update(deleteQuery);
        DatabaseHelper.Instance.Update(updateQuery);
        
        // Update post object
        post.Likes--;
        post.IsLikedByCurrentUser = false;

        return true;
    }
    
    public bool ViewPost(Posts post, int currentUserId)
    {
        try
        {
            // Check if user already viewed this post recently (within last hour)
            string checkQuery = $@"SELECT COUNT(*) FROM views 
                                WHERE user_id = {currentUserId} AND post_id = {post.PostID} 
                                AND TimeStamp > DATE_SUB(NOW(), INTERVAL 1 HOUR)";
            int alreadyViewed = DatabaseHelper.Instance.GetScalarValue(checkQuery);
            
            if (alreadyViewed > 0)
            {
                // User already viewed - unview (remove recent view)
                return UnviewPost(post, currentUserId);
            }
            else
            {
                // User hasn't viewed - add view
                return AddView(post, currentUserId);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error viewing post: {ex.Message}");
            return false;
        }
    }
    
    private bool AddView(Posts post, int currentUserId)
    {
        // Store action for undo
        ActionObject action = new ActionObject
        {
            ActionType = "VIEW",
            PostData = new Posts 
            { 
                PostID = post.PostID,
                views = post.views,
                IsViewedByCurrentUser = false
            },
            CurrentUserID = currentUserId
        };
        UndoManager.Stack.Push(action);
        
        // Add view to database
        string insertQuery = $"INSERT INTO views (user_id, post_id) VALUES ({currentUserId}, {post.PostID})";
        string updateQuery = $"UPDATE Posts SET Views = Views + 1 WHERE post_id = {post.PostID}";
        
        DatabaseHelper.Instance.Update(insertQuery);
        DatabaseHelper.Instance.Update(updateQuery);
        
        // Update post object
        post.views++;
        post.IsViewedByCurrentUser = true;

        return true;
    }
    
    private bool UnviewPost(Posts post, int currentUserId)
    {
        // Store action for undo
        ActionObject action = new ActionObject
        {
            ActionType = "UNVIEW",
            PostData = new Posts 
            { 
                PostID = post.PostID,
                views = post.views,
                IsViewedByCurrentUser = true
            },
            CurrentUserID = currentUserId
        };
        UndoManager.Stack.Push(action);
        
        // Remove recent view from database
        string deleteQuery = $@"DELETE FROM views 
                              WHERE user_id = {currentUserId} AND post_id = {post.PostID} 
                              AND TimeStamp > DATE_SUB(NOW(), INTERVAL 1 HOUR)
                              ORDER BY TimeStamp DESC LIMIT 1";
        string updateQuery = $"UPDATE Posts SET Views = Views - 1 WHERE post_id = {post.PostID}";
        
        DatabaseHelper.Instance.Update(deleteQuery);
        DatabaseHelper.Instance.Update(updateQuery);
        
        // Update post object
        post.views--;
        post.IsViewedByCurrentUser = false;

        return true;
    
    
        }
        public void LoadUserInteractions(Posts post, int currentUserId)
        {
            // Check if current user liked this post
            string likeQuery = $"SELECT COUNT(*) FROM likes WHERE user_id = {currentUserId} AND post_id = {post.PostID}";
            int isLiked = DatabaseHelper.Instance.GetScalarValue(likeQuery);
            post.IsLikedByCurrentUser = isLiked > 0;

            // Check if current user viewed this post recently
            string viewQuery = $@"SELECT COUNT(*) FROM views 
                            WHERE user_id = {currentUserId} AND post_id = {post.PostID} 
                            AND TimeStamp > DATE_SUB(NOW(), INTERVAL 1 HOUR)";
            int isViewed = DatabaseHelper.Instance.GetScalarValue(viewQuery);
            post.IsViewedByCurrentUser = isViewed > 0;
        }
    }
}
