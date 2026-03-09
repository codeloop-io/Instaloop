using instaloop.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace instaloop
{
    public partial class NotificationItem : UserControl
    {
        public NotificationItem()
        {
            InitializeComponent();
        }

        public async void SetNotification(Notification notification)
        {
            if (!string.IsNullOrEmpty(notification.User.ProfilePicture))
            {
                try
                {
                    var img = await LoadImageAsync(notification.User.ProfilePicture);
                    profilePictureBox.Image = MakeCircular(img);
                }
                catch
                {
                    profilePictureBox.Image = MakeCircular(Image.FromFile(Globals.DefaultProfilePicturePath));
                }
            }
            else
            {
                profilePictureBox.Image = MakeCircular(Image.FromFile(Globals.DefaultProfilePicturePath));
            }

            notificationLabel.Text = notification.Message;
            timeLabel.Text = GetRelativeTime(notification.CreatedAt);
        }

        private async Task<Image> LoadImageAsync(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var data = await client.GetByteArrayAsync(url);
                    using (var ms = new System.IO.MemoryStream(data))
                    {
                        return Image.FromStream(ms);
                    }
                }
                catch
                {
                    return Image.FromFile(Globals.DefaultProfilePicturePath);
                }
            }
        }

        private Image MakeCircular(Image img)
        {
            Bitmap bmp = new Bitmap(50, 50);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddEllipse(0, 0, 50, 50);
                g.SetClip(path);
                g.DrawImage(img, 0, 0, 50, 50);
            }
            return bmp;
        }

        private string GetRelativeTime(DateTime dateTime)
        {
            TimeSpan timeSpan = DateTime.UtcNow - dateTime.ToUniversalTime();

            if (timeSpan.TotalSeconds < 60)
                return $"{Math.Floor(timeSpan.TotalSeconds)} сек";
            if (timeSpan.TotalMinutes < 60)
                return $"{Math.Floor(timeSpan.TotalMinutes)} мин";
            if (timeSpan.TotalHours < 24)
                return $"{Math.Floor(timeSpan.TotalHours)} ч";
            if (timeSpan.TotalDays < 30)
                return $"{Math.Floor(timeSpan.TotalDays)} д";
            if (timeSpan.TotalDays < 365)
                return $"{Math.Floor(timeSpan.TotalDays / 30)} мес";
            return $"{Math.Floor(timeSpan.TotalDays / 365)} г";
        }

        private void NotificationItem_Load(object sender, EventArgs e)
        {
            ImageHelper.MakeCircular(profilePictureBox);
        }
    }
}