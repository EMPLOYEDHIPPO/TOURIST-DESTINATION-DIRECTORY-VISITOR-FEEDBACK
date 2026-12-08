namespace TOURIST_DESTINATION_DIRECTORY___VISITOR_FEEDBACK
{
    partial class Form2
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
            label2 = new Label();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            fnlRatingDestination = new FlowLayoutPanel();
            dgvFeedback = new DataGridView();
            comboBox1 = new ComboBox();
            label3 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 57);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 4;
            label2.Text = "Destination";
            // 
            // btnView
            // 
            btnView.Location = new Point(26, 356);
            btnView.Name = "btnView";
            btnView.Size = new Size(75, 23);
            btnView.TabIndex = 7;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(107, 356);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(188, 356);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(269, 356);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // fnlRatingDestination
            // 
            fnlRatingDestination.Location = new Point(450, 35);
            fnlRatingDestination.Name = "fnlRatingDestination";
            fnlRatingDestination.Size = new Size(338, 320);
            fnlRatingDestination.TabIndex = 10;
            // 
            // dgvFeedback
            // 
            dgvFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeedback.Location = new Point(28, 385);
            dgvFeedback.Name = "dgvFeedback";
            dgvFeedback.Size = new Size(762, 277);
            dgvFeedback.TabIndex = 11;
            dgvFeedback.CellContentClick += dgvFeedback_CellContentClick;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Burj Khalifa", "Shibuya", "Kyoto", "Merlion Park", "Monaco", "Rio de Janeiro" });
            comboBox1.Location = new Point(28, 75);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(391, 23);
            comboBox1.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 13);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 5;
            label3.Text = "Visitor Name";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(27, 31);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(392, 23);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(26, 121);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(393, 105);
            textBox3.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 101);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 14;
            label4.Text = "Comment";
            label4.Click += label4_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(26, 253);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(392, 97);
            textBox1.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 234);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 16;
            label1.Text = "New Reply";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 674);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(comboBox1);
            Controls.Add(dgvFeedback);
            Controls.Add(fnlRatingDestination);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private FlowLayoutPanel fnlRatingDestination;
        private DataGridView dgvFeedback;
        private ComboBox comboBox1;
        private Label label3;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox1;
        private Label label1;
    }
}