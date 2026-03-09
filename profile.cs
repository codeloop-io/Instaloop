using instaloop.Models;
using Supabase.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Supabase.Postgrest.Constants;

namespace instaloop
{
    public partial class profile : Form
    {
        private readonly Supabase.Client supabaseClient;
        private const int IMAGE_WIDTH = 300;
        private const int IMAGE_HEIGHT = 250;
        private const int IMAGE_PADDING = 2;

        public profile()
        {
            InitializeComponent();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            pictureBox1.Image = Image.FromFile(Globals.loadingPath);
            this.Icon = new Icon(Globals.LogoicoPath);
            supabaseClient = Globals.GetSupabaseClient();
            pictureBox2.Image = Image.FromFile(Globals.HomeImagePath);
            pictureBox3.Image = Image.FromFile(Globals.SearchImagePath);
            pictureBox4.Image = Image.FromFile(Globals.AddImagePath);
            pictureBox5.Image = Image.FromFile(Globals.LikeImagePath);
            pictureBox6.Image = Image.FromFile(Globals.loadingPath);
            postsPanel.Padding = new Padding(5);
            postsPanel.AutoScroll = true;
        }

        private async Task RefreshProfileData()
        {
            try
            {
                await LoadImage(GlobalUserData.CurrentUser.ProfilePicture);
                ImageHelper.MakeCircular(pictureBox1);
                ImageHelper.MakeCircularWithWhiteBorder(pictureBox6);
                await UpdateUserStats();
                await LoadPosts();
                biotext.Text = GlobalUserData.CurrentUser.Bio;
                nameToolStripMenuItem.Image = Image.FromFile(Globals.downarrowPath);
                nameToolStripMenuItem.Text = GlobalUserData.CurrentUser.Username;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке профиля: {ex.Message}");
            }
        }

        private async void profile_Load(object sender, EventArgs e)
        {
            await RefreshProfileData();
        }

        private async Task LoadImage(string url)
        {
            try
            {
                if (!string.IsNullOrEmpty(url))
                {
                    pictureBox1.LoadAsync(url);
                    pictureBox6.LoadAsync(url);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}");
            }
        }

        private async Task UpdateUserStats()
        {
            try
            {
                var userId = GlobalUserData.CurrentUser.UserId.ToString();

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
                MessageBox.Show($"Ошибка при получении данных: {ex.Message}");
            }
        }

        private async Task LoadPosts()
        {
            try
            {
                postsPanel.Controls.Clear();

                var userId = GlobalUserData.CurrentUser.UserId;
                var posts = await supabaseClient
                    .From<Post>()
                    .Select("*")
                    .Filter("user_id", Operator.Equals, userId.ToString())
                    .Order("created_at", Ordering.Descending)
                    .Get();

                foreach (var post in posts.Models)
                {
                    await AddPostToPanel(post);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке постов: {ex.Message}");
            }
        }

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
                            using (var ms = new MemoryStream(imageData))
                            {
                                pictureBox.Image = Image.FromStream(ms);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        pictureBox.Image = Image.FromFile(Globals.ErrorImagePath);
                        MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}");
                    }
                }

                postContainer.Controls.Add(pictureBox);
                postsPanel.Controls.Add(postContainer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении поста: {ex.Message}");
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
                MessageBox.Show($"Ошибка при открытии информации поста: {ex.Message}");
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var home = new home();
            home.Show();
            this.Hide();
        }

        private void postsPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void СменитьаккаунтToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var loginpage = new loginpage();
            loginpage.Show();
            this.Hide();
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
                Debug.WriteLine($"Ошибка при открытии профиля: {ex.Message}");
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            await RefreshProfileData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var editprofile = new editprofile();
                editprofile.Show();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при открытии профиля: {ex.Message}");
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            var notificationform = new NotificationsForm();
            notificationform.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                var search = new SearchForm();
                search.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при открытии профиля: {ex.Message}");
            }

        }
    }
}
