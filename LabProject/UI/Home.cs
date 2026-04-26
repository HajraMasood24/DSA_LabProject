using Final_Project;
using LabProject.BL;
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
    public partial class Home : Form
    {
        private UndoStack undoStack=new UndoStack();
        private PostService postService = new PostService();
        private BL.PostQueue postQueue;
        private int currentUserId = UserSession.CurrentUserID;

        public Home()
        {
            InitializeComponent();
            LoadPostsIntoQueueFromDB();
            DisplayPostsFromQueue();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 pr = new Form1();
            LikeBL.Clear();
            NavigationStack.Clear();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            NavigateToForm(new PostUI());
        }

        private void label1_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Profile());
        }

        private void LoadPostsIntoQueueFromDB()
        {
            DL.PostDL postDL = new DL.PostDL();
            postDL.LoadPostsToQueue();
            postQueue = postDL.GetPostQueue();

        }

        private void DisplayPostsFromQueue()
        {
            flowLayoutPanel1.Controls.Clear();

            Posts[] posts = postQueue.GetAll(); 
            foreach (Posts post in posts)
            {
                PostControl postControl = new PostControl();
                postControl.SetPostData(post);
                postControl.LikeClicked += PostControl_LikeClicked;
                postControl.ViewClicked += PostControl_ViewClicked;
                postControl.CommentClicked += PostControl_CommentClicked;

                flowLayoutPanel1.Controls.Add(postControl);
            }
        }

        private void PostControl_LikeClicked(object sender, Posts post)
        {
            postService.LikePost(post, currentUserId);

        }

        private void PostControl_CommentClicked(object sender, Posts post)
        {

        }
        private void PostControl_ViewClicked(object sender, Posts post)
        {
            postService.ViewPost(post, currentUserId);
        }
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DL.PostDL postDL = new DL.PostDL();
            postDL.LoadPostsToQueue();
            postQueue = postDL.GetPostQueue();
            DisplayPostsFromQueue();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Home pr = new Home();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
            this.Hide();
        }
        public void RefreshFeed()
        {
            LoadPostsIntoQueueFromDB();
            DisplayPostsFromQueue();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Posts[] posts = postQueue.GetAll();

            // Selection Sort by likes in descending order
            for (int i = 0; i < posts.Length - 1; i++)
            {
                int maxIndex = i;
                for (int j = i + 1; j < posts.Length; j++)
                {
                    if (posts[j].rating > posts[maxIndex].rating)
                    {
                        maxIndex = j;
                    }
                }

                // Swap with maximum element
                Posts temp = posts[maxIndex];
                posts[maxIndex] = posts[i];
                posts[i] = temp;
            }

            // Clear and display sorted posts
            flowLayoutPanel1.Controls.Clear();
            foreach (Posts post in posts)
            {
                PostControl postControl = new PostControl();
                postControl.SetPostData(post);
                postControl.LikeClicked += PostControl_LikeClicked;
                postControl.ViewClicked += PostControl_ViewClicked;
                postControl.CommentClicked += PostControl_CommentClicked;
                flowLayoutPanel1.Controls.Add(postControl);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a restaurant name to search.");
                return;
            }

            string searchRestaurant = textBox1.Text.Trim();

            // Get all posts from queue
            Posts[] posts = postQueue.GetAll();

            // Linear Search - filter posts by restaurant name
            List<Posts> filteredPosts = new List<Posts>();

            for (int i = 0; i < posts.Length; i++)
            {
                if (posts[i].resturant.Equals(searchRestaurant, StringComparison.OrdinalIgnoreCase))
                {
                    filteredPosts.Add(posts[i]);
                }
            }

            if (filteredPosts.Count == 0)
            {
                MessageBox.Show($"No posts found for restaurant: {searchRestaurant}");
                return;
            }

            // Clear and display filtered posts
            flowLayoutPanel1.Controls.Clear();
            foreach (Posts post in filteredPosts)
            {
                PostControl postControl = new PostControl();
                postControl.SetPostData(post);
                postControl.LikeClicked += PostControl_LikeClicked;
                postControl.ViewClicked += PostControl_ViewClicked;
                postControl.CommentClicked += PostControl_CommentClicked;
                flowLayoutPanel1.Controls.Add(postControl);
            }

            MessageBox.Show($"Found {filteredPosts.Count} posts for {searchRestaurant}");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (UndoManager.Stack.Count == 0)
            {
                MessageBox.Show("Nothing to undo!");
                return;
            }

            ActionObject action = UndoManager.Stack.Pop();
            UndoAction(action);
            RefreshFeed(); // Refresh to show updated counts
        }

        private void UndoAction(ActionObject action)
        {
            switch (action.ActionType)
            {
                case "LIKE":
                    // Undo like - unlike the post
                    string unlikeQuery = $@"DELETE FROM likes 
                                      WHERE user_id = {action.CurrentUserID} AND post_id = {action.PostData.PostID}";
                    string updateLikeQuery = $"UPDATE Posts SET Likes = {action.PostData.Likes} WHERE post_id = {action.PostData.PostID}";
                    DatabaseHelper.Instance.Update(unlikeQuery);
                    DatabaseHelper.Instance.Update(updateLikeQuery);
                    MessageBox.Show("Like undone!");
                    break;

                case "UNLIKE":
                    // Undo unlike - like the post again
                    string likeQuery = $"INSERT INTO likes (user_id, post_id) VALUES ({action.CurrentUserID}, {action.PostData.PostID})";
                    string updateUnlikeQuery = $"UPDATE Posts SET Likes = {action.PostData.Likes} WHERE post_id = {action.PostData.PostID}";
                    DatabaseHelper.Instance.Update(likeQuery);
                    DatabaseHelper.Instance.Update(updateUnlikeQuery);
                    MessageBox.Show("Unlike undone!");
                    break;

                case "VIEW":
                    // Undo view - remove the view
                    string unviewQuery = $@"DELETE FROM views 
                                      WHERE user_id = {action.CurrentUserID} AND post_id = {action.PostData.PostID}
                                      ORDER BY TimeStamp DESC LIMIT 1";
                    string updateViewQuery = $"UPDATE Posts SET Views = {action.PostData.views} WHERE post_id = {action.PostData.PostID}";
                    DatabaseHelper.Instance.Update(unviewQuery);
                    DatabaseHelper.Instance.Update(updateViewQuery);
                    MessageBox.Show("View undone!");
                    break;

                case "UNVIEW":
                    // Undo unview - add the view back
                    string viewQuery = $"INSERT INTO views (user_id, post_id) VALUES ({action.CurrentUserID}, {action.PostData.PostID})";
                    string updateUnviewQuery = $"UPDATE Posts SET Views = {action.PostData.views} WHERE post_id = {action.PostData.PostID}";
                    DatabaseHelper.Instance.Update(viewQuery);
                    DatabaseHelper.Instance.Update(updateUnviewQuery);
                    MessageBox.Show("Unview undone!");
                    break;
            }
        }

        private void label2_Click(object sender, EventArgs e)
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
        private void button5_Click(object sender, EventArgs e)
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
