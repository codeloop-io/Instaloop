using instaloop.Models;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace instaloop
{
    public partial class CommentForm : Form
    {
        private readonly Post _post;

        public CommentForm(Post post)
        {
            InitializeComponent();
            _post = post;
            pictureBox1.Image = Image.FromFile(Globals.SendImagePath);
            pictureBox2.Image = Image.FromFile(Globals.CloseImagePath);
        }

        private async void pictureBox1_ClickAsync(object sender, EventArgs e)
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
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении комментария: {ex.Message}");
                Debug.WriteLine($"Ошибка при добавлении комментария: {ex.Message}");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
