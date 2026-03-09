using System.Drawing.Text;
using Supabase;
using BCrypt.Net;
using static Supabase.Postgrest.Constants;
using Microsoft.Win32;

namespace instaloop
{
    public partial class loginpage : Form
    {
        private readonly Supabase.Client supabaseClient;

        public loginpage()
        {
            InitializeComponent();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Icon = new Icon(Globals.LogoicoPath);
            panel1.BackgroundImage = Image.FromFile(Globals.backgroundPath);
            label1.Focus();
            this.ActiveControl = label1;
            supabaseClient = Globals.GetSupabaseClient();

            pictureBox1.Image = Image.FromFile(Globals.loadingPath);
            pictureBox1.Visible = false;
        }

        private void loginpage_Load_1(object sender, EventArgs e)
        {
            PrivateFontCollection pfc = new PrivateFontCollection();
            pfc.AddFontFile(Globals.FontPath);

            label1.Font = new Font(pfc.Families[0], 20);
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Имя пользователя")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "Имя пользователя";
                textBox1.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Пароль")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                textBox2.Text = "Пароль";
                textBox2.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                pictureBox1.Visible = true;
                string usernameOrEmail = textBox1.Text.Trim();
                string password = textBox2.Text.Trim();

                if (string.IsNullOrEmpty(usernameOrEmail) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля!", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = await supabaseClient
                    .From<User>()
                    .Select("*")
                    .Filter("username", Operator.Equals, usernameOrEmail)
                    .Single();

                if (user == null)
                {
                    user = await supabaseClient
                        .From<User>()
                        .Select("*")
                        .Filter("email", Operator.Equals, usernameOrEmail)
                        .Single();
                }

                if (user != null)
                {
                    if (BCrypt.Net.BCrypt.Verify(password, user.Password))
                    {
                        GlobalUserData.CurrentUser = user;
                        var profile = new profile();
                        profile.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неверный пароль!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Пользователь с таким именем пользователя/адресом электронной почты не найден!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                pictureBox1.Visible = false;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            var changepass = new ChangePass();
            changepass.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            var reg = new Register();
            reg.Show();
            this.Hide();
        }
    }
}