using instaloop.Models;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace instaloop
{
    public partial class StoryControl : UserControl
    {
        public StoryControl(Story story)
        {
            SetupControl(story);
        }

        private void SetupControl(Story story)
        {
            PictureBox pictureBox = new PictureBox
            {
                Width = 45,
                Height = 45,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = CreateCircularImage(Image.FromFile(Globals.loadingPath)),
                Cursor = Cursors.Hand
            };

            Label usernameLabel = new Label
            {
                Text = story.User.Username,
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter
            };

            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                Width = 80,
                Height = 100,
                Padding = new Padding(5),
                BackColor = Color.Transparent
            };

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(usernameLabel);

            LoadProfilePictureAsync(story.User.ProfilePicture, pictureBox);

            panel.Click += (s, e) => OpenStoryViewer(story);
            pictureBox.Click += (s, e) => OpenStoryViewer(story);
            usernameLabel.Click += (s, e) => OpenStoryViewer(story);

            this.Controls.Add(panel);
        }

        private async void LoadProfilePictureAsync(string url, PictureBox pictureBox)
        {
            try
            {
                using (var client = new WebClient())
                {
                    var imageBytes = await client.DownloadDataTaskAsync(url);
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        var image = Image.FromStream(ms);
                        var circularImage = CreateCircularImage(image);
                        pictureBox.Image = circularImage;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки изображения профиля: {ex.Message}");
                pictureBox.Image = CreateCircularImage(Image.FromFile(Globals.ErrorImagePath));
            }
        }

        private Image CreateCircularImage(Image originalImage)
        {
            int size = 65;
            var finalImage = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(finalImage))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    path.AddEllipse(0, 0, size, size);
                    g.SetClip(path);
                    g.DrawImage(originalImage, 0, 0, size, size);

                    using (var pen = new Pen(Color.FromArgb(255, 138, 43, 226), 2))
                    {
                        g.ResetClip();
                        g.DrawEllipse(pen, 0, 0, size, size);
                    }
                }
            }
            return finalImage;
        }

        private void OpenStoryViewer(Story story)
        {
            try
            {
                var storyViewer = new StoryViewer(story);
                storyViewer.ShowDialog();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка отображения истории: {ex.Message}");
            }
        }
    }
}