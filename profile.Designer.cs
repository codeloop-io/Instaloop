namespace instaloop
{
    partial class profile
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
            menuStrip1 = new MenuStrip();
            nameToolStripMenuItem = new ToolStripMenuItem();
            СменитьаккаунтToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            label2 = new Label();
            button2 = new Button();
            button1 = new Button();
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
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Black;
            menuStrip1.Items.AddRange(new ToolStripItem[] { nameToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(314, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // nameToolStripMenuItem
            // 
            nameToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { СменитьаккаунтToolStripMenuItem });
            nameToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            nameToolStripMenuItem.ImageAlign = ContentAlignment.MiddleRight;
            nameToolStripMenuItem.Name = "nameToolStripMenuItem";
            nameToolStripMenuItem.Size = new Size(49, 20);
            nameToolStripMenuItem.Text = "name";
            // 
            // СменитьаккаунтToolStripMenuItem
            // 
            СменитьаккаунтToolStripMenuItem.BackColor = Color.Black;
            СменитьаккаунтToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            СменитьаккаунтToolStripMenuItem.Name = "СменитьаккаунтToolStripMenuItem";
            СменитьаккаунтToolStripMenuItem.Size = new Size(167, 22);
            СменитьаккаунтToolStripMenuItem.Text = "Сменить аккаунт";
            СменитьаккаунтToolStripMenuItem.Click += СменитьаккаунтToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(followingCountLabel);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(followersCountLabel);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(postsCountLabel);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(biotext);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(321, 197);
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
            // button2
            // 
            button2.BackColor = Color.FromArgb(64, 64, 64);
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(197, 126);
            button2.Name = "button2";
            button2.Size = new Size(112, 23);
            button2.TabIndex = 9;
            button2.Text = "Обновить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 64, 64);
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(10, 126);
            button1.Name = "button1";
            button1.Size = new Size(156, 23);
            button1.TabIndex = 8;
            button1.Text = "Редактировать профиль";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            postsPanel.Size = new Size(321, 339);
            postsPanel.TabIndex = 2;
            postsPanel.Paint += postsPanel_Paint;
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
            panel2.Size = new Size(314, 44);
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
            pictureBox3.Click += pictureBox3_Click;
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
            // profile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 598);
            Controls.Add(panel2);
            Controls.Add(postsPanel);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStrip1;
            Name = "profile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "instaloop";
            Load += profile_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem nameToolStripMenuItem;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label biotext;
        private Label label1;
        private Label followingCountLabel;
        private Label label6;
        private Label followersCountLabel;
        private Label label4;
        private Label postsCountLabel;
        private Button button2;
        private Button button1;
        private Label label2;
        private FlowLayoutPanel postsPanel;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private ToolStripMenuItem СменитьаккаунтToolStripMenuItem;
    }
}