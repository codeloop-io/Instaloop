using instaloop.Models;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Supabase.Postgrest.Constants;

namespace instaloop
{
    public partial class PostControl : UserControl
    {
        private readonly Post _post;
        private bool _isLiked;

        public PostControl(Post post)
        {
            InitializeComponent();
            _post = post;
            SetupIcons();
            InitializePost();
            ImageHelper.MakeControlCircular(profilePictureBox);
        }

        private void SetupIcons()
        {
            try
            {
                // Настройка кнопки лайка
                likePictureBox.Image = Image.FromFile(Globals.LikeImagePath);
                likePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                likePictureBox.Size = new Size(32, 32);
                likePictureBox.BackColor = Color.Transparent;

                // Настройка кнопки комментария
                commentPictureBox.Image = Image.FromFile(Globals.CommentImagePath);
                commentPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                commentPictureBox.Size = new Size(32, 32);
                commentPictureBox.BackColor = Color.Transparent;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в SetupIcons: {ex.Message}");
            }
        }

        private async void InitializePost()
        {
            // Отображение профиля пользователя
            if (_post.User != null)
            {
                usernameLabel.Text = _post.User.Username;
                if (!string.IsNullOrEmpty(_post.User.ProfilePicture))
                {
                    try
                    {
                        using (var client = new WebClient())
                        {
                            byte[] imageData = await client.DownloadDataTaskAsync(_post.User.ProfilePicture);
                            using (var ms = new System.IO.MemoryStream(imageData))
                            {
                                profilePictureBox.Image = Image.FromStream(ms);
                            }
                        }
                        label2.Text = $"{_post.User.Username} {_post.Content}";
                    }
                    catch (Exception ex)
                    {
                        profilePictureBox.Image = Image.FromFile(Globals.DefaultProfilePicturePath);
                        Debug.WriteLine($"Ошибка загрузки изображения профиля: {ex.Message}");
                    }
                }
            }

            // Отображение изображения поста
            if (!string.IsNullOrEmpty(_post.MediaUrl))
            {
                try
                {
                    using (var client = new WebClient())
                    {
                        byte[] imageData = await client.DownloadDataTaskAsync(_post.MediaUrl);
                        using (var ms = new System.IO.MemoryStream(imageData))
                        {
                            postPictureBox.Image = Image.FromStream(ms);
                        }
                    }
                }
                catch (Exception ex)
                {
                    postPictureBox.Image = Image.FromFile(Globals.ErrorImagePath);
                    Debug.WriteLine($"Ошибка загрузки изображения поста: {ex.Message}");
                }
            }

            await LoadLikeCount();
            await CheckIfLiked();
            await LoadComments();
        }

        private async Task LoadLikeCount()
        {
            try
            {
                var likes = await Globals.GetSupabaseClient()
                    .From<Like>()
                    .Select("*")
                    .Filter("post_id", Operator.Equals, _post.PostId.ToString())
                    .Get();

                likeCountLabel.Text = $"Нравится: {likes.Models.Count}";
            }
            catch (Exception ex)
            {
                likeCountLabel.Text = "Нравится: 0";
                Debug.WriteLine($"Ошибка загрузки количества лайков: {ex.Message}");
            }
        }

        private async Task CheckIfLiked()
        {
            try
            {
                var currentUserId = GlobalUserData.CurrentUser.UserId.ToString();
                var like = await Globals.GetSupabaseClient()
                    .From<Like>()
                    .Select("*")
                    .Filter("post_id", Operator.Equals, _post.PostId.ToString())
                    .Filter("user_id", Operator.Equals, currentUserId)
                    .Single();

                if (like != null)
                {
                    _isLiked = true;
                    likePictureBox.Image = Image.FromFile(Globals.LikeredImagePath);
                }
                else
                {
                    _isLiked = false;
                    likePictureBox.Image = Image.FromFile(Globals.LikeImagePath);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка проверки лайка: {ex.Message}");
                _isLiked = false;
                likePictureBox.Image = Image.FromFile(Globals.LikeImagePath);
            }
        }

        private async void likePictureBox_Click(object sender, EventArgs e)
        {
            try
            {
                var currentUserId = GlobalUserData.CurrentUser.UserId.ToString();
                var client = Globals.GetSupabaseClient();

                if (_isLiked)
                {
                    var like = await client
                        .From<Like>()
                        .Select("*")
                        .Filter("post_id", Operator.Equals, _post.PostId.ToString())
                        .Filter("user_id", Operator.Equals, currentUserId)
                        .Single();

                    if (like != null)
                    {
                        await client
                            .From<Like>()
                            .Where(x => x.LikeId == like.LikeId)
                            .Delete();

                        _isLiked = false;
                        likePictureBox.Image = Image.FromFile(Globals.LikeImagePath);
                        await LoadLikeCount();
                    }
                }
                else
                {
                    var newLike = new Like
                    {
                        LikeId = Guid.NewGuid(),
                        PostId = _post.PostId,
                        UserId = GlobalUserData.CurrentUser.UserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    await client.From<Like>().Insert(newLike);
                    _isLiked = true;
                    likePictureBox.Image = Image.FromFile(Globals.LikeredImagePath);
                    await LoadLikeCount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при работе с лайком: {ex.Message}");
                Debug.WriteLine($"Ошибка в likePictureBox_Click: {ex.Message}");
            }
        }

        private void commentPictureBox_Click(object sender, EventArgs e)
        {
            try
            {
                var commentForm = new CommentForm(_post);
                commentForm.ShowDialog();
                LoadComments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии формы комментариев: {ex.Message}");
                Debug.WriteLine($"Ошибка в commentPictureBox_Click: {ex.Message}");
            }
        }

        public async Task LoadComments()
        {
            try
            {
                commentsPanel.Controls.Clear();
                var comments = await Globals.GetSupabaseClient()
                    .From<Comment>()
                    .Select("*")
                    .Filter("post_id", Operator.Equals, _post.PostId.ToString())
                    .Order("created_at", Ordering.Ascending)
                    .Get();

                foreach (var comment in comments.Models)
                {
                    var commentLabel = new Label
                    {
                        Text = $"{comment.User.Username}: {comment.Content}",
                        AutoSize = true,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 9, FontStyle.Regular),
                        Padding = new Padding(5)
                    };
                    commentsPanel.Controls.Add(commentLabel);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки комментариев: {ex.Message}");
            }
        }
    }
}
