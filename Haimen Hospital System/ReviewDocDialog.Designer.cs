namespace Haimen_Hospital_System
{
    partial class ReviewDocDialog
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
            components = new System.ComponentModel.Container();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            tblRoot = new TableLayoutPanel();
            flowDialogHeader = new FlowLayoutPanel();
            lblSubmitCaption = new Label();
            lblSubmitSub = new Label();
            boxdocimg = new RoundPicture();
            lbldocname = new Label();
            flowStars = new FlowLayoutPanel();
            picboxstar1 = new PictureBox();
            picboxstar2 = new PictureBox();
            picboxstar3 = new PictureBox();
            picboxstar4 = new PictureBox();
            picboxstar5 = new PictureBox();
            pnlReviewDescription = new Panel();
            hostReviewDescription = new CardPanel();
            rchtxtdesc = new RichTextBox();
            lblDescCaption = new Label();
            pnlReviewDivider = new Panel();
            flowDialogButtons = new FlowLayoutPanel();
            btnsubmit = new ModernButton();
            btncncl = new ModernButton();
            ((System.ComponentModel.ISupportInitialize)picboxstar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar5).BeginInit();
            tblRoot.SuspendLayout();
            flowDialogHeader.SuspendLayout();
            flowStars.SuspendLayout();
            pnlReviewDescription.SuspendLayout();
            hostReviewDescription.SuspendLayout();
            flowDialogButtons.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.BackColor = Color.White;
            tblRoot.Margin = new Padding(0, 0, 0, 0);
            tblRoot.Padding = new Padding(32, 26, 32, 20);
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.RowCount = 7;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblRoot.Controls.Add(flowDialogHeader, 0, 0);
            tblRoot.Controls.Add(boxdocimg, 0, 1);
            tblRoot.Controls.Add(lbldocname, 0, 2);
            tblRoot.Controls.Add(flowStars, 0, 3);
            tblRoot.Controls.Add(pnlReviewDescription, 0, 4);
            tblRoot.Controls.Add(pnlReviewDivider, 0, 5);
            tblRoot.Controls.Add(flowDialogButtons, 0, 6);
            tblRoot.Name = "tblRoot";
            tblRoot.TabIndex = 0;
            //
            // flowDialogHeader
            //
            flowDialogHeader.Dock = DockStyle.Fill;
            flowDialogHeader.BackColor = Color.Transparent;
            flowDialogHeader.FlowDirection = FlowDirection.TopDown;
            flowDialogHeader.Margin = new Padding(0, 0, 0, 0);
            flowDialogHeader.WrapContents = false;
            flowDialogHeader.Controls.Add(lblSubmitCaption);
            flowDialogHeader.Controls.Add(lblSubmitSub);
            flowDialogHeader.Name = "flowDialogHeader";
            flowDialogHeader.TabIndex = 1;
            //
            // lblSubmitCaption
            //
            lblSubmitCaption.AutoSize = true;
            lblSubmitCaption.BackColor = Color.Transparent;
            lblSubmitCaption.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblSubmitCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblSubmitCaption.Margin = new Padding(-3, 0, 0, 2);
            lblSubmitCaption.Text = "Submit a review";
            lblSubmitCaption.Name = "lblSubmitCaption";
            lblSubmitCaption.TabIndex = 2;
            //
            // lblSubmitSub
            //
            lblSubmitSub.AutoSize = true;
            lblSubmitSub.BackColor = Color.Transparent;
            lblSubmitSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblSubmitSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblSubmitSub.Margin = new Padding(0, 0, 0, 0);
            lblSubmitSub.Text = "How was your visit? Your feedback helps other patients.";
            lblSubmitSub.Name = "lblSubmitSub";
            lblSubmitSub.TabIndex = 3;
            //
            // boxdocimg
            //
            boxdocimg.Anchor = AnchorStyles.Top;
            boxdocimg.Circle = true;
            boxdocimg.Margin = new Padding(3, 10, 3, 3);
            boxdocimg.Size = new Size(88, 88);
            boxdocimg.Name = "boxdocimg";
            boxdocimg.TabIndex = 4;
            //
            // lbldocname
            //
            lbldocname.BackColor = Color.Transparent;
            lbldocname.Dock = DockStyle.Fill;
            lbldocname.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lbldocname.ForeColor = Color.FromArgb(43, 45, 66);
            lbldocname.Text = "Doctor name";
            lbldocname.TextAlign = ContentAlignment.MiddleCenter;
            lbldocname.Name = "lbldocname";
            lbldocname.TabIndex = 5;
            //
            // flowStars
            //
            flowStars.Anchor = AnchorStyles.Top;
            flowStars.AutoSize = true;
            flowStars.BackColor = Color.Transparent;
            flowStars.FlowDirection = FlowDirection.LeftToRight;
            flowStars.Margin = new Padding(0, 0, 0, 0);
            flowStars.WrapContents = false;
            flowStars.Controls.Add(picboxstar1);
            flowStars.Controls.Add(picboxstar2);
            flowStars.Controls.Add(picboxstar3);
            flowStars.Controls.Add(picboxstar4);
            flowStars.Controls.Add(picboxstar5);
            flowStars.Name = "flowStars";
            flowStars.TabIndex = 6;
            //
            // picboxstar1
            //
            picboxstar1.Cursor = Cursors.Hand;
            picboxstar1.Image = Properties.Resources.Empty_star;
            picboxstar1.Margin = new Padding(4, 4, 4, 4);
            picboxstar1.Size = new Size(32, 32);
            picboxstar1.SizeMode = PictureBoxSizeMode.Zoom;
            picboxstar1.TabStop = false;
            picboxstar1.Name = "picboxstar1";
            picboxstar1.TabIndex = 7;
            //
            // picboxstar2
            //
            picboxstar2.Cursor = Cursors.Hand;
            picboxstar2.Image = Properties.Resources.Empty_star;
            picboxstar2.Margin = new Padding(4, 4, 4, 4);
            picboxstar2.Size = new Size(32, 32);
            picboxstar2.SizeMode = PictureBoxSizeMode.Zoom;
            picboxstar2.TabStop = false;
            picboxstar2.Name = "picboxstar2";
            picboxstar2.TabIndex = 8;
            //
            // picboxstar3
            //
            picboxstar3.Cursor = Cursors.Hand;
            picboxstar3.Image = Properties.Resources.Empty_star;
            picboxstar3.Margin = new Padding(4, 4, 4, 4);
            picboxstar3.Size = new Size(32, 32);
            picboxstar3.SizeMode = PictureBoxSizeMode.Zoom;
            picboxstar3.TabStop = false;
            picboxstar3.Name = "picboxstar3";
            picboxstar3.TabIndex = 9;
            //
            // picboxstar4
            //
            picboxstar4.Cursor = Cursors.Hand;
            picboxstar4.Image = Properties.Resources.Empty_star;
            picboxstar4.Margin = new Padding(4, 4, 4, 4);
            picboxstar4.Size = new Size(32, 32);
            picboxstar4.SizeMode = PictureBoxSizeMode.Zoom;
            picboxstar4.TabStop = false;
            picboxstar4.Name = "picboxstar4";
            picboxstar4.TabIndex = 10;
            //
            // picboxstar5
            //
            picboxstar5.Cursor = Cursors.Hand;
            picboxstar5.Image = Properties.Resources.Empty_star;
            picboxstar5.Margin = new Padding(4, 4, 4, 4);
            picboxstar5.Size = new Size(32, 32);
            picboxstar5.SizeMode = PictureBoxSizeMode.Zoom;
            picboxstar5.TabStop = false;
            picboxstar5.Name = "picboxstar5";
            picboxstar5.TabIndex = 11;
            //
            // pnlReviewDescription
            //
            pnlReviewDescription.Dock = DockStyle.Fill;
            pnlReviewDescription.BackColor = Color.Transparent;
            pnlReviewDescription.Margin = new Padding(0, 0, 0, 0);
            pnlReviewDescription.Controls.Add(hostReviewDescription);
            pnlReviewDescription.Controls.Add(lblDescCaption);
            pnlReviewDescription.Name = "pnlReviewDescription";
            pnlReviewDescription.TabIndex = 12;
            //
            // hostReviewDescription
            //
            hostReviewDescription.BackColor = Color.Transparent;
            hostReviewDescription.BorderColor = Color.FromArgb(236, 229, 220);
            hostReviewDescription.CardColor = Color.FromArgb(250, 247, 242);
            hostReviewDescription.Margin = new Padding(4, 4, 4, 4);
            hostReviewDescription.Padding = new Padding(14, 10, 10, 10);
            hostReviewDescription.Radius = 11;
            hostReviewDescription.Shadow = false;
            hostReviewDescription.Dock = DockStyle.Fill;
            hostReviewDescription.Controls.Add(rchtxtdesc);
            hostReviewDescription.Name = "hostReviewDescription";
            hostReviewDescription.TabIndex = 13;
            //
            // rchtxtdesc
            //
            rchtxtdesc.BackColor = Color.FromArgb(250, 247, 242);
            rchtxtdesc.BorderStyle = BorderStyle.None;
            rchtxtdesc.Dock = DockStyle.Fill;
            rchtxtdesc.Font = new Font("Segoe UI Variable Text", 10.5F);
            rchtxtdesc.ForeColor = Color.FromArgb(43, 45, 66);
            rchtxtdesc.ScrollBars = RichTextBoxScrollBars.Vertical;
            rchtxtdesc.Name = "rchtxtdesc";
            rchtxtdesc.TabIndex = 14;
            //
            // lblDescCaption
            //
            lblDescCaption.Dock = DockStyle.Top;
            lblDescCaption.BackColor = Color.Transparent;
            lblDescCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDescCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDescCaption.Size = new Size(100, 22);
            lblDescCaption.TextAlign = ContentAlignment.BottomLeft;
            lblDescCaption.Text = "Description";
            lblDescCaption.Name = "lblDescCaption";
            lblDescCaption.TabIndex = 15;
            //
            // pnlReviewDivider
            //
            pnlReviewDivider.Dock = DockStyle.Fill;
            pnlReviewDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlReviewDivider.Margin = new Padding(0, 0, 0, 0);
            pnlReviewDivider.Size = new Size(100, 1);
            pnlReviewDivider.Name = "pnlReviewDivider";
            pnlReviewDivider.TabIndex = 16;
            //
            // flowDialogButtons
            //
            flowDialogButtons.Dock = DockStyle.Fill;
            flowDialogButtons.BackColor = Color.Transparent;
            flowDialogButtons.FlowDirection = FlowDirection.RightToLeft;
            flowDialogButtons.Margin = new Padding(0, 0, 0, 0);
            flowDialogButtons.WrapContents = false;
            flowDialogButtons.Controls.Add(btnsubmit);
            flowDialogButtons.Controls.Add(btncncl);
            flowDialogButtons.Name = "flowDialogButtons";
            flowDialogButtons.TabIndex = 17;
            //
            // btnsubmit
            //
            btnsubmit.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnsubmit.Size = new Size(150, 44);
            btnsubmit.Text = "Submit review";
            btnsubmit.Margin = new Padding(8, 10, 0, 0);
            btnsubmit.Name = "btnsubmit";
            btnsubmit.TabIndex = 18;
            //
            // btncncl
            //
            btncncl.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btncncl.Size = new Size(110, 44);
            btncncl.Text = "Cancel";
            btncncl.Variant = ButtonVariant.Ghost;
            btncncl.Margin = new Padding(8, 10, 0, 0);
            btncncl.Name = "btncncl";
            btncncl.TabIndex = 19;
            //
            // ReviewDocDialog
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(460, 606);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Submit a Review";
            Controls.Add(tblRoot);
            Name = "ReviewDocDialog";
            ((System.ComponentModel.ISupportInitialize)picboxstar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picboxstar5).EndInit();
            tblRoot.ResumeLayout(false);
            flowDialogHeader.ResumeLayout(false);
            flowStars.ResumeLayout(false);
            pnlReviewDescription.ResumeLayout(false);
            hostReviewDescription.ResumeLayout(false);
            flowDialogButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            flowDialogHeader.PerformLayout();
            flowStars.PerformLayout();
            pnlReviewDescription.PerformLayout();
            hostReviewDescription.PerformLayout();
            flowDialogButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(rchtxtdesc, ErrorIconAlignment.TopRight);
            errorProvider.SetIconPadding(rchtxtdesc, -20);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private FlowLayoutPanel flowDialogHeader;
        private Label lblSubmitCaption;
        private Label lblSubmitSub;
        private RoundPicture boxdocimg;
        private Label lbldocname;
        private FlowLayoutPanel flowStars;
        private PictureBox picboxstar1;
        private PictureBox picboxstar2;
        private PictureBox picboxstar3;
        private PictureBox picboxstar4;
        private PictureBox picboxstar5;
        private Panel pnlReviewDescription;
        private CardPanel hostReviewDescription;
        private RichTextBox rchtxtdesc;
        private Label lblDescCaption;
        private Panel pnlReviewDivider;
        private FlowLayoutPanel flowDialogButtons;
        private ModernButton btnsubmit;
        private ModernButton btncncl;
        private ErrorProvider errorProvider;
    }
}
