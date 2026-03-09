using instaloop.Models;
using Supabase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Supabase.Postgrest.Constants;

namespace instaloop
{
    public partial class NotificationsForm : Form
    {
        private readonly Supabase.Client supabaseClient;

        public NotificationsForm()
        {
            InitializeComponent();
            supabaseClient = Globals.GetSupabaseClient();
            pictureBox1.Image = Image.FromFile(Globals.BackImagePath);
        }

        private async void NotificationsForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadNotifications();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при загрузке уведомлений: {ex.Message}");
                MessageBox.Show($"Ошибка при загрузке уведомлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadNotifications()
        {
            notificationsPanel.Controls.Clear();

            var currentUserId = GlobalUserData.CurrentUser?.UserId;

            if (currentUserId == null || currentUserId == Guid.Empty)
            {
                MessageBox.Show("Текущий пользователь не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var postsResponse = await supabaseClient
                    .From<Post>()
                    .Select("post_id")
                    .Filter("user_id", Operator.Equals, currentUserId.ToString())
                    .Get();

                var userPostIds = postsResponse.Models.Cast<Post>().Select(p => p.PostId).ToList();

                List<Like> likes = new List<Like>();
                List<Comment> comments = new List<Comment>();

                if (userPostIds.Any())
                {
                    var likesResponse = await supabaseClient
                        .From<Like>()
                        .Select("*, user:users!likes_user_id_fkey(*)")
                        .Filter("post_id", Operator.In, userPostIds.Select(id => id.ToString()).ToArray())
                        .Order("created_at", Ordering.Descending)
                        .Get();

                    likes = likesResponse.Models.Cast<Like>().ToList();

                    var commentsResponse = await supabaseClient
                        .From<Comment>()
                        .Select("*, user:users!comments_user_id_fkey(*)")
                        .Filter("post_id", Operator.In, userPostIds.Select(id => id.ToString()).ToArray())
                        .Order("created_at", Ordering.Descending)
                        .Get();

                    comments = commentsResponse.Models.Cast<Comment>().ToList();
                }

                var followersResponse = await supabaseClient
                    .From<Followers>()
                    .Select("*, follower_user:users!followers_follower_user_id_fkey(*)")
                    .Filter("user_id", Operator.Equals, currentUserId.ToString())
                    .Order("created_at", Ordering.Descending)
                    .Get();

                List<Models.Notification> notifications = new List<Models.Notification>();

                foreach (var like in likes)
                {
                    notifications.Add(new Models.Notification
                    {
                        User = like.User,
                        Message = $"{like.User.Username} лайкнул(а) ваш пост",
                        CreatedAt = like.CreatedAt
                    });
                }

                foreach (var comment in comments)
                {
                    notifications.Add(new Models.Notification
                    {
                        User = comment.User,
                        Message = $"{comment.User.Username} оставил(а) новый комментарий к вашему посту: {comment.Content}",
                        CreatedAt = comment.CreatedAt
                    });
                }

                foreach (var follower in followersResponse.Models.Cast<Followers>())
                {
                    if (follower.FollowerUser != null)
                    {
                        notifications.Add(new Models.Notification
                        {
                            User = follower.FollowerUser,
                            Message = $"{follower.FollowerUser.Username} подписался(ась) на вас",
                            CreatedAt = follower.CreatedAt
                        });
                    }
                }

                var sortedNotifications = notifications.OrderByDescending(n => n.CreatedAt).ToList();

                foreach (var notification in sortedNotifications)
                {
                    var notificationItem = new NotificationItem();
                    notificationItem.SetNotification(notification);
                    notificationsPanel.Controls.Add(notificationItem);
                }

                if (!notifications.Any())
                {
                    var noNotificationLabel = new Label
                    {
                        Text = "У вас пока нет уведомлений.",
                        ForeColor = Color.Gray,
                        AutoSize = true,
                        Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point),
                        Location = new Point(10, 10)
                    };
                    notificationsPanel.Controls.Add(noNotificationLabel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке уведомлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
