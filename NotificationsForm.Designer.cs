namespace instaloop
{
    partial class NotificationsForm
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
            notificationsPanel = new FlowLayoutPanel();
            headerLabel = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // notificationsPanel
            // 
            notificationsPanel.AutoScroll = true;
            notificationsPanel.BackColor = Color.Black;
            notificationsPanel.FlowDirection = FlowDirection.TopDown;
            notificationsPanel.Location = new Point(12, 50);
            notificationsPanel.Name = "notificationsPanel";
            notificationsPanel.Size = new Size(310, 579);
            notificationsPanel.TabIndex = 0;
            notificationsPanel.WrapContents = false;
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            headerLabel.ForeColor = Color.White;
            headerLabel.Location = new Point(54, 9);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(139, 25);
            headerLabel.TabIndex = 1;
            headerLabel.Text = "Уведомления";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(8, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(36, 32);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // NotificationsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(334, 641);
            Controls.Add(pictureBox1);
            Controls.Add(headerLabel);
            Controls.Add(notificationsPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "NotificationsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NotificationsForm";
            Load += NotificationsForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel notificationsPanel;
        private System.Windows.Forms.Label headerLabel;
        private PictureBox pictureBox1;
    }
}