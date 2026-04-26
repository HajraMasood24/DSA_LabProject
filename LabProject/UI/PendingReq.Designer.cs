namespace LabProject.UI
{
    partial class PendingReq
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.btnPendingReq = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Info;
            this.panel1.BackgroundImage = global::LabProject.Properties.Resources.WhatsApp_Image_2025_11_20_at_17_331;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.listView1);
            this.panel1.Controls.Add(this.btnPendingReq);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.MaximumSize = new System.Drawing.Size(873, 640);
            this.panel1.MinimumSize = new System.Drawing.Size(873, 640);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(873, 640);
            this.panel1.TabIndex = 4;
            // 
            // listView1
            // 
            this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(147, 185);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(542, 291);
            this.listView1.TabIndex = 26;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvRequests_MouseClick);
            // 
            // btnPendingReq
            // 
            this.btnPendingReq.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(41)))), ((int)(((byte)(36)))));
            this.btnPendingReq.ForeColor = System.Drawing.Color.Snow;
            this.btnPendingReq.Location = new System.Drawing.Point(91, 523);
            this.btnPendingReq.Name = "btnPendingReq";
            this.btnPendingReq.Size = new System.Drawing.Size(137, 49);
            this.btnPendingReq.TabIndex = 25;
            this.btnPendingReq.Text = "Back";
            this.btnPendingReq.UseVisualStyleBackColor = false;
            this.btnPendingReq.Click += new System.EventHandler(this.btnPendingReq_Click);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(41)))), ((int)(((byte)(36)))));
            this.label3.Location = new System.Drawing.Point(292, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(284, 51);
            this.label3.TabIndex = 5;
            this.label3.Text = "Pending Requests";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PendingReq
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 584);
            this.Controls.Add(this.panel1);
            this.MaximumSize = new System.Drawing.Size(873, 640);
            this.MinimumSize = new System.Drawing.Size(873, 640);
            this.Name = "PendingReq";
            this.Text = "PendingReq";
            this.Load += new System.EventHandler(this.PendingReq_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnPendingReq;
        private System.Windows.Forms.ListView listView1;
    }
}