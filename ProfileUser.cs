using instaloop.Models;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Supabase.Postgrest.Constants;

namespace instaloop
{
    public partial class ProfileUser : Form
    {
        private readonly Supabase.Client supabaseClient;
        private User ProfileOwner;

        public ProfileUser(User user)
        {
            InitializeComponent();
            supabaseClient = Globals.GetSupabaseClient();
            ProfileOwner = user;
            SetupUI();
            backBox.Image = Image.FromFile(Globals.BackImagePath);
        }

        private void SetupUI()
        {
            subscribeButton.BackColor = Color.Blue;
            subscribeButton.ForeColor = Color.White;
            subscribeButton.Text = "Подписаться";

            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Icon = new Icon(Globals.LogoicoPath);

            pictureBox2.Image = Image.FromFile(Globals.HomeImagePath);
            pictureBox3.Image = Image.FromFile(Globals.SearchImagePath);
            pictureBox4.Image = Image.FromFile(Globals.AddImagePath);
            pictureBox5.Image = Image.FromFile(Globals.LikeImagePath);
            pictureBox6.Image = Image.FromFile(Globals.loadingPath);

            postsPanel.Padding = new Padding(5);
            postsPanel.AutoScroll = true;
        }

        private async void ProfileUser_Load(object sender, EventArgs e)
        {
            await LoadProfileData(ProfileOwner);
        }

        private async Task LoadProfileData(User user)
        {
            try
            {
                await LoadImage(GlobalUserData.CurrentUser.ProfilePicture.ToString());
                usernameBox.Text = user.Username;
                await LoadImageUser(user.ProfilePicture);
                biotext.Text = user.Bio;

                await UpdateUserStats(user);
                await LoadPostsOfUser(user);
                await UpdateSubscribeButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке профиля: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadImageUser(string url)
        {
            try
            {
                if (!string.IsNullOrEmpty(url))
                {
                    pictureBox1.LoadAsync(url);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateUserStats(User user)
        {
            try
            {
                var userId = user.UserId.ToString();

                var posts = await supabaseClient
                    .From<Post>()
                    .Select("post_id")
                    .Filter("user_id", Operator.Equals, userId)
                    .Get();
                int postsCount = posts.Models.Count;

                var followers = await supabaseClient
                    .From<Follower>()
                    .Select("follower_id")
                    .Filter("user_id", Operator.Equals, userId)
                    .Get();
                int followersCount = followers.Models.Count;

                var following = await supabaseClient
                    .From<Follower>()
                    .Select("follower_id")
                    .Filter("follower_user_id", Operator.Equals, userId)
                    .Get();
                int followingCount = following.Models.Count;

                postsCountLabel.Text = $"{postsCount}";
                followersCountLabel.Text = $"{followersCount}";
                followingCountLabel.Text = $"{followingCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadPostsOfUser(User user)
        {
            try
            {
                ImageHelper.MakeCircular(pictureBox1);
                postsPanel.Controls.Clear();

                var userId = user.UserId.ToString();
                var posts = await supabaseClient
                    .From<Post>()
                    .Select("*")
                    .Filter("user_id", Operator.Equals, userId)
                    .Order("created_at", Ordering.Descending)
                    .Get();

                foreach (var post in posts.Models)
                {
                    await AddPostToPanel(post);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке постов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private const int IMAGE_WIDTH = 300;
        private const int IMAGE_HEIGHT = 250;
        private const int IMAGE_PADDING = 2;

        private async Task AddPostToPanel(Post post)
        {
            try
            {
                var postContainer = new Panel
                {
                    Width = IMAGE_WIDTH,
                    Height = IMAGE_HEIGHT,
                    Margin = new Padding(IMAGE_PADDING),
                };

                var pictureBox = new PictureBox
                {
                    Width = IMAGE_WIDTH,
                    Height = IMAGE_HEIGHT,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Fill,
                    Cursor = Cursors.Hand
                };

                pictureBox.Click += (sender, e) => ShowPostDetails(post);

                if (!string.IsNullOrEmpty(post.MediaUrl))
                {
                    try
                    {
                        using (var client = new System.Net.WebClient())
                        {
                            byte[] imageData = await client.DownloadDataTaskAsync(post.MediaUrl);
                            using (var ms = new System.IO.MemoryStream(imageData))
                            {
                                pictureBox.Image = Image.FromStream(ms);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        pictureBox.Image = Image.FromFile(Globals.ErrorImagePath);
                        MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                postContainer.Controls.Add(pictureBox);
                postsPanel.Controls.Add(postContainer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении поста: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowPostDetails(Post post)
        {
            try
            {
                var postDetails = new PostDetailsForm(post);
                postDetails.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии данных поста: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void subscribeButton_Click(object sender, EventArgs e)
        {
            try
            {
                var currentUser = GlobalUserData.CurrentUser;
                if (currentUser == null)
                {
                    MessageBox.Show("Вы не авторизованы!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (ProfileOwner.UserId == currentUser.UserId)
                {
                    MessageBox.Show("Это ваш профиль!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var existingFollower = await supabaseClient
                    .From<Follower>()
                    .Select("follower_id")
                    .Filter("user_id", Operator.Equals, ProfileOwner.UserId.ToString())
                    .Filter("follower_user_id", Operator.Equals, currentUser.UserId.ToString())
                    .Single();

                if (existingFollower != null)
                {
                    await supabaseClient
                        .From<Follower>()
                        .Filter("follower_id", Operator.Equals, existingFollower.FollowerId.ToString())
                        .Delete();

                    MessageBox.Show("Вы отписались!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var newFollower = new Follower
                    {
                        UserId = ProfileOwner.UserId,
                        FollowerUserId = currentUser.UserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    await supabaseClient.From<Follower>().Insert(newFollower);

                    MessageBox.Show("Вы подписались!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await UpdateUserStats(ProfileOwner);
                await UpdateSubscribeButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при подписке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateSubscribeButtonState()
        {
            try
            {
                var currentUser = GlobalUserData.CurrentUser;
                if (currentUser == null) return;

                var existingFollower = await supabaseClient
                    .From<Follower>()
                    .Select("follower_id")
                    .Filter("user_id", Operator.Equals, ProfileOwner.UserId.ToString())
                    .Filter("follower_user_id", Operator.Equals, currentUser.UserId.ToString())
                    .Single();

                if (existingFollower != null)
                {
                    subscribeButton.BackColor = Color.Gray;
                    subscribeButton.Text = "Отписаться";
                }
                else
                {
                    subscribeButton.BackColor = Color.Blue;
                    subscribeButton.Text = "Подписаться";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении состояния кнопки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var home = new home();
            home.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            var notificationform = new NotificationsForm();
            notificationform.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            try
            {
                var add = new add();
                add.Show();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при открытии формы добавления поста: {ex.Message}");
            }
        }

        private void postsPanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
        }

        private void backBox_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
