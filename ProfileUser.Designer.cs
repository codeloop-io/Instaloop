namespace instaloop
{
    partial class ProfileUser
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label biotext;
        private Label label1;
        private Label followingCountLabel;
        private Label label6;
        private Label followersCountLabel;
        private Label label4;
        private Label postsCountLabel;
        private Button subscribeButton;
        private Label label2;
        private FlowLayoutPanel postsPanel;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label2 = new Label();
            subscribeButton = new Button();
            followingCountLabel = new Label();
            label6 = new Label();
            followersCountLabel = new Label();
            label4 = new Label();
            postsCountLabel = new Label();
            label1 = new Label();
            biotext = new Label();
            pictureBox1 = new PictureBox();
            postsPanel = new FlowLayoutPanel();
            panel2 = new Panel();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel3 = new Panel();
            backBox = new PictureBox();
            usernameBox = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)backBox).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(subscribeButton);
            panel1.Controls.Add(followingCountLabel);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(followersCountLabel);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(postsCountLabel);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(biotext);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(334, 197);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(90, 163);
            label2.Name = "label2";
            label2.Size = new Size(142, 30);
            label2.TabIndex = 10;
            label2.Text = "Публикации";
            // 
            // subscribeButton
            // 
            subscribeButton.BackColor = Color.Blue;
            subscribeButton.FlatStyle = FlatStyle.Flat;
            subscribeButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            subscribeButton.ForeColor = Color.White;
            subscribeButton.Location = new Point(10, 126);
            subscribeButton.Name = "subscribeButton";
            subscribeButton.Size = new Size(299, 23);
            subscribeButton.TabIndex = 8;
            subscribeButton.Text = "Подписаться";
            subscribeButton.UseVisualStyleBackColor = false;
            subscribeButton.Click += subscribeButton_Click;
            // 
            // followingCountLabel
            // 
            followingCountLabel.AutoSize = true;
            followingCountLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            followingCountLabel.ForeColor = SystemColors.ControlLightLight;
            followingCountLabel.Location = new Point(273, 18);
            followingCountLabel.Name = "followingCountLabel";
            followingCountLabel.Size = new Size(15, 17);
            followingCountLabel.TabIndex = 7;
            followingCountLabel.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(247, 42);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 6;
            label6.Text = "Подписки";
            // 
            // followersCountLabel
            // 
            followersCountLabel.AutoSize = true;
            followersCountLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            followersCountLabel.ForeColor = SystemColors.ControlLightLight;
            followersCountLabel.Location = new Point(197, 18);
            followersCountLabel.Name = "followersCountLabel";
            followersCountLabel.Size = new Size(15, 17);
            followersCountLabel.TabIndex = 5;
            followersCountLabel.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(168, 42);
            label4.Name = "label4";
            label4.Size = new Size(76, 15);
            label4.TabIndex = 4;
            label4.Text = "Подписчики";
            // 
            // postsCountLabel
            // 
            postsCountLabel.AutoSize = true;
            postsCountLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            postsCountLabel.ForeColor = SystemColors.ControlLightLight;
            postsCountLabel.Location = new Point(119, 18);
            postsCountLabel.Name = "postsCountLabel";
            postsCountLabel.Size = new Size(15, 17);
            postsCountLabel.TabIndex = 3;
            postsCountLabel.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(90, 42);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 2;
            label1.Text = "Публикации";
            // 
            // biotext
            // 
            biotext.AutoSize = true;
            biotext.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            biotext.ForeColor = SystemColors.ControlLightLight;
            biotext.Location = new Point(5, 84);
            biotext.Name = "biotext";
            biotext.Size = new Size(28, 19);
            biotext.TabIndex = 1;
            biotext.Text = "bio";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(10, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(71, 65);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // postsPanel
            // 
            postsPanel.BackColor = Color.Black;
            postsPanel.Location = new Point(0, 216);
            postsPanel.Name = "postsPanel";
            postsPanel.Size = new Size(334, 339);
            postsPanel.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(pictureBox2);
            panel2.Location = new Point(0, 554);
            panel2.Name = "panel2";
            panel2.Size = new Size(334, 44);
            panel2.TabIndex = 3;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.Transparent;
            pictureBox6.Location = new Point(270, 7);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(35, 30);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 4;
            pictureBox6.TabStop = false;
            pictureBox6.Click += pictureBox6_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Location = new Point(205, 7);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(35, 30);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 3;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Location = new Point(140, 7);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(35, 30);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 2;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Location = new Point(75, 7);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 30);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Location = new Point(10, 7);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 30);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Black;
            panel3.Controls.Add(backBox);
            panel3.Controls.Add(usernameBox);
            panel3.Location = new Point(0, -3);
            panel3.Name = "panel3";
            panel3.Size = new Size(334, 28);
            panel3.TabIndex = 4;
            // 
            // backBox
            // 
            backBox.Location = new Point(12, 5);
            backBox.Name = "backBox";
            backBox.Size = new Size(24, 20);
            backBox.SizeMode = PictureBoxSizeMode.StretchImage;
            backBox.TabIndex = 1;
            backBox.TabStop = false;
            backBox.Click += backBox_Click;
            // 
            // usernameBox
            // 
            usernameBox.AutoSize = true;
            usernameBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            usernameBox.ForeColor = SystemColors.ControlLightLight;
            usernameBox.Location = new Point(42, 7);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(68, 17);
            usernameBox.TabIndex = 0;
            usernameBox.Text = "username";
            // 
            // ProfileUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 598);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(postsPanel);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "ProfileUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "instaloop";
            Load += ProfileUser_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)backBox).EndInit();
            ResumeLayout(false);
        }

        private Panel panel3;
        private Label usernameBox;
        private PictureBox backBox;
    }
}