namespace TOURIST_DESTINATION_DIRECTORY___VISITOR_FEEDBACK


{
    using System.Drawing;
    using System.Drawing.Drawing2D;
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

            panel2.BringToFront();
            panel3.BringToFront();

            var host = pnlInfoShibuya.Parent;

            pnlInforMerlion.Parent = host;
            pnlInfoMonaco.Parent = host;

            pnlInforMerlion.Location = pnlInfoShibuya.Location;
            pnlInfoMonaco.Location = pnlInfoShibuya.Location;
        }

        //private int totalRatings = 0;
        //private int totalScore = 0;

        //private double averageRating = 0;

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

            ChangeLabelColor(lblHome, lblDestination, lblFeedback);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel3.Visible = false;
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

            lblStars.Text = stars;
        }

        private void SetRating1(double rating)
        {
            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5;

            string stars = new string('★', fullStars);

            if (hasHalfStar)
                stars += "⯪";

            stars = stars.PadRight(5, '☆');

            lblStars1.Text = stars;
        }

        private void SetRating2(double rating)
        {
            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5;

            string stars = new string('★', fullStars);

            if (hasHalfStar)
                stars += "⯪";

            stars = stars.PadRight(5, '☆');

            lblStars2.Text = stars;
        }

        private void lblFeedback_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel3.Visible = false;
            pnlDestinations.Visible = false;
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

        //    private void UpdateRatingStars(int rating)
        //    {
        //        Label[] stars =
        //        {
        //    lblStar1, lblStar2, lblStar3,
        //    lblStar4, lblStar5
        //};

        //        for (int i = 0; i < stars.Length; i++)
        //        {
        //            stars[i].ForeColor =
        //                i < rating ? Color.Gold : Color.Gray;
        //        }
        //    }

        //private void Star_Click(object sender, EventArgs e)
        //{
        //    Label clickedStar = (Label)sender;

        //    selectedRating = int.Parse(
        //        clickedStar.Name.Replace("lblStar", "")
        //    );

        //    UpdateRatingStars(selectedRating);
        //}

        //private void SubmitRating(int rating)
        //{
        //    totalRatings++;
        //    totalScore += rating;

        //    averageRating = (double)totalScore / totalRatings;

        //    UpdateAllRatings();
        //}

        //private void UpdateAllRatings()
        //{
        //    lblHomeRating.Text = averageRating.ToString("0.0");
        //    lblDestinationRating.Text = averageRating.ToString("0.0");
        //}

        //SubmitRating(selectedRating);

        //private void btnSubmitFeedback_Click(object sender, EventArgs e)
        //{
        //    if (selectedRating == 0)
        //    {
        //        MessageBox.Show("Please select a star rating first!");
        //        return;
        //    }

        //    SubmitRating(selectedRating);

        //    MessageBox.Show("Thank you for your feedback!");
        //}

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
    }
}

//double averageRating = ratings.Average();
