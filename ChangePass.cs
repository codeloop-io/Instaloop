using System;
using System.Windows.Forms;
using Supabase;
using instaloop.Models;
using BCrypt.Net;
using System.Threading.Tasks;
using System.Drawing.Text;

namespace instaloop
{
    public partial class ChangePass : Form
    {
        private readonly Supabase.Client supabaseClient;

        public ChangePass()
        {
            InitializeComponent();
            supabaseClient = Globals.GetSupabaseClient();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Icon = new Icon(Globals.LogoicoPath);
            panel1.BackgroundImage = Image.FromFile(Globals.backgroundPath);
            panel1.Focus();
            pictureBox1.Image = Image.FromFile(Globals.BackImagePath);
            pictureBox2.Image = Image.FromFile(Globals.loadingPath);
            pictureBox2.Visible = false;
            this.ActiveControl = panel1;
        }

        private async void btnChange_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();

            pictureBox2.Visible = true;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(newPassword))
            {
                pictureBox2.Visible = false;
                MessageBox.Show("Пожалуйста, заполните все поля.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword.Length < 3)
            {
                pictureBox2.Visible = false;
                MessageBox.Show("Пароль должен содержать не менее 3 символов.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var response = await supabaseClient
                    .From<User>()
                    .Where(u => u.Username == username)
                    .Get();

                if (response.Models.Count == 0)
                {
                    pictureBox2.Visible = false;
                    MessageBox.Show("Пользователь не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var user = response.Models[0];
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                user.Password = hashedPassword;

                var updateResponse = await supabaseClient
                    .From<User>()
                    .Update(user);

                if (updateResponse != null && updateResponse.Models.Count > 0)
                {
                    pictureBox2.Visible = false;
                    MessageBox.Show("Пароль успешно изменен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    pictureBox2.Visible = false;
                    MessageBox.Show("Не удалось изменить пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                pictureBox2.Visible = false;
                MessageBox.Show($"Ошибка при изменении пароля: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangePass_Load(object sender, EventArgs e)
        {
            PrivateFontCollection pfc = new PrivateFontCollection();
            pfc.AddFontFile(Globals.FontPath);

            label1.Font = new Font(pfc.Families[0], 20);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var login = new loginpage();
            login.Show();
            this.Hide();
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

        private void txtNewPassword_Enter(object sender, EventArgs e)
        {
            if (txtNewPassword.Text == "Новый Пароль")
            {
                txtNewPassword.Text = "";
                txtNewPassword.ForeColor = Color.Black;
            }
        }

        private void txtNewPassword_Leave(object sender, EventArgs e)
        {
            if (txtNewPassword.Text == "")
            {
                txtNewPassword.Text = "Новый Пароль";
                txtNewPassword.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }
    }
}