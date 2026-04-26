using LabProject.BL;
using LabProject.DL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
using System.Xml.Linq;

namespace LabProject.UI
{
    public partial class PostUI : Form
    {
        public PostUI()
        {
            InitializeComponent();
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string restaurant=textBox1.Text;
            int rating = comboBox1.SelectedIndex;
            string content=textBox2.Text;
            DL.PostDL ad = new DL.PostDL();
            ad.AddPost(content, restaurant,  rating);
            panel2.Visible = false;
            LoadGrid();
        }

        private void PostUI_Load(object sender, EventArgs e)
        {
            LoadGrid();
            
        }
        private void LoadGrid()
        {
            DL.PostDL ad = new DL.PostDL();
            ad.LoadMyPoststoQueue();

            BL.Posts[] posts = ad.GetPostQueue().GetAll();
            dataGridView1.DataSource = posts.ToList();
        }

        private int editingPostId; 

        

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string resturant = editname.Text;
            int rating = int.Parse(editrating.Text);
            string content = editcontent.Text;
            DL.PostDL p = new DL.PostDL();
            p.editPost(editingPostId, content, rating, resturant);
            panel4.Visible = false;
            LoadGrid();
        }

      
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            editingPostId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["PostID"].Value);
            editcontent.Text = dataGridView1.Rows[e.RowIndex].Cells["Content"].Value.ToString();
            editname.Text = dataGridView1.Rows[e.RowIndex].Cells["resturant"].Value.ToString();
            editrating.Text = dataGridView1.Rows[e.RowIndex].Cells["rating"].Value.ToString();
            panel4.BringToFront();
            panel4.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DL.PostDL p = new DL.PostDL();
            p.deletePost(editingPostId);
            panel4.Visible = false;
            LoadGrid();
            
        }

        private void label4_Click_1(object sender, EventArgs e)
        {
            this.SuspendLayout();

            if (UndoManager.Stack.Count == 0)
            {
                MessageBox.Show("Nothing to undo!");
                this.ResumeLayout();
                return;
            }
            else
            {
                UndoStack.Undo();
                LoadGrid();
                this.ResumeLayout();
                MessageBox.Show("Undo successful! Post restored.");
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Home());
        }

        private void label1_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Profile());
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form1= new Form1();
            NavigationStack.Clear();
            LikeBL.Clear();
            form1.StartPosition=FormStartPosition.CenterScreen;
            form1.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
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

        private void button6_Click(object sender, EventArgs e)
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
