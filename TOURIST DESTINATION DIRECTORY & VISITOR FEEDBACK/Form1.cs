namespace TOURIST_DESTINATION_DIRECTORY___VISITOR_FEEDBACK


{
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Collections.Generic;
    using System.Linq;
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            RoundPanel();
            RoundPanel1();
            RoundPanel2();
            RoundPanel3();
            RoundPanel4();
            RoundPanel5();
            RoundPanel6();
            RoundPanel7();
            RoundPanel8();
            RoundPanel9();
            RoundPanel10();
            RoundPanel11();
            RoundPanel12();
            RoundPanel13();
            RoundPanel14();
            RoundPanel15();
            RoundPanel16();
            RoundPanel17();
            RoundPanel18();
            RoundPanel19();
            RoundPanel20();
            RoundPanel21();
            RoundLabel(lblHome, 10);
            RoundLabel(lblDestination, 10);
            RoundLabel(lblFeedback, 10);
            ChangeLabelColor(lblHome, lblDestination, lblFeedback);
            SetRating(4.5);
            SetRating1(3.5);
            SetRating2(5.0);
            panelShibuya.Click += panelShibuya_Click;
            panelBurj.Click += panelBurj_Click;
            panelKyoto.Click += panelKyoto_Click;
            panelMerlionPark.Click += panelMerlionPark_Click;
            pnlMonaco.Click += pnlMonaco_Click;
            panelBrazil.Click += panelBrazil_Click;


        }

        private void HideAllDestinationDetails()
        {
            pnlBurj.Visible = false;
            pnlInfoShibuya.Visible = false;
            pnlInfoKyoto.Visible = false;
            pnlInforMerlion.Visible = false;
            pnlInfoMonaco.Visible = false;
            pnlInforRio.Visible = false;

        }

        public void RefreshFeedbackUI()
        {
            RefreshAllFeedback();
            UpdateAllRatings();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel3.Visible = true;

            pnlDestinations.Visible = false;
            pnlBurj.Visible = false;
            pnlInfoShibuya.Visible = false;
            pnlInfoKyoto.Visible = false;
            pnlInforMerlion.Visible = false;
            pnlInfoMonaco.Visible = false;
            pnlInforRio.Visible = false;
            pnlFeedBack.Visible = false;

            panel2.BringToFront();
            panel3.BringToFront();

            var host = pnlInfoShibuya.Parent;

            pnlInforMerlion.Parent = host;
            pnlInfoMonaco.Parent = host;

            pnlInforMerlion.Location = pnlInfoShibuya.Location;
            pnlInfoMonaco.Location = pnlInfoShibuya.Location;

            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "Choose a Destination";

            comboBox2.SelectedIndex = -1;
            comboBox2.Text = "Choose a Rating";

            textBox1.Text = "Enter your Name here...";
            textBox1.ForeColor = Color.Gray;

            textBox2.Text = "Enter your Feedback here...";
            textBox2.ForeColor = Color.Gray;

            LoadSampleFeedback();
            RefreshAllFeedback();
            UpdateAllRatings();

        }

        public List<Feedback> allFeedback = new List<Feedback>();

        public class Feedback
        {
            public string Destination { get; set; }
            public string Name { get; set; }
            public string Rating { get; set; }
            public string Comment { get; set; }
        }

        private const string NamePlaceholder = "Enter your Name here...";
        private const string FeedbackPlaceholder = "Enter your Feedback here...";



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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.BackColor = Color.FromArgb(15, 32, 70);
        }

        private void RoundPanel()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel2.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel2.Width - radius, panel2.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel2.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panel2.Region = new Region(path);


        }

        private void RoundPanel1()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel3.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel3.Width - radius, panel3.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel3.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panel3.Region = new Region(path);
        }

        private void RoundPanel2()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel4.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel4.Width - radius, panel4.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel4.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panel4.Region = new Region(path);
        }

        private void RoundPanel3()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel6.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel6.Width - radius, panel6.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel6.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panel6.Region = new Region(path);
        }



        private void RoundPanel4()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlVisitorReview.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlVisitorReview.Width - radius, pnlVisitorReview.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlVisitorReview.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlVisitorReview.Region = new Region(path);
        }

        private void RoundPanel5()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlKhalifa.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlKhalifa.Width - radius, pnlKhalifa.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlKhalifa.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlKhalifa.Region = new Region(path);
        }

        private void RoundPanel6()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlShibuya.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlShibuya.Width - radius, pnlShibuya.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlShibuya.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlShibuya.Region = new Region(path);
        }

        private void RoundPanel7()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlKyoto.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlKyoto.Width - radius, pnlKyoto.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlKyoto.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlKyoto.Region = new Region(path);
        }

        private void RoundPanel8()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlDestinations.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlDestinations.Width - radius, pnlDestinations.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlDestinations.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlDestinations.Region = new Region(path);
        }

        private void RoundPanel9()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlBurj.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlBurj.Width - radius, pnlBurj.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlBurj.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlBurj.Region = new Region(path);
        }



        private void RoundPanel10()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panelBurj.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panelBurj.Width - radius, panelBurj.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panelBurj.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panelBurj.Region = new Region(path);
        }

        private void RoundPanel11()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panelShibuya.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panelShibuya.Width - radius, panelShibuya.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panelShibuya.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panelShibuya.Region = new Region(path);
        }

        private void RoundPanel12()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panelKyoto.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panelKyoto.Width - radius, panelKyoto.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panelKyoto.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panelKyoto.Region = new Region(path);
        }

        private void RoundPanel13()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panelMerlionPark.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panelMerlionPark.Width - radius, panelMerlionPark.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panelMerlionPark.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panelMerlionPark.Region = new Region(path);
        }

        private void RoundPanel14()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlMonaco.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlMonaco.Width - radius, pnlMonaco.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlMonaco.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlMonaco.Region = new Region(path);
        }

        private void RoundPanel15()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panelBrazil.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panelBrazil.Width - radius, panelBrazil.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panelBrazil.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panelBrazil.Region = new Region(path);
        }

        private void RoundPanel16()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlInfoShibuya.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlInfoShibuya.Width - radius, pnlInfoShibuya.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlInfoShibuya.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlInfoShibuya.Region = new Region(path);
        }

        private void RoundPanel17()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlInfoKyoto.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlInfoKyoto.Width - radius, pnlInfoKyoto.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlInfoKyoto.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlInfoKyoto.Region = new Region(path);
        }

        private void RoundPanel18()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlInfoMonaco.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlInfoMonaco.Width - radius, pnlInfoMonaco.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlInfoMonaco.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlInfoMonaco.Region = new Region(path);
        }

        private void RoundPanel19()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlInforMerlion.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlInforMerlion.Width - radius, pnlInforMerlion.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlInforMerlion.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlInforMerlion.Region = new Region(path);
        }

        private void RoundPanel20()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlInforRio.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlInforRio.Width - radius, pnlInforRio.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlInforRio.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlInforRio.Region = new Region(path);
        }

        private void RoundPanel21()
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pnlFeedBack.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pnlFeedBack.Width - radius, pnlFeedBack.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pnlFeedBack.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            pnlFeedBack.Region = new Region(path);
        }

        private void RoundLabel(Label lbl, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
            path.AddArc(lbl.Width - radius * 2, 0,
                radius * 2, radius * 2, 270, 90);
            path.AddArc(lbl.Width - radius * 2,
                lbl.Height - radius * 2,
                radius * 2, radius * 2, 0, 90);
            path.AddArc(0, lbl.Height - radius * 2,
                radius * 2, radius * 2, 90, 90);

            path.CloseFigure();

            lbl.Region?.Dispose();
            lbl.Region = new Region(path);

            path.Dispose();
        }


        private void ChangeLabelColor(Label activeLabel, Label inactiveLabel, Label inactiveLabel1)
        {

            activeLabel.BackColor = Color.Purple;
            activeLabel.ForeColor = Color.White;


            inactiveLabel.BackColor = Color.White;
            inactiveLabel.ForeColor = Color.Purple;

            inactiveLabel1.BackColor = Color.White;
            inactiveLabel1.ForeColor = Color.Purple;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel3.Visible = true;
            HideAllDestinationDetails();
            pnlDestinations.Visible = false;
            pnlFeedBack.Visible = false;

            ChangeLabelColor(lblHome, lblDestination, lblFeedback);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel3.Visible = false;
            pnlFeedBack.Visible = false;
            pnlDestinations.Visible = true;
            HideAllDestinationDetails();

            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void SetRating(double rating)
        {
            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5;

            string stars = new string('★', fullStars);

            if (hasHalfStar)
                stars += "⯪";

            stars = stars.PadRight(5, '☆');

            lblstarBurj2.Text = stars;
        }

        private void SetRating1(double rating)
        {
            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5;

            string stars = new string('★', fullStars);

            if (hasHalfStar)
                stars += "⯪";

            stars = stars.PadRight(5, '☆');

            lblstarMonaco2.Text = stars;
        }

        private void SetRating2(double rating)
        {
            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5;

            string stars = new string('★', fullStars);

            if (hasHalfStar)
                stars += "⯪";

            stars = stars.PadRight(5, '☆');

            lblstarKyoto2.Text = stars;
        }



        private void lblFeedback_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel3.Visible = false;
            pnlDestinations.Visible = false;
            pnlFeedBack.Visible = true;
            HideAllDestinationDetails();

            ChangeLabelColor(lblFeedback, lblHome, lblDestination);
        }

        private void pnlKhalifa_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
            pnlBurj.Visible = false;
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
            pnlBurj.Visible = true;
            pnlBurj.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void pnlShibuya_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlKyoto_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void panelKyoto_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlDestinations_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pnlBurj_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panelShibuya_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panelShibuya_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();

            pnlInfoShibuya.Visible = true;
            pnlInfoShibuya.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void panelBurj_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();

            pnlBurj.Visible = true;
            pnlBurj.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void panelKyoto_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInfoKyoto.Visible = true;
            pnlInfoKyoto.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void label75_Click(object sender, EventArgs e)
        {

        }

        private void pnlMerlionPark_Click(object sender, EventArgs e)
        {
            pnlInforMerlion.Visible = true;
            pnlInforMerlion.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void panelMerlionPark_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInforMerlion.Visible = true;
            pnlInforMerlion.BringToFront();
            pnlInforMerlion.Parent.Controls.SetChildIndex(pnlInforMerlion, 0);
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);

        }

        private void pnlMonaco_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInfoMonaco.Visible = true;
            pnlInfoMonaco.BringToFront();
            pnlInfoMonaco.Parent.Controls.SetChildIndex(pnlInfoMonaco, 0);
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void panelBrazil_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInforRio.Visible = true;
            pnlInforRio.BringToFront();
            pnlInforRio.Parent.Controls.SetChildIndex(pnlInforRio, 0);
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void ClickableMonaco_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInfoMonaco.Visible = true;
            pnlInfoMonaco.BringToFront();
            pnlInfoMonaco.Parent.Controls.SetChildIndex(pnlInfoMonaco, 0);
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void ClickableBurj_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();

            pnlBurj.Visible = true;
            pnlBurj.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void ClickableShibuya_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();

            pnlInfoShibuya.Visible = true;
            pnlInfoShibuya.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void ClickableKyoto_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInfoKyoto.Visible = true;
            pnlInfoKyoto.BringToFront();
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void ClickableMerlion_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInforMerlion.Visible = true;
            pnlInforMerlion.BringToFront();
            pnlInforMerlion.Parent.Controls.SetChildIndex(pnlInforMerlion, 0);
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void ClickableRio_Click(object sender, EventArgs e)
        {
            HideAllDestinationDetails();
            pnlInforRio.Visible = true;
            pnlInforRio.BringToFront();
            pnlInforRio.Parent.Controls.SetChildIndex(pnlInforRio, 0);
            ChangeLabelColor(lblDestination, lblHome, lblFeedback);
        }

        private void label94_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Enter your Name here...")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Enter your Name here...";
                textBox1.ForeColor = Color.Gray;
            }
        }

        private void textBox1_Leave(object sender, MouseEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Enter your Name here...";
                textBox1.ForeColor = Color.Gray;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Enter your Feedback here...")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.Black;
            }
        }

        private void textBox2_Leave(object sender, MouseEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.Text = "Enter your Feedback here...";
                textBox2.ForeColor = Color.Gray;
            }
        }
        private void ResetFeedbackForm()
        {
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "Choose a Destination";

            comboBox2.SelectedIndex = -1;
            comboBox2.Text = "Choose a Rating";

            textBox1.Text = NamePlaceholder;
            textBox1.ForeColor = Color.Gray;

            textBox2.Text = FeedbackPlaceholder;
            textBox2.ForeColor = Color.Gray;
        }
        private void AddFeedbackCard(FlowLayoutPanel panel, Feedback fb)
        {
            int width = Math.Max(panel.ClientSize.Width - 30, 100);

            ComboBox cboInfo = new ComboBox
            {
                Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(3, 8, 3, 0),
                Enabled = false
            };
            cboInfo.Items.Add(fb.Destination + "  |  Rating: " + fb.Rating);
            cboInfo.SelectedIndex = 0;

            string text = fb.Name + ":" + Environment.NewLine + fb.Comment;

            TextBox txtInfo = new TextBox
            {
                Width = width,
                Multiline = true,
                ReadOnly = true,
                WordWrap = true,
                BackColor = Color.White,
                Text = text,
                Margin = new Padding(3, 0, 3, 3)
            };

            Size size = TextRenderer.MeasureText(
                text, txtInfo.Font,
                new Size(width - 10, int.MaxValue),
                TextFormatFlags.WordBreak);
            txtInfo.Height = size.Height + 12;

            panel.Controls.Add(cboInfo);
            panel.Controls.Add(txtInfo);
        }

        private void RefreshAllFeedback()
        {
            FlowLayoutPanel latestPanel = pnlFeedBack.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();

            if (latestPanel == null)
            {
                MessageBox.Show("No FlowLayoutPanel found directly inside pnlFeedBack.");
                return;
            }

            FlowLayoutPanel[] allPanels =
            {
        latestPanel, flpFeedBackBurj, FeedBackShibuya,
        flFeedBackKyoto, fnlMerlion, fnlMonaco, fnlRio, fnlFeedBackPage
    };

            foreach (var p in allPanels)
            {
                p.SuspendLayout();
                p.Controls.Clear();
                p.FlowDirection = FlowDirection.TopDown;
                p.WrapContents = false;
                p.AutoScroll = true;
            }

            foreach (var fb in Enumerable.Reverse(allFeedback))
            {
                AddFeedbackCard(latestPanel, fb);

                var detailsPanel = GetDetailsPanel(fb.Destination);
                if (detailsPanel != null)
                    AddFeedbackCard(detailsPanel, fb);
            }

            foreach (var p in allPanels)
                p.ResumeLayout();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {

            if (comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Please choose a destination.");
                return;
            }
            if (comboBox2.SelectedIndex < 0)
            {
                MessageBox.Show("Please choose a rating.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text == NamePlaceholder)
            {
                MessageBox.Show("Please enter your name.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text) || textBox2.Text == FeedbackPlaceholder)
            {
                MessageBox.Show("Please enter your feedback.");
                return;
            }

            allFeedback.Add(new Feedback
            {
                Destination = comboBox1.SelectedItem.ToString(),
                Name = textBox1.Text.Trim(),
                Rating = comboBox2.SelectedItem.ToString(),
                Comment = textBox2.Text.Trim()
            });

            RefreshAllFeedback();
            ResetFeedbackForm();

            UpdateAllRatings();

        }

        private FlowLayoutPanel GetDetailsPanel(string destination)
        {
            string d = destination.ToLower();

            if (d.Contains("burj")) return flpFeedBackBurj;
            if (d.Contains("shibuya")) return FeedBackShibuya;
            if (d.Contains("kyoto")) return flFeedBackKyoto;
            if (d.Contains("merlion")) return fnlMerlion;
            if (d.Contains("monaco")) return fnlMonaco;
            if (d.Contains("rio")) return fnlRio;
            if (d.Contains("rio") || d.Contains("brazil") || d.Contains("christ"))
                return fnlFeedBackPage;
            return null;
        }

        private string BuildStars(double rating)
        {
            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5;

            string stars = new string('★', fullStars);
            if (hasHalfStar) stars += "⯪";

            return stars.PadRight(5, '☆');
        }

        private int ParseRating(string ratingText)
        {
            if (string.IsNullOrEmpty(ratingText)) return 0;

            int starCount = ratingText.Count(c => c == '★');
            if (starCount > 0) return starCount;

            foreach (char c in ratingText)
                if (char.IsDigit(c)) return c - '0';

            return 0;
        }

        private void UpdateDestinationRating(string keyword, Label lblStar, Label lblRate)
        {
            var ratings = allFeedback
                .Where(f => f.Destination.ToLower().Contains(keyword))
                .Select(f => ParseRating(f.Rating))
                .Where(r => r > 0)
                .ToList();

            if (ratings.Count == 0)
            {
                lblStar.Text = BuildStars(0);
                lblRate.Text = "No ratings yet";
                return;
            }

            double avg = ratings.Average();
            lblStar.Text = BuildStars(avg);
            lblRate.Text = avg.ToString("0.0") + " (" + ratings.Count + ")";
        }

        private void UpdateAllRatings()
        {
            UpdateDestinationRating("burj", lblStarBurj, lblrateBurj);
            UpdateDestinationRating("shibuya", lblstarShibuya, lblrateShibuya);
            UpdateDestinationRating("kyoto", lblstarKyoto, lblrateKyoto);
            UpdateDestinationRating("merlion", lblstarMerlion, lblrateMerlion);
            UpdateDestinationRating("monaco", lblstarMonaco, lblrateMonaco);
            UpdateDestinationRating("rio", lblstarRio, lblrateRio);

            UpdateDestinationRating("burj", lblstarBurj1, lblrateBurj1);
            UpdateDestinationRating("shibuya", lblstarShibuya1, lblrateShibuya1);
            UpdateDestinationRating("kyoto", lblstarKyoto1, lblrateKyoto1);
            UpdateDestinationRating("merlion", lblstarMerlion1, lblrateMerlion1);
            UpdateDestinationRating("monaco", lblstarMonaco1, lblrateMonaco1);
            UpdateDestinationRating("rio", lblstarRio1, lblrateRio1);

            UpdateDestinationRating("burj", lblstarBurj2, lblrateBurj2);
            UpdateDestinationRating("monaco", lblstarMonaco2, lblrateMonaco2);
            UpdateDestinationRating("kyoto", lblstarKyoto2, lblrateKyoto2);
        }

        private void LoadSampleFeedback()
        {
            void Add(string dest, string name, int stars, string comment)
            {
                allFeedback.Add(new Feedback
                {
                    Destination = dest,
                    Name = name,
                    Rating = stars.ToString(),
                    Comment = comment
                });
            }


            Add("Burj Khalifa", "Maria", 5, "The view from the top at sunset was unforgettable.");
            Add("Burj Khalifa", "Daniel", 4, "Worth the wait, but book your tickets early.");


            Add("Shibuya", "Aiko", 4, "The crossing is chaotic and fun, great at night.");
            Add("Shibuya", "Liam", 3, "Very crowded, but the food around it is great.");


            Add("Kyoto", "Sofia", 5, "Peaceful temples and beautiful streets.");
            Add("Kyoto", "James", 5, "My favorite trip so far, I'd go back anytime.");

            Add("Merlion Park", "Wei", 4, "Lovely waterfront and a great skyline view.");
            Add("Monaco", "Elena", 5, "Elegant harbor, and the views are amazing.");
            Add("Rio de janeiro, Brazil", "Carlos", 4, "Beautiful beaches and a great atmosphere.");
        }

        private void pnlInforMerlion_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlFeedBack_Paint(object sender, PaintEventArgs e)
        {

        }

        private void StarShibuya_Click(object sender, EventArgs e)
        {

        }

        private void label66_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2(this);
            f2.ShowDialog();
        }
    }
}
