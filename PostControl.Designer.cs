namespace instaloop
{
    partial class PostControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            postPictureBox = new PictureBox();
            likePictureBox = new PictureBox();
            commentPictureBox = new PictureBox();
            likeCountLabel = new Label();
            commentsPanel = new FlowLayoutPanel();
            profilePictureBox = new PictureBox();
            usernameLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)postPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)likePictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)commentPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).BeginInit();
            SuspendLayout();
            // 
            // postPictureBox
            // 
            postPictureBox.Location = new Point(0, 46);
            postPictureBox.Name = "postPictureBox";
            postPictureBox.Size = new Size(300, 264);
            postPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            postPictureBox.TabIndex = 0;
            postPictureBox.TabStop = false;
            // 
            // likePictureBox
            // 
            likePictureBox.Cursor = Cursors.Hand;
            likePictureBox.Location = new Point(10, 316);
            likePictureBox.Name = "likePictureBox";
            likePictureBox.Size = new Size(30, 30);
            likePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            likePictureBox.TabIndex = 1;
            likePictureBox.TabStop = false;
            likePictureBox.Click += likePictureBox_Click;
            // 
            // commentPictureBox
            // 
            commentPictureBox.Cursor = Cursors.Hand;
            commentPictureBox.Location = new Point(52, 316);
            commentPictureBox.Name = "commentPictureBox";
            commentPictureBox.Size = new Size(27, 30);
            commentPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            commentPictureBox.TabIndex = 2;
            commentPictureBox.TabStop = false;
            commentPictureBox.Click += commentPictureBox_Click;
            // 
            // likeCountLabel
            // 
            likeCountLabel.AutoSize = true;
            likeCountLabel.ForeColor = Color.White;
            likeCountLabel.Location = new Point(10, 355);
            likeCountLabel.Name = "likeCountLabel";
            likeCountLabel.Size = new Size(65, 15);
            likeCountLabel.TabIndex = 3;
            likeCountLabel.Text = "Нравится: ";
            // 
            // commentsPanel
            // 
            commentsPanel.AutoScroll = true;
            commentsPanel.Location = new Point(0, 409);
            commentsPanel.Name = "commentsPanel";
            commentsPanel.Size = new Size(300, 51);
            commentsPanel.TabIndex = 4;
            // 
            // profilePictureBox
            // 
            profilePictureBox.Location = new Point(10, 10);
            profilePictureBox.Name = "profilePictureBox";
            profilePictureBox.Size = new Size(32, 30);
            profilePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            profilePictureBox.TabIndex = 5;
            profilePictureBox.TabStop = false;
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.ForeColor = Color.White;
            usernameLabel.Location = new Point(52, 18);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(60, 15);
            usernameLabel.TabIndex = 6;
            usernameLabel.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(101, 391);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 7;
            label1.Text = "Комментарии";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(11, 374);
            label2.Name = "label2";
            label2.Size = new Size(128, 15);
            label2.TabIndex = 8;
            label2.Text = "Username : description";
            // 
            // PostControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(usernameLabel);
            Controls.Add(profilePictureBox);
            Controls.Add(commentsPanel);
            Controls.Add(likeCountLabel);
            Controls.Add(commentPictureBox);
            Controls.Add(likePictureBox);
            Controls.Add(postPictureBox);
            Margin = new Padding(0, 0, 0, 10);
            Name = "PostControl";
            Size = new Size(299, 460);
            ((System.ComponentModel.ISupportInitialize)postPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)likePictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)commentPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.PictureBox postPictureBox;
        private System.Windows.Forms.PictureBox likePictureBox;
        private System.Windows.Forms.PictureBox commentPictureBox;
        private System.Windows.Forms.Label likeCountLabel;
        private System.Windows.Forms.FlowLayoutPanel commentsPanel;
        private System.Windows.Forms.PictureBox profilePictureBox;
        private System.Windows.Forms.Label usernameLabel;
        private Label label1;
        private Label label2;
    }
}