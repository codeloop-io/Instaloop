using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace instaloop
{
    public partial class SearchForm : Form
    {
        private readonly Supabase.Client supabaseClient;

        public SearchForm()
        {
            InitializeComponent();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Icon = new Icon(Globals.LogoicoPath);
            supabaseClient = Globals.GetSupabaseClient();
            pictureBox2.Image = Image.FromFile(Globals.HomeImagePath);
            pictureBox3.Image = Image.FromFile(Globals.SearchImagePath);
            pictureBox4.Image = Image.FromFile(Globals.AddImagePath);
            pictureBox5.Image = Image.FromFile(Globals.LikeImagePath);
            pictureBox6.Image = Image.FromFile(Globals.loadingPath);
        }

        private async void searchButton_Click(object sender, EventArgs e)
        {
            string searchQuery = searchTextBox.Text.Trim();

            if (string.IsNullOrEmpty(searchQuery))
                return;

            await SearchUsers(searchQuery);
        }

        private async Task LoadImage(string url)
        {
            try
            {
                if (!string.IsNullOrEmpty(url))
                {
                    pictureBox6.LoadAsync(url);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
            }
        }

        private async Task SearchUsers(string searchQuery)
        {
            try
            {
                resultsPanel.Controls.Clear();

                var response = await supabaseClient
                    .From<User>()
                    .Select("*")
                    .Filter("username", Supabase.Postgrest.Constants.Operator.ILike, $"%{searchQuery}%")
                    .Get();

                var filteredUsers = response.Models
                    .Where(user => user.Username != GlobalUserData.CurrentUser.Username)
                    .ToList();

                if (filteredUsers.Count == 0)
                {
                    var notFoundLabel = new Label
                    {
                        Text = "Пользователь не найден!",
                        ForeColor = Color.Red,
                        AutoSize = true
                    };
                    resultsPanel.Controls.Add(notFoundLabel);
                }
                else
                {
                    foreach (var user in filteredUsers)
                    {
                        AddUserResultToPanel(user);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }
        }

        private void AddUserResultToPanel(User user)
        {
            var userPanel = new Panel
            {
                Width = 280,
                Height = 60,
                BackColor = Color.Black,
                Margin = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle
            };

            var avatarPictureBox = new PictureBox
            {
                Width = 50,
                Height = 50,
                Location = new Point(5, 5),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            if (!string.IsNullOrEmpty(user.ProfilePicture))
            {
                try
                {
                    avatarPictureBox.LoadAsync(user.ProfilePicture);
                    avatarPictureBox.LoadCompleted += (s, e) =>
                    {
                        ImageHelper.MakeCircular(avatarPictureBox);
                    };
                }
                catch
                {
                    avatarPictureBox.Image = Image.FromFile(Globals.ErrorImagePath);
                    ImageHelper.MakeCircular(avatarPictureBox);
                }
            }
            else
            {
                avatarPictureBox.Image = Image.FromFile(Globals.ErrorImagePath);
                ImageHelper.MakeCircular(avatarPictureBox);
            }

            var usernameLabel = new Label
            {
                Text = user.Username,
                Location = new Point(65, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White
            };

            userPanel.Click += (sender, e) => OpenUserProfile(user);
            avatarPictureBox.Click += (sender, e) => OpenUserProfile(user);
            usernameLabel.Click += (sender, e) => OpenUserProfile(user);

            userPanel.Controls.Add(avatarPictureBox);
            userPanel.Controls.Add(usernameLabel);
            resultsPanel.Controls.Add(userPanel);
        }

        private void OpenUserProfile(User user)
        {
            var profileUserForm = new ProfileUser(user);
            profileUserForm.Show();
        }

        private async void SearchForm_Load(object sender, EventArgs e)
        {
            await LoadImage(GlobalUserData.CurrentUser.ProfilePicture);
            ImageHelper.MakeCircular(pictureBox6);
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            try
            {
                var profileForm = new profile();
                profileForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка открытия профиля: {ex.Message}");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            try
            {
                var home = new home();
                home.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при открытии: {ex.Message}");
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            try
            {
                var notification = new NotificationsForm();
                notification.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при открытии профиля: {ex.Message}");
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            try
            {
                var add = new add();
                add.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при открытии профиля: {ex.Message}");
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
