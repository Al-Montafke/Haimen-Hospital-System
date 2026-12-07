namespace Haimen_Hospital_System
{
    partial class ErrorPageView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBack = new ModernButton();
            btnRetry = new ModernButton();
            SuspendLayout();
            //
            // btnBack
            //
            btnBack.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnBack.Location = new Point(300, 420);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 44);
            btnBack.TabIndex = 0;
            btnBack.Text = "Go back";
            btnBack.Variant = ButtonVariant.Primary;
            //
            // btnRetry
            //
            btnRetry.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnRetry.Location = new Point(462, 420);
            btnRetry.Name = "btnRetry";
            btnRetry.Size = new Size(140, 44);
            btnRetry.TabIndex = 1;
            btnRetry.Text = "Try again";
            btnRetry.Variant = ButtonVariant.Ghost;
            //
            // ErrorPageView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.FromArgb(250, 247, 242);
            Controls.Add(btnBack);
            Controls.Add(btnRetry);
            Name = "ErrorPageView";
            Size = new Size(900, 560);
            ResumeLayout(false);
        }

        #endregion

        private ModernButton btnBack;
        private ModernButton btnRetry;
    }
}
