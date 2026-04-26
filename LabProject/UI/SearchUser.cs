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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LabProject.UI
{
    public partial class SearchUser : Form
    {
        private FriendService friendsService = new FriendService();
        public SearchUser()
        {
            InitializeComponent();
            lvUsers.Columns.Clear();
            lvUsers.Columns.Add("Request ID", 80);
            lvUsers.Columns.Add("To User", 80);
            lvUsers.Columns.Add("Full Name", 150);
            lvUsers.Columns.Add("Username", 120);
            lvUsers.Columns.Add("Status", 120);
            lvUsers.Columns.Add("Action", 150);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SearchUsers();
        }
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchUsers();
                e.Handled = true;
            }
        }

        private void SearchUsers()
        {
            string searchTerm = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lvUsers.Items.Clear();
            var users = friendsService.SearchUsers(searchTerm);

            if (users.Count == 0)
            {
                MessageBox.Show("No users found.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var user in users)
            {
                var item = new ListViewItem(user.UserID.ToString());
                item.SubItems.Add(user.FullName);
                item.SubItems.Add(user.Username);
                item.SubItems.Add(user.Email);

                bool areFriends = friendsService.AreFriends(UserSession.CurrentUserID, user.UserID);
                bool isPending = friendsService.IsRequestPending(UserSession.CurrentUserID, user.UserID);

                string status = areFriends ? "Friends" : isPending ? "Pending" : "Not Friends";
                string action = areFriends ? "Already Friends" : isPending ? "Request Sent" : "Send Request";

                item.SubItems.Add(status);
                item.SubItems.Add(action);
                item.Tag = user.UserID;
                lvUsers.Items.Add(item);
            }
        }

        private void lvUsers_MouseClick(object sender, MouseEventArgs e)
        {
            var hitTest = lvUsers.HitTest(e.Location);

            if (e.Button == MouseButtons.Left && hitTest.SubItem != null && hitTest.SubItem.Text == "Send Request")
            {
                var userId = (int)hitTest.Item.Tag;
                var userName = hitTest.Item.SubItems[1].Text;

                var result = MessageBox.Show($"Send friend request to {userName}?",
                    "Send Friend Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var sendResult = friendsService.SendFriendRequest(UserSession.CurrentUserID, userId);
                    MessageBox.Show(sendResult.Message,
                        sendResult.Success ? "Success" : "Error",
                        MessageBoxButtons.OK,
                        sendResult.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    if (sendResult.Success)
                    {
                        hitTest.Item.SubItems[4].Text = "Pending";
                        hitTest.Item.SubItems[5].Text = "Request Sent";
                    }
                }
            }
        }

        private void btnPendingReq_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
 }
