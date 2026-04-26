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
using System.Windows.Media;

namespace LabProject.UI
{
    public partial class FriendsUI : Form
    {
        public FriendsUI()
        {
            InitializeComponent();
            lvFriends.Columns.Clear();
            lvFriends.Columns.Add("User ID", 80);
            lvFriends.Columns.Add("Full Name", 80);
            lvFriends.Columns.Add("Username", 150);
            lvFriends.Columns.Add("Email", 120);
            LoadFriendsList();
        }

        
        private void LoadFriendsList()
        {
            lvFriends.Items.Clear();
            BL.FriendService friendService = new BL.FriendService();
            var friendsList = friendService.GetFriendsList(UserSession.CurrentUserID);
            var friends = friendsList.GetAllFriends();

            foreach (var friend in friends)
            {
                var item = new ListViewItem(friend.UserID.ToString());
                item.SubItems.Add(friend.FullName);
                item.SubItems.Add(friend.Username);
                item.SubItems.Add(friend.Email);
                item.Tag = friend.UserID;
                lvFriends.Items.Add(item);
            }
            ttlFrnd.Text = $"{friends.Count}";
        }
       
        private void SortFriendsByBubbleSort()
        {
            if (lvFriends.Items.Count <= 1) return;

            // Convert ListView items to a list for sorting
            List<ListViewItem> items = new List<ListViewItem>();
            foreach (ListViewItem item in lvFriends.Items)
            {
                items.Add(item);
            }

            // Bubble sorting
            bool swapped;
            int n = items.Count;

            do
            {
                swapped = false;
                for (int i = 0; i < n - 1; i++)
                {
                    // Compare Full Name (second column, index 1)
                    string name1 = items[i].SubItems[1].Text;
                    string name2 = items[i + 1].SubItems[1].Text;

                    if (string.Compare(name1, name2, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Swap the items
                        ListViewItem temp = items[i];
                        items[i] = items[i + 1];
                        items[i + 1] = temp;
                        swapped = true;
                    }
                }
                n--;
            } while (swapped);

            // Update the ListView with sorted items
            lvFriends.Items.Clear();
            lvFriends.Items.AddRange(items.ToArray());

            MessageBox.Show("Friends sorted by name using Bubble Sort!", "Sort Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label10_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Home());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 pr = new Form1();
            NavigationStack.Clear();
            LikeBL.Clear();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SortFriendsByBubbleSort();
        }

        private void btnPendingReq_Click(object sender, EventArgs e)
        {
            PendingReq pr = new PendingReq();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            NavigateToForm(new PostUI());
        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            SearchUser pr = new SearchUser();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.Show();
        }

        private void lvFriends_SelectedIndexChanged(object sender, EventArgs e)
        {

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
        private void NavigateToForm(Form newForm)
        {
            NavigationStack.Push(this);
            this.Hide();
            newForm.StartPosition = FormStartPosition.CenterScreen;
            newForm.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Profile());
        }
    }
}
