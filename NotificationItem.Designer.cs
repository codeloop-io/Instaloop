namespace instaloop
{
    partial class NotificationItem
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            profilePictureBox = new PictureBox();
            notificationLabel = new Label();
            timeLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).BeginInit();
            SuspendLayout();
            // 
            // profilePictureBox
            // 
            profilePictureBox.BackColor = Color.Gray;
            profilePictureBox.Location = new Point(14, 27);
            profilePictureBox.Name = "profilePictureBox";
            profilePictureBox.Size = new Size(50, 50);
            profilePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            profilePictureBox.TabIndex = 0;
            profilePictureBox.TabStop = false;
            // 
            // notificationLabel
            // 
            notificationLabel.AutoSize = true;
            notificationLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            notificationLabel.ForeColor = Color.White;
            notificationLabel.Location = new Point(70, 10);
            notificationLabel.MaximumSize = new Size(220, 0);
            notificationLabel.Name = "notificationLabel";
            notificationLabel.Size = new Size(107, 19);
            notificationLabel.TabIndex = 1;
            notificationLabel.Text = "Notification Text";
            // 
            // timeLabel
            // 
            timeLabel.AutoSize = true;
            timeLabel.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            timeLabel.ForeColor = Color.Gray;
            timeLabel.Location = new Point(70, 88);
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(38, 13);
            timeLabel.TabIndex = 2;
            timeLabel.Text = "2 мин";
            // 
            // NotificationItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(timeLabel);
            Controls.Add(notificationLabel);
            Controls.Add(profilePictureBox);
            Name = "NotificationItem";
            Size = new Size(300, 110);
            Load += NotificationItem_Load;
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox profilePictureBox;
        private System.Windows.Forms.Label notificationLabel;
        private System.Windows.Forms.Label timeLabel;
    }
}