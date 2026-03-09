namespace instaloop
{
    partial class Register
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panel1;
        private PictureBox pictureBoxProfilePicture;
        private Button btnRegister;
        private TextBox txtBio;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private TextBox txtUsername;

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
            panel1 = new Panel();
            backBox = new PictureBox();
            pictureBoxProfilePicture = new PictureBox();
            btnRegister = new Button();
            txtBio = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            txtUsername = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)backBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfilePicture).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(backBox);
            panel1.Controls.Add(pictureBoxProfilePicture);
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(txtBio);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtUsername);
            panel1.Location = new Point(-5, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(325, 463);
            panel1.TabIndex = 0;
            // 
            // backBox
            // 
            backBox.BackColor = Color.Transparent;
            backBox.Location = new Point(17, 15);
            backBox.Name = "backBox";
            backBox.Size = new Size(43, 36);
            backBox.SizeMode = PictureBoxSizeMode.StretchImage;
            backBox.TabIndex = 21;
            backBox.TabStop = false;
            backBox.Click += backBox_Click;
            // 
            // pictureBoxProfilePicture
            // 
            pictureBoxProfilePicture.BackColor = Color.Transparent;
            pictureBoxProfilePicture.Location = new Point(96, 15);
            pictureBoxProfilePicture.Name = "pictureBoxProfilePicture";
            pictureBoxProfilePicture.Size = new Size(117, 98);
            pictureBoxProfilePicture.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxProfilePicture.TabIndex = 20;
            pictureBoxProfilePicture.TabStop = false;
            pictureBoxProfilePicture.Click += pictureBoxProfilePicture_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(0, 0, 192);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnRegister.ForeColor = SystemColors.ControlLightLight;
            btnRegister.Location = new Point(68, 402);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(196, 43);
            btnRegister.TabIndex = 18;
            btnRegister.Text = "Зарегистрироваться";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtBio
            // 
            txtBio.BackColor = Color.White;
            txtBio.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtBio.ForeColor = Color.FromArgb(64, 64, 64);
            txtBio.Location = new Point(32, 350);
            txtBio.Multiline = true;
            txtBio.Name = "txtBio";
            txtBio.Size = new Size(254, 34);
            txtBio.TabIndex = 17;
            txtBio.Text = "Биография";
            txtBio.Enter += txtBio_Enter;
            txtBio.Leave += txtBio_Leave;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtPassword.ForeColor = Color.FromArgb(64, 64, 64);
            txtPassword.Location = new Point(32, 280);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(254, 34);
            txtPassword.TabIndex = 16;
            txtPassword.Text = "Пароль";
            txtPassword.Enter += txtPassword_Enter;
            txtPassword.Leave += txtPassword_Leave;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtEmail.ForeColor = Color.FromArgb(64, 64, 64);
            txtEmail.Location = new Point(32, 210);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(254, 34);
            txtEmail.TabIndex = 15;
            txtEmail.Text = "Email";
            txtEmail.Enter += txtEmail_Enter;
            txtEmail.Leave += txtEmail_Leave;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtUsername.ForeColor = Color.FromArgb(64, 64, 64);
            txtUsername.Location = new Point(32, 140);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(254, 34);
            txtUsername.TabIndex = 14;
            txtUsername.Text = "Имя Пользователя";
            txtUsername.Enter += txtUsername_Enter;
            txtUsername.Leave += txtUsername_Leave;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 454);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "instaloop";
            Load += Register_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)backBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfilePicture).EndInit();
            ResumeLayout(false);
        }

        private PictureBox backBox;
    }
}