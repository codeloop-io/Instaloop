using instaloop.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Supabase.Postgrest.Constants;

namespace instaloop
{
    public partial class PostDetailsForm : Form
    {
        private readonly Post _post;
        private bool _isLiked;
        public PostDetailsForm(Post post)
        {
            InitializeComponent();
            _post = post;
            InitializePost();
            this.ActiveControl = usernameLabel;
            pictureBox1.Image = Image.FromFile(Globals.SendImagePath);
            ImageHelper.MakeControlCircular(profilePictureBox);
            try
            {
                if (!string.IsNullOrEmpty(post.MediaUrl))
                {
                    imagePanel.LoadAsync(post.MediaUrl);
                }
                dateLabel.Text = post.CreatedAt.ToString("dd.MM.yyyy HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании формы данных поста: {ex.Message}");
                this.Close();
            }

        }

        private async void InitializePost()
        {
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

        private void infoPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void pictureBox1_Click(object sender, EventArgs e)
        {
            var commentContent = commentTextBox.Text.Trim();
            if (string.IsNullOrEmpty(commentContent))
            {
                MessageBox.Show("Пожалуйста, введите комментарий.");
                return;
            }

            try
            {
                var newComment = new Comment
                {
                    CommentId = Guid.NewGuid(),
                    PostId = _post.PostId,
                    UserId = GlobalUserData.CurrentUser.UserId,
                    Content = commentContent,
                    CreatedAt = DateTime.UtcNow
                };

                await Globals.GetSupabaseClient().From<Comment>().Insert(newComment);
                MessageBox.Show("Комментарий успешно добавлен.");
                await LoadComments();
                this.ActiveControl = usernameLabel;
                commentTextBox.Text = "Добавьте комментарий...";
                commentTextBox.ForeColor = Color.FromArgb(64, 64, 64);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении комментария: {ex.Message}");
                Debug.WriteLine($"Ошибка добавления комментария: {ex.Message}");
            }
        }

        private void commentTextBox_Enter(object sender, EventArgs e)
        {
            if (commentTextBox.Text == "Добавьте комментарий...")
            {
                commentTextBox.Text = "";
                commentTextBox.ForeColor = Color.White;
            }
        }

        private void commentTextBox_Leave(object sender, EventArgs e)
        {
            if (commentTextBox.Text == "")
            {
                commentTextBox.Text = "Добавьте комментарий...";
                commentTextBox.ForeColor = Color.FromArgb(64, 64, 64);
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

        public async Task LoadComments()
        {
            try
            {
                commentsPanel.Controls.Clear();
                var comments = await Globals.GetSupabaseClient()
                    .From<Comment>()
                    .Select("*")
                    .Filter("post_id", Operator.Equals, _post.PostId.ToString())
                    .Order("created_at", Ordering.Descending)
                    .Get();

                int yPosition = 0;
                foreach (var comment in comments.Models)
                {
                    var commentLabel = new System.Windows.Forms.Label
                    {
                        Text = $"{comment.User.Username}: {comment.Content}",
                        AutoSize = false,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 9, FontStyle.Regular),
                        Padding = new Padding(5),
                        Location = new Point(0, yPosition),
                        Width = commentsPanel.Width - 20,
                        Height = 30
                    };
                    commentsPanel.Controls.Add(commentLabel);
                    yPosition += commentLabel.Height;
                }
                commentsPanel.AutoScroll = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки комментариев: {ex.Message}");
            }
        }
    }
}