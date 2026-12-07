namespace Haimen_Hospital_System
{
    partial class ReportBugDialog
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
            lblReportTitle = new Label();
            lblReportSub = new Label();
            pnlReportTopDivider = new Panel();
            pnlBugDescription = new Panel();
            hostBugDescription = new CardPanel();
            txtBugDescription = new TextBox();
            lblDescCaption = new Label();
            pnlReportBottomDivider = new Panel();
            flowDialogButtons = new FlowLayoutPanel();
            btnSendReport = new ModernButton();
            btnReportCancel = new ModernButton();
            tblRoot.SuspendLayout();
            flowDialogHeader.SuspendLayout();
            pnlBugDescription.SuspendLayout();
            hostBugDescription.SuspendLayout();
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
            tblRoot.RowCount = 5;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblRoot.Controls.Add(flowDialogHeader, 0, 0);
            tblRoot.Controls.Add(pnlReportTopDivider, 0, 1);
            tblRoot.Controls.Add(pnlBugDescription, 0, 2);
            tblRoot.Controls.Add(pnlReportBottomDivider, 0, 3);
            tblRoot.Controls.Add(flowDialogButtons, 0, 4);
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
            flowDialogHeader.Controls.Add(lblReportTitle);
            flowDialogHeader.Controls.Add(lblReportSub);
            flowDialogHeader.Name = "flowDialogHeader";
            flowDialogHeader.TabIndex = 1;
            //
            // lblReportTitle
            //
            lblReportTitle.AutoSize = true;
            lblReportTitle.BackColor = Color.Transparent;
            lblReportTitle.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblReportTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblReportTitle.Margin = new Padding(-3, 0, 0, 2);
            lblReportTitle.Text = "Report a bug";
            lblReportTitle.Name = "lblReportTitle";
            lblReportTitle.TabIndex = 2;
            //
            // lblReportSub
            //
            lblReportSub.AutoSize = true;
            lblReportSub.BackColor = Color.Transparent;
            lblReportSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblReportSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblReportSub.Margin = new Padding(0, 0, 0, 0);
            lblReportSub.Text = "Tell us what went wrong and we will look into it.";
            lblReportSub.Name = "lblReportSub";
            lblReportSub.TabIndex = 3;
            //
            // pnlReportTopDivider
            //
            pnlReportTopDivider.Dock = DockStyle.Fill;
            pnlReportTopDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlReportTopDivider.Margin = new Padding(0, 0, 0, 0);
            pnlReportTopDivider.Size = new Size(100, 1);
            pnlReportTopDivider.Name = "pnlReportTopDivider";
            pnlReportTopDivider.TabIndex = 4;
            //
            // pnlBugDescription
            //
            pnlBugDescription.Dock = DockStyle.Fill;
            pnlBugDescription.BackColor = Color.Transparent;
            pnlBugDescription.Margin = new Padding(0, 0, 0, 0);
            pnlBugDescription.Controls.Add(hostBugDescription);
            pnlBugDescription.Controls.Add(lblDescCaption);
            pnlBugDescription.Name = "pnlBugDescription";
            pnlBugDescription.TabIndex = 5;
            //
            // hostBugDescription
            //
            hostBugDescription.BackColor = Color.Transparent;
            hostBugDescription.BorderColor = Color.FromArgb(236, 229, 220);
            hostBugDescription.CardColor = Color.FromArgb(250, 247, 242);
            hostBugDescription.Margin = new Padding(4, 4, 4, 4);
            hostBugDescription.Padding = new Padding(14, 10, 10, 10);
            hostBugDescription.Radius = 11;
            hostBugDescription.Shadow = false;
            hostBugDescription.Dock = DockStyle.Fill;
            hostBugDescription.Controls.Add(txtBugDescription);
            hostBugDescription.Name = "hostBugDescription";
            hostBugDescription.TabIndex = 6;
            //
            // txtBugDescription
            //
            txtBugDescription.BackColor = Color.FromArgb(250, 247, 242);
            txtBugDescription.BorderStyle = BorderStyle.None;
            txtBugDescription.Dock = DockStyle.Fill;
            txtBugDescription.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtBugDescription.ForeColor = Color.FromArgb(43, 45, 66);
            txtBugDescription.Multiline = true;
            txtBugDescription.PlaceholderText = "What were you doing, and what happened?";
            txtBugDescription.Cursor = Cursors.IBeam;
            txtBugDescription.Name = "txtBugDescription";
            txtBugDescription.TabIndex = 7;
            //
            // lblDescCaption
            //
            lblDescCaption.Dock = DockStyle.Top;
            lblDescCaption.BackColor = Color.Transparent;
            lblDescCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDescCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDescCaption.Size = new Size(100, 22);
            lblDescCaption.TextAlign = ContentAlignment.BottomLeft;
            lblDescCaption.Text = "Describe the problem";
            lblDescCaption.Name = "lblDescCaption";
            lblDescCaption.TabIndex = 8;
            //
            // pnlReportBottomDivider
            //
            pnlReportBottomDivider.Dock = DockStyle.Fill;
            pnlReportBottomDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlReportBottomDivider.Margin = new Padding(0, 0, 0, 0);
            pnlReportBottomDivider.Size = new Size(100, 1);
            pnlReportBottomDivider.Name = "pnlReportBottomDivider";
            pnlReportBottomDivider.TabIndex = 9;
            //
            // flowDialogButtons
            //
            flowDialogButtons.Dock = DockStyle.Fill;
            flowDialogButtons.BackColor = Color.Transparent;
            flowDialogButtons.FlowDirection = FlowDirection.RightToLeft;
            flowDialogButtons.Margin = new Padding(0, 0, 0, 0);
            flowDialogButtons.WrapContents = false;
            flowDialogButtons.Controls.Add(btnSendReport);
            flowDialogButtons.Controls.Add(btnReportCancel);
            flowDialogButtons.Name = "flowDialogButtons";
            flowDialogButtons.TabIndex = 10;
            //
            // btnSendReport
            //
            btnSendReport.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnSendReport.Size = new Size(150, 44);
            btnSendReport.Text = "Send report";
            btnSendReport.Margin = new Padding(8, 10, 0, 0);
            btnSendReport.Name = "btnSendReport";
            btnSendReport.TabIndex = 11;
            //
            // btnReportCancel
            //
            btnReportCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnReportCancel.Size = new Size(110, 44);
            btnReportCancel.Text = "Cancel";
            btnReportCancel.Variant = ButtonVariant.Ghost;
            btnReportCancel.Margin = new Padding(8, 10, 0, 0);
            btnReportCancel.Name = "btnReportCancel";
            btnReportCancel.TabIndex = 12;
            //
            // ReportBugDialog
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            AcceptButton = btnSendReport;
            CancelButton = btnReportCancel;
            ClientSize = new Size(500, 478);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report a bug";
            Controls.Add(tblRoot);
            Name = "ReportBugDialog";
            tblRoot.ResumeLayout(false);
            flowDialogHeader.ResumeLayout(false);
            pnlBugDescription.ResumeLayout(false);
            hostBugDescription.ResumeLayout(false);
            flowDialogButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            flowDialogHeader.PerformLayout();
            pnlBugDescription.PerformLayout();
            hostBugDescription.PerformLayout();
            flowDialogButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtBugDescription, ErrorIconAlignment.TopRight);
            errorProvider.SetIconPadding(txtBugDescription, -20);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private FlowLayoutPanel flowDialogHeader;
        private Label lblReportTitle;
        private Label lblReportSub;
        private Panel pnlReportTopDivider;
        private Panel pnlBugDescription;
        private CardPanel hostBugDescription;
        private TextBox txtBugDescription;
        private Label lblDescCaption;
        private Panel pnlReportBottomDivider;
        private FlowLayoutPanel flowDialogButtons;
        private ModernButton btnSendReport;
        private ModernButton btnReportCancel;
        private ErrorProvider errorProvider;
    }
}
