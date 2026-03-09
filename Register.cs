using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace instaloop
{
    public partial class Register : Form
    {
        private readonly Supabase.Client supabaseClient;
        private string selectedProfilePicturePath;

        public Register()
        {
            InitializeComponent();
            supabaseClient = Globals.GetSupabaseClient();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Icon = new Icon(Globals.LogoicoPath);
            this.ActiveControl = panel1;
            panel1.BackgroundImage = Image.FromFile(Globals.backgroundPath);
            backBox.Image = Image.FromFile(Globals.BackImagePath);
            pictureBoxProfilePicture.Image = Image.FromFile(Globals.UploadImagePath);
            pictureBoxProfilePicture.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxProfilePicture.Cursor = Cursors.Hand;
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string bio = txtBio.Text.Trim();
            string profilePictureUrl = string.Empty;

            if (username == "Имя Пользователя" || email == "Email" || password == "Пароль" || bio == "Биография")
            {
                MessageBox.Show("Пожалуйста, заполните все поля корректно.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(bio))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 3)
            {
                MessageBox.Show("Пароль должен содержать не менее 3 символов.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var existingUsers = await supabaseClient
                    .From<User>()
                    .Where(u => u.Username == username || u.Email == email)
                    .Get();

                if (existingUsers.Models.Count > 0)
                {
                    MessageBox.Show("Имя пользователя или Email уже занято.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!string.IsNullOrEmpty(selectedProfilePicturePath))
                {
                    var imageKit = Globals.GetImageKitClient();
                    byte[] fileBytes = await Task.Run(() => System.IO.File.ReadAllBytes(selectedProfilePicturePath));
                    string fileName = System.IO.Path.GetFileName(selectedProfilePicturePath);

                    FileCreateRequest fileCreateRequest = new FileCreateRequest
                    {
                        file = fileBytes,
                        fileName = fileName
                    };

                    var result = await imageKit.UploadAsync(fileCreateRequest);

                    if (result != null && !string.IsNullOrEmpty(result.url))
                    {
                        profilePictureUrl = result.url;
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при загрузке изображения профиля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

                var newUser = new User
                {
                    UserId = Guid.NewGuid(),
                    Username = username,
                    Email = email,
                    Password = hashedPassword,
                    Bio = bio,
                    ProfilePicture = profilePictureUrl,
                    CreatedAt = DateTime.UtcNow
                };

                var insertResponse = await supabaseClient
                    .From<User>()
                    .Insert(newUser);

                if (insertResponse.Models.Count > 0)
                {
                    MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка при регистрации. Возможно, имя пользователя или email уже существуют.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxProfilePicture_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Файлы изображений |*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Выбрать изображение профиля";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ImageHelper.MakeCircular(pictureBoxProfilePicture);
                    selectedProfilePicturePath = openFileDialog.FileName;
                    pictureBoxProfilePicture.Image = Image.FromFile(selectedProfilePicturePath);
                }
            }
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Имя Пользователя")
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.Black;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (txtUsername.Text == "")
            {
                txtUsername.Text = "Имя Пользователя";
                txtUsername.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Email")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                txtEmail.Text = "Email";
                txtEmail.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Пароль")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (txtPassword.Text == "")
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text = "Пароль";
                txtPassword.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void txtBio_Enter(object sender, EventArgs e)
        {
            if (txtBio.Text == "Биография")
            {
                txtBio.Text = "";
                txtBio.ForeColor = Color.Black;
            }
        }

        private void txtBio_Leave(object sender, EventArgs e)
        {
            if (txtBio.Text == "")
            {
                txtBio.Text = "Биография";
                txtBio.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void backBox_Click(object sender, EventArgs e)
        {
            var login = new loginpage();
            login.Show();
            this.Close();
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }
    }
}