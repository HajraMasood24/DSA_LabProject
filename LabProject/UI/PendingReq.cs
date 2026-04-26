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
    public partial class PendingReq : Form
    {
        private FriendService friendsService = new FriendService();
        public PendingReq()
        {
            InitializeComponent();
            listView1.Columns.Clear();
            listView1.Columns.Add("Request ID", 80);
            listView1.Columns.Add("From User ID", 80);
            listView1.Columns.Add("Full Name", 150);
            listView1.Columns.Add("Username", 120);
            listView1.Columns.Add("Actions", 150);
            LoadPendingRequests();
        }
        private void LoadPendingRequests()
        {
            listView1.Items.Clear();
            var requests = friendsService.GetPendingRequests(UserSession.CurrentUserID);

            if (requests.Count == 0)
            {
                var item = new ListViewItem("No pending requests");
                for (int i = 0; i < 5; i++) // Add empty subitems for all columns
                {
                    item.SubItems.Add("");
                }
                listView1.Items.Add(item);
                return;
            }

            foreach (var request in requests)
            {
                var fromUser = friendsService.GetUserProfile(request.FromUserId);

                var item = new ListViewItem(request.RequestId.ToString());
                item.SubItems.Add(request.FromUserId.ToString());
                item.SubItems.Add(fromUser?.FullName ?? "Unknown User");
                item.SubItems.Add(fromUser?.Username ?? "Unknown");
                item.SubItems.Add("✅ Accept    ❌ Reject");
                item.Tag = request.RequestId;
                listView1.Items.Add(item);
            }
        }
            private void lvRequests_MouseClick(object sender, MouseEventArgs e)
        {
            var hitTest = listView1.HitTest(e.Location);

            if (e.Button == MouseButtons.Left && hitTest.SubItem != null)
            {
                var requestId = (int)hitTest.Item.Tag;
                var fromUserName = hitTest.Item.SubItems[2].Text;

                if (hitTest.SubItem.Text.Contains("Accept"))
                {
                    var result = MessageBox.Show($"Accept friend request from {fromUserName}?",
                        "Accept Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        var acceptResult = friendsService.AcceptFriendRequest(requestId, UserSession.CurrentUserID);
                        MessageBox.Show(acceptResult.Message,
                            acceptResult.Success ? "Success" : "Error",
                            MessageBoxButtons.OK,
                            acceptResult.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                        if (acceptResult.Success)
                            LoadPendingRequests();
                    }
                }
                else if (hitTest.SubItem.Text.Contains("Reject"))
                {
                    var result = MessageBox.Show($"Reject friend request from {fromUserName}?",
                        "Reject Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        var rejectResult = friendsService.RejectFriendRequest(requestId, UserSession.CurrentUserID);
                        MessageBox.Show(rejectResult.Message,
                            rejectResult.Success ? "Success" : "Error",
                            MessageBoxButtons.OK,
                            rejectResult.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                        if (rejectResult.Success)
                            LoadPendingRequests();
                    }
                }
            }
        }

        private void PendingReq_Load(object sender, EventArgs e)
        {
            LoadPendingRequests();
        }

        private void btnPendingReq_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lvRequests_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
