namespace instaloop
{
    partial class PostDetailsForm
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
            mainPanel = new TableLayoutPanel();
            imagePanel = new PictureBox();
            infoPanel = new Panel();
            pictureBox1 = new PictureBox();
            panel3 = new Panel();
            commentTextBox = new TextBox();
            panel4 = new Panel();
            dateLabel = new Label();
            label2 = new Label();
            likeCountLabel = new Label();
            panel2 = new Panel();
            panel1 = new Panel();
            profilePictureBox = new PictureBox();
            usernameLabel = new Label();
            likePictureBox = new PictureBox();
            commentsPanel = new FlowLayoutPanel();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imagePanel).BeginInit();
            infoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)likePictureBox).BeginInit();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.ColumnCount = 2;
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            mainPanel.Controls.Add(imagePanel, 0, 0);
            mainPanel.Controls.Add(infoPanel, 1, 0);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.RowCount = 1;
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            mainPanel.Size = new Size(800, 600);
            mainPanel.TabIndex = 0;
            // 
            // imagePanel
            // 
            imagePanel.BackColor = Color.Black;
            imagePanel.Dock = DockStyle.Fill;
            imagePanel.Location = new Point(3, 3);
            imagePanel.Name = "imagePanel";
            imagePanel.Size = new Size(554, 594);
            imagePanel.SizeMode = PictureBoxSizeMode.Zoom;
            imagePanel.TabIndex = 0;
            imagePanel.TabStop = false;
            // 
            // infoPanel
            // 
            infoPanel.BackColor = Color.Black;
            infoPanel.Controls.Add(pictureBox1);
            infoPanel.Controls.Add(panel3);
            infoPanel.Controls.Add(commentTextBox);
            infoPanel.Controls.Add(panel4);
            infoPanel.Controls.Add(dateLabel);
            infoPanel.Controls.Add(label2);
            infoPanel.Controls.Add(likeCountLabel);
            infoPanel.Controls.Add(panel2);
            infoPanel.Controls.Add(panel1);
            infoPanel.Controls.Add(profilePictureBox);
            infoPanel.Controls.Add(usernameLabel);
            infoPanel.Controls.Add(likePictureBox);
            infoPanel.Controls.Add(commentsPanel);
            infoPanel.Dock = DockStyle.Fill;
            infoPanel.Location = new Point(563, 3);
            infoPanel.Name = "infoPanel";
            infoPanel.Padding = new Padding(10);
            infoPanel.Size = new Size(234, 594);
            infoPanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(186, 543);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 43);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(64, 64, 64);
            panel3.ForeColor = Color.FromArgb(64, 64, 64);
            panel3.Location = new Point(13, 535);
            panel3.Name = "panel3";
            panel3.Size = new Size(208, 2);
            panel3.TabIndex = 14;
            // 
            // commentTextBox
            // 
            commentTextBox.BackColor = Color.Black;
            commentTextBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            commentTextBox.ForeColor = Color.FromArgb(64, 64, 64);
            commentTextBox.Location = new Point(13, 543);
            commentTextBox.Multiline = true;
            commentTextBox.Name = "commentTextBox";
            commentTextBox.Size = new Size(167, 43);
            commentTextBox.TabIndex = 17;
            commentTextBox.Text = "Добавьте комментарий...";
            commentTextBox.Enter += commentTextBox_Enter;
            commentTextBox.Leave += commentTextBox_Leave;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(64, 64, 64);
            panel4.ForeColor = Color.FromArgb(64, 64, 64);
            panel4.Location = new Point(13, 592);
            panel4.Name = "panel4";
            panel4.Size = new Size(208, 2);
            panel4.TabIndex = 13;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.ForeColor = Color.White;
            dateLabel.Location = new Point(13, 506);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(28, 15);
            dateLabel.TabIndex = 14;
            dateLabel.Text = "info";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(13, 45);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 10;
            label2.Text = "info";
            // 
            // likeCountLabel
            // 
            likeCountLabel.AutoSize = true;
            likeCountLabel.ForeColor = Color.White;
            likeCountLabel.Location = new Point(13, 479);
            likeCountLabel.Name = "likeCountLabel";
            likeCountLabel.Size = new Size(65, 15);
            likeCountLabel.TabIndex = 13;
            likeCountLabel.Text = "Нравится: ";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(64, 64, 64);
            panel2.ForeColor = Color.FromArgb(64, 64, 64);
            panel2.Location = new Point(13, 426);
            panel2.Name = "panel2";
            panel2.Size = new Size(208, 2);
            panel2.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.ForeColor = Color.FromArgb(64, 64, 64);
            panel1.Location = new Point(13, 69);
            panel1.Name = "panel1";
            panel1.Size = new Size(208, 2);
            panel1.TabIndex = 11;
            // 
            // profilePictureBox
            // 
            profilePictureBox.Location = new Point(13, 9);
            profilePictureBox.Name = "profilePictureBox";
            profilePictureBox.Size = new Size(32, 30);
            profilePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            profilePictureBox.TabIndex = 9;
            profilePictureBox.TabStop = false;
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.BackColor = Color.Transparent;
            usernameLabel.ForeColor = SystemColors.ControlLightLight;
            usernameLabel.Location = new Point(57, 15);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(59, 15);
            usernameLabel.TabIndex = 8;
            usernameLabel.Text = "username";
            // 
            // likePictureBox
            // 
            likePictureBox.Cursor = Cursors.Hand;
            likePictureBox.Location = new Point(13, 434);
            likePictureBox.Name = "likePictureBox";
            likePictureBox.Size = new Size(30, 30);
            likePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            likePictureBox.TabIndex = 6;
            likePictureBox.TabStop = false;
            likePictureBox.Click += likePictureBox_Click;
            // 
            // commentsPanel
            // 
            commentsPanel.AutoScroll = true;
            commentsPanel.Location = new Point(13, 72);
            commentsPanel.Name = "commentsPanel";
            commentsPanel.Size = new Size(208, 353);
            commentsPanel.TabIndex = 5;
            // 
            // PostDetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 600);
            Controls.Add(mainPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PostDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "instaloop";
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)imagePanel).EndInit();
            infoPanel.ResumeLayout(false);
            infoPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)likePictureBox).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel mainPanel;
        private System.Windows.Forms.PictureBox imagePanel;
        private System.Windows.Forms.Panel infoPanel;
        private FlowLayoutPanel commentsPanel;
        private PictureBox likePictureBox;
        private Label usernameLabel;
        private PictureBox profilePictureBox;
        private Label label2;
        private Panel panel1;
        private Panel panel2;
        private Label likeCountLabel;
        private Label dateLabel;
        private Panel panel4;
        private PictureBox pictureBox1;
        private Panel panel3;
        private TextBox commentTextBox;
    }
}