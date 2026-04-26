namespace LabProject
{
    partial class PostControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblResturant = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.txtContent = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnLike = new System.Windows.Forms.Button();
            this.btnComment = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtCommentbox = new System.Windows.Forms.TextBox();
            this.btnsubmit = new System.Windows.Forms.Button();
            this.lblLikeCount = new System.Windows.Forms.Label();
            this.lblViewCount = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(84, 91);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(51, 20);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "label1";
            this.lblUsername.Click += new System.EventHandler(this.lblUsername_Click);
            // 
            // lblResturant
            // 
            this.lblResturant.AutoSize = true;
            this.lblResturant.Location = new System.Drawing.Point(84, 158);
            this.lblResturant.Name = "lblResturant";
            this.lblResturant.Size = new System.Drawing.Size(51, 20);
            this.lblResturant.TabIndex = 1;
            this.lblResturant.Text = "label1";
            this.lblResturant.Click += new System.EventHandler(this.lblResturant_Click);
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Location = new System.Drawing.Point(428, 158);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(51, 20);
            this.lblRating.TabIndex = 2;
            this.lblRating.Text = "label1";
            // 
            // txtContent
            // 
            this.txtContent.Location = new System.Drawing.Point(88, 213);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.Size = new System.Drawing.Size(417, 96);
            this.txtContent.TabIndex = 3;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // btnLike
            // 
            this.btnLike.Location = new System.Drawing.Point(109, 360);
            this.btnLike.Name = "btnLike";
            this.btnLike.Size = new System.Drawing.Size(75, 31);
            this.btnLike.TabIndex = 5;
            this.btnLike.Text = "button1";
            this.btnLike.UseVisualStyleBackColor = true;
            this.btnLike.Click += new System.EventHandler(this.btnLike_Click_1);
            // 
            // btnComment
            // 
            this.btnComment.Location = new System.Drawing.Point(225, 360);
            this.btnComment.Name = "btnComment";
            this.btnComment.Size = new System.Drawing.Size(99, 31);
            this.btnComment.TabIndex = 6;
            this.btnComment.Text = "button1";
            this.btnComment.UseVisualStyleBackColor = true;
            this.btnComment.Click += new System.EventHandler(this.btnComment_Click_1);
            // 
            // btnView
            // 
            this.btnView.Location = new System.Drawing.Point(449, 359);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 31);
            this.btnView.TabIndex = 7;
            this.btnView.Text = "button1";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtCommentbox);
            this.panel1.Controls.Add(this.btnsubmit);
            this.panel1.Location = new System.Drawing.Point(88, 397);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(436, 100);
            this.panel1.TabIndex = 8;
            this.panel1.Visible = false;
            // 
            // txtCommentbox
            // 
            this.txtCommentbox.Location = new System.Drawing.Point(31, 17);
            this.txtCommentbox.Multiline = true;
            this.txtCommentbox.Name = "txtCommentbox";
            this.txtCommentbox.Size = new System.Drawing.Size(307, 63);
            this.txtCommentbox.TabIndex = 1;
            // 
            // btnsubmit
            // 
            this.btnsubmit.Location = new System.Drawing.Point(344, 30);
            this.btnsubmit.Name = "btnsubmit";
            this.btnsubmit.Size = new System.Drawing.Size(75, 38);
            this.btnsubmit.TabIndex = 0;
            this.btnsubmit.Text = "Submit";
            this.btnsubmit.UseVisualStyleBackColor = true;
            this.btnsubmit.Click += new System.EventHandler(this.btnsubmit_Click);
            // 
            // lblLikeCount
            // 
            this.lblLikeCount.AutoSize = true;
            this.lblLikeCount.Location = new System.Drawing.Point(43, 364);
            this.lblLikeCount.Name = "lblLikeCount";
            this.lblLikeCount.Size = new System.Drawing.Size(51, 20);
            this.lblLikeCount.TabIndex = 9;
            this.lblLikeCount.Text = "label1";
            // 
            // lblViewCount
            // 
            this.lblViewCount.AutoSize = true;
            this.lblViewCount.Location = new System.Drawing.Point(375, 365);
            this.lblViewCount.Name = "lblViewCount";
            this.lblViewCount.Size = new System.Drawing.Size(51, 20);
            this.lblViewCount.TabIndex = 10;
            this.lblViewCount.Text = "label1";
            // 
            // PostControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblViewCount);
            this.Controls.Add(this.lblLikeCount);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnComment);
            this.Controls.Add(this.btnLike);
            this.Controls.Add(this.txtContent);
            this.Controls.Add(this.lblRating);
            this.Controls.Add(this.lblResturant);
            this.Controls.Add(this.lblUsername);
            this.Name = "PostControl";
            this.Size = new System.Drawing.Size(941, 546);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblResturant;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btnLike;
        private System.Windows.Forms.Button btnComment;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnsubmit;
        private System.Windows.Forms.TextBox txtCommentbox;
        private System.Windows.Forms.Label lblLikeCount;
        private System.Windows.Forms.Label lblViewCount;
    }
}
