namespace instaloop
{
    partial class editprofile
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
            panel1 = new Panel();
            backBox = new PictureBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            usernameBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            bioBox = new TextBox();
            button1 = new Button();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)backBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(backBox);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(318, 40);
            panel1.TabIndex = 1;
            // 
            // backBox
            // 
            backBox.Location = new Point(5, 8);
            backBox.Name = "backBox";
            backBox.Size = new Size(31, 23);
            backBox.SizeMode = PictureBoxSizeMode.StretchImage;
            backBox.TabIndex = 1;
            backBox.TabStop = false;
            backBox.Click += backBox_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(50, 8);
            label1.Name = "label1";
            label1.Size = new Size(242, 25);
            label1.TabIndex = 0;
            label1.Text = "Редактировать профиль";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(103, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(98, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Cursor = Cursors.Hand;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.DarkTurquoise;
            label2.Location = new Point(92, 143);
            label2.Name = "label2";
            label2.Size = new Size(121, 21);
            label2.TabIndex = 3;
            label2.Text = "Изменить фото";
            label2.Click += label2_Click;
            // 
            // usernameBox
            // 
            usernameBox.BackColor = Color.Black;
            usernameBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            usernameBox.ForeColor = SystemColors.ControlLightLight;
            usernameBox.Location = new Point(12, 193);
            usernameBox.Multiline = true;
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(280, 34);
            usernameBox.TabIndex = 12;
            usernameBox.Text = "username";
            usernameBox.Enter += usernameBox_Enter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(12, 175);
            label3.Name = "label3";
            label3.Size = new Size(109, 15);
            label3.TabIndex = 13;
            label3.Text = "Имя пользователя";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(12, 242);
            label4.Name = "label4";
            label4.Size = new Size(68, 15);
            label4.TabIndex = 15;
            label4.Text = "Биография";
            // 
            // bioBox
            // 
            bioBox.BackColor = Color.Black;
            bioBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            bioBox.ForeColor = SystemColors.ControlLightLight;
            bioBox.Location = new Point(12, 260);
            bioBox.Multiline = true;
            bioBox.Name = "bioBox";
            bioBox.Size = new Size(280, 93);
            bioBox.TabIndex = 14;
            bioBox.Text = "bio";
            bioBox.Enter += bioBox_Enter;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(12, 541);
            button1.Name = "button1";
            button1.Size = new Size(280, 49);
            button1.TabIndex = 16;
            button1.Text = "Редактировать";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(65, 383);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(169, 133);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            // 
            // editprofile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(318, 602);
            Controls.Add(pictureBox2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(bioBox);
            Controls.Add(label3);
            Controls.Add(usernameBox);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "editprofile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "editprofile";
            Load += editprofile_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)backBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox backBox;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox usernameBox;
        private Label label3;
        private Label label4;
        private TextBox bioBox;
        private Button button1;
        private PictureBox pictureBox2;
    }
}