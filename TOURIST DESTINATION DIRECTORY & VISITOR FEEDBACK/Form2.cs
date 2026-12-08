using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static TOURIST_DESTINATION_DIRECTORY___VISITOR_FEEDBACK.Form1;

namespace TOURIST_DESTINATION_DIRECTORY___VISITOR_FEEDBACK
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            dgvFeedback.CellClick -= dgvFeedback_CellClick;
            dgvFeedback.CellClick += dgvFeedback_CellClick;
        }

        private Dictionary<int, string> feedbackReplies = new Dictionary<int, string>();
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(255, 255, 255),
                Color.FromArgb(100, 30, 150),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private Form1 mainForm;

        public Form2(Form1 form) : this()
        {

            mainForm = form;

            LoadFeedback();
        }

        private void LoadFeedback()
        {
            dgvFeedback.AutoGenerateColumns = false;
            dgvFeedback.Columns.Clear();

            dgvFeedback.Columns.Add("FeedbackID", "Feedback ID");
            dgvFeedback.Columns.Add("Name", "Name");
            dgvFeedback.Columns.Add("Destination", "Destination");
            dgvFeedback.Columns.Add("Comment", "Comment");
            dgvFeedback.Columns["Comment"].Visible = false;

            int id = 1;
            foreach (Form1.Feedback fb in mainForm.allFeedback)
            {
                int rowIndex = dgvFeedback.Rows.Add(id++, fb.Name, fb.Destination, fb.Comment);
                dgvFeedback.Rows[rowIndex].Tag = fb;   // keep the whole record on the row
            }

            dgvFeedback.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFeedback.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFeedback.MultiSelect = false;
            dgvFeedback.ReadOnly = true;
            dgvFeedback.AllowUserToAddRows = false;
        }
        private void dgvFeedback_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (!(dgvFeedback.Rows[e.RowIndex].Tag is Form1.Feedback fb))
                return;

            // Fill existing visitor information
            textBox2.Text = fb.Name;

            SelectDestination(fb.Destination);

            textBox3.Text = fb.Comment;

            // Keep New Reply empty
            textBox1.Clear();

        }

        private void SelectDestination(string destination)
        {
            int index = comboBox1.FindStringExact(destination);
            if (index < 0)
                index = comboBox1.Items.Add(destination);     // in case it isn't in the list
            comboBox1.SelectedIndex = index;
        }


        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvFeedback.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a feedback record first.",
                                "No Selection",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvFeedback.SelectedRows[0];

            if (!(row.Tag is Form1.Feedback fb))
                return;

            // Display the selected feedback
            textBox2.Text = fb.Name;

            SelectDestination(fb.Destination);

            textBox3.Text = fb.Comment;

            // Clear the New Reply field
            textBox1.Clear();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvFeedback_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {


        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvFeedback.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a feedback first.");
                return;
            }

            DataGridViewRow row = dgvFeedback.SelectedRows[0];

            if (!(row.Tag is Form1.Feedback fb))
                return;

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Comment cannot be empty.");
                return;
            }

            // Update the visitor's existing comment
            fb.Comment = textBox3.Text.Trim();

            // Refresh Form1's feedback cards
            mainForm.RefreshFeedbackUI();

            // Refresh Form2's table
            LoadFeedback();

            MessageBox.Show("Feedback successfully updated!");
        }
    }
}
