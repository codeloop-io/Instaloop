using instaloop.Models;
using System.Diagnostics;
using System.Drawing.Text;
using System.Net;
using static Supabase.Postgrest.Constants;

namespace instaloop
{
    public partial class home : Form
    {
        private readonly Supabase.Client supabaseClient;
        private readonly StoryService _storyService;
        private readonly FlowLayoutPanel storiesPanel;

        public home()
        {
            InitializeComponent();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Icon = new Icon(Globals.LogoicoPath);

            supabaseClient = Globals.GetSupabaseClient();
            _storyService = new StoryService(supabaseClient);

            storiesPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 30),
                Size = new Size(this.Width, 100),
                BackColor = Color.Black,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(10, 10, 10, 10)
            };

            LoadMainImages();
            InitializeStoriesPanel();
        }

        private async Task LoadPosts()
        {
            try
            {
                postsPanel.Controls.Clear();

                var currentUserId = GlobalUserData.CurrentUser.UserId.ToString();

                var followersResponse = await supabaseClient
                    .From<Follower>()
                    .Select("user_id")
                    .Filter("follower_user_id", Operator.Equals, currentUserId)
                    .Get();

                var followedUserIds = followersResponse.Models.Select(f => f.UserId.ToString()).ToList();

                if (followedUserIds.Count == 0)
                {
                    MessageBox.Show("Вы пока не подписаны ни на одного пользователя.", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var postsResponse = await supabaseClient
                    .From<Post>()
                    .Select("*")
                    .Filter("user_id", Operator.In, followedUserIds.ToArray())
                    .Order("created_at", Ordering.Descending)
                    .Get();

                var posts = postsResponse.Models;

                if (posts.Count == 0)
                {
                    MessageBox.Show("Нет постов для отображения.", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var post in posts)
                {
                    try
                    {
                        var userResponse = await supabaseClient
                            .From<Models.User>()
                            .Select("*")
                            .Filter("user_id", Operator.Equals, post.UserId.ToString())
                            .Single();

                        if (userResponse != null)
                        {
                            post.User = userResponse as Models.User;
                            var postControl = new PostControl(post);
                            postsPanel.Controls.Add(postControl);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Ошибка загрузки данных пользователя для поста {post.PostId}: {ex.Message}");
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке постов: {ex.Message}");
                Debug.WriteLine($"Ошибка при загрузке постов: {ex.Message}");
            }
        }

        private void LoadMainImages()
        {
            try
            {
                pictureBox2.Image = Image.FromFile(Globals.InHomeImagePath);
                pictureBox3.Image = Image.FromFile(Globals.SearchImagePath);
                pictureBox4.Image = Image.FromFile(Globals.AddImagePath);
                pictureBox5.Image = Image.FromFile(Globals.LikeImagePath);
                pictureBox6.Image = Image.FromFile(Globals.loadingPath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при загрузке главных изображений: {ex.Message}");
            }
        }

        private void InitializeStoriesPanel()
        {
            try
            {
                if (!panel1.Controls.Contains(storiesPanel))
                {
                    panel1.Controls.Add(storiesPanel);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при инициализации панели историй: {ex.Message}");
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
                Debug.WriteLine($"Ошибка при загрузке изображения: {ex.Message}");
            }
        }

        private async void home_Load(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("Загрузка формы Home...");

                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile(Globals.FontPath);
                appname.Font = new Font(pfc.Families[0], 20);
                await LoadPosts();
                await LoadImage(GlobalUserData.CurrentUser?.ProfilePicture);
                ImageHelper.MakeCircularWithWhiteBorder(pictureBox6);

                Debug.WriteLine("Начало загрузки историй...");
                await LoadStories();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в home_Load: {ex.Message}");
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async Task LoadStories()
        {
            try
            {
                Debug.WriteLine("Запуск метода LoadStories...");
                if (storiesPanel.IsDisposed)
                {
                    Debug.WriteLine("StoriesPanel удалена");
                    return;
                }

                storiesPanel.Controls.Clear();

                var stories = await _storyService.GetOtherUsersActiveStories();
                Debug.WriteLine($"Получено {stories.Count} историй");

                foreach (var story in stories)
                {
                    Debug.WriteLine($"Обработка истории: {story.StoryId}");
                    AddStoryToPanel(story);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при загрузке историй: {ex.Message}");
                MessageBox.Show($"Ошибка при загрузке историй: {ex.Message}");
            }
        }

        private void AddStoryToPanel(Story story)
        {
            if (storiesPanel.IsDisposed) return;

            try
            {
                Debug.WriteLine($"Добавление истории пользователя: {story.User?.Username}");

                if (story.User == null || string.IsNullOrEmpty(story.User.ProfilePicture))
                {
                    Debug.WriteLine("Пользователь или изображение профиля для истории не найдены");
                    return;
                }

                var storyControl = new StoryControl(story);
                storiesPanel.Controls.Add(storyControl);

                Debug.WriteLine($"История пользователя {story.User.Username} успешно добавлена");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при добавлении истории на панель: {ex.Message}");
            }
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
                Debug.WriteLine($"Ошибка при открытии профиля: {ex.Message}");
            }
        }

        private void postsPanel_Paint(object sender, PaintEventArgs e)
        {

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
                Debug.WriteLine($"Ошибка при открытии добавления: {ex.Message}");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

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
                Debug.WriteLine($"Ошибка при открытии: {ex.Message}");
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            try
            {
                var notification = new NotificationsForm();
                notification.Show();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при открытии: {ex.Message}");
            }
        }
    }
}
