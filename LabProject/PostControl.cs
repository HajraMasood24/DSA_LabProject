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
using System.Xml.Linq;

namespace LabProject
{
    public partial class PostControl : UserControl
    {
        public event EventHandler<Posts> LikeClicked;
        public event EventHandler<Posts> CommentClicked;
        public event EventHandler<Posts> ViewClicked;
        public Posts CurrentPost { get; set; }



        public PostControl()
        {
            InitializeComponent();
        }
        

        
        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void lblResturant_Click(object sender, EventArgs e)
        {

        }

        

        public void SetPostData(Posts post)
        {
            CurrentPost = post;

            lblUsername.Text = post.Username;
            
            lblResturant.Text = $"🏢 {post.resturant}";
            lblRating.Text = $"⭐ {post.rating}/5";
            txtContent.Text = post.Content;
            btnLike.Text = $"❤️ Like ({post.Likes})";
            btnComment.Text = $"Comment";
            btnView.Text = $"View";
            UpdateInteractionButtons();
        }
        private void UpdateInteractionButtons()
        {
            // Update like button text and color based on current state
            if (CurrentPost.IsLikedByCurrentUser)
            {
                btnLike.Text = "❤️ Unlike";
                btnLike.BackColor = Color.LightCoral;
            }
            else
            {
                btnLike.Text = "🤍 Like";
                btnLike.BackColor = Color.White;
            }

            // Update view button text and color based on current state
            if (CurrentPost.IsViewedByCurrentUser)
            {
                btnView.Text = "👁️ Unview";
                btnView.BackColor = Color.LightBlue;
            }
            else
            {
                btnView.Text = "👁️ View";
                btnView.BackColor = Color.White;
            }

            lblLikeCount.Text = $" {CurrentPost.Likes} Likes";
            lblViewCount.Text = $" {CurrentPost.views} Views";

            // Update counts
            btnLike.Text = $"🤍";
            btnView.Text = $"👁️:";
        }


       
        

        private void btnLike_Click_1(object sender, EventArgs e)
        {
            LikeClicked?.Invoke(this, CurrentPost);
            UpdateInteractionButtons();
            
        }

        private void btnComment_Click_1(object sender, EventArgs e)
        {
            CommentClicked?.Invoke(this, CurrentPost);
            panel1.Visible = true;

        }
        private void btnView_Click(object sender, EventArgs e)
        {
            ViewClicked?.Invoke(this, CurrentPost);
            UpdateInteractionButtons();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            
            string commentText = txtCommentbox.Text.Trim();
            if (string.IsNullOrEmpty(commentText))
            {
                MessageBox.Show("Comment cannot be empty!");
                return;
            }

            // Call BL method to save comment
            DL.PostDL comment = new DL.PostDL();
            comment.AddComment(CurrentPost.PostID, commentText);

            MessageBox.Show("Comment added!");
           

            txtCommentbox.Text = "";          // clear textbox
            panel1.Visible = false;
        }
    }
}
