using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace instaloop
{
    public partial class add : Form
    {
        string selectedFilePath;
        bool isStoryMode = false;
        bool isUpload = false;

        public add()
        {
            InitializeComponent();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            panel1.Focus();
            this.Icon = new Icon(Globals.LogoicoPath);
            contentText.Hide();
            label1.Hide();
            pictureBox1.Hide();
            pictureBox2.Visible = false;
            pictureBox1.Image = Image.FromFile(Globals.UploadImagePath);
            pictureBox2.Image = Image.FromFile(Globals.loadingPath);
            backBox.Image = Image.FromFile(Globals.BackImagePath);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Файлы изображений |*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Выбрать файл";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = openFileDialog.FileName;
                    pictureBox1.Image = Image.FromFile(selectedFilePath);
                    button1.Text = "Отменить";
                    button2.Text = "Поделиться";
                    button2.BackColor = Color.Blue;
                    isUpload = true;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!isUpload)
            {
                isStoryMode = true;
                UpdateUI();
            }
            else
            {
                try
                {
                    isStoryMode = false;
                    this.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Ошибка при закрытии: {ex.Message}");
                }
            }
        }

        private void UpdateUI()
        {
            if (isStoryMode)
            {
                label1.Text = "Новая история";
                contentText.Hide();
            }
            else
            {
                label1.Text = "Новая публикация";
                contentText.Show();
            }
            label1.Show();
            pictureBox1.Show();
        }

        private void backBox_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при возврате: {ex.Message}");
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (contentText.Text == "Добавить подпись...")
            {
                contentText.Text = "";
                contentText.ForeColor = Color.White;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (contentText.Text == "")
            {
                contentText.Text = "Добавить подпись...";
                contentText.ForeColor = Color.FromArgb(64, 64, 64);
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (!isUpload)
            {
                isStoryMode = !isStoryMode;
                UpdateUI();
                return;
            }

            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Пожалуйста, выберите файл!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                pictureBox2.Visible = true;
                var imageKit = Globals.GetImageKitClient();

                byte[] fileBytes = await Task.Run(() => System.IO.File.ReadAllBytes(selectedFilePath));
                string fileName = System.IO.Path.GetFileName(selectedFilePath);

                FileCreateRequest fileCreateRequest = new FileCreateRequest
                {
                    file = fileBytes,
                    fileName = fileName
                };

                Result result = await imageKit.UploadAsync(fileCreateRequest);

                if (result != null && !string.IsNullOrEmpty(result.url))
                {
                    string mediaUrl = result.url;
                    string content = contentText.Visible ? contentText.Text.Trim() : string.Empty;
                    var supabaseClient = Globals.GetSupabaseClient();
                    var currentUser = GlobalUserData.CurrentUser;

                    if (currentUser == null)
                    {
                        MessageBox.Show("Текущий пользователь не найден. Пожалуйста, войдите снова.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!isStoryMode)
                    {
                        var newPost = new Models.Post
                        {
                            PostId = Guid.NewGuid(),
                            UserId = currentUser.UserId,
                            Content = content,
                            MediaUrl = mediaUrl,
                            CreatedAt = DateTime.UtcNow,
                        };

                        var insertPostResponse = await supabaseClient
                            .From<Models.Post>()
                            .Insert(newPost);

                        if (insertPostResponse.Models.Any())
                        {
                            MessageBox.Show("Пост успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при добавлении поста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Debug.WriteLine($"Ошибка добавления поста: {insertPostResponse.Content}");
                        }
                    }
                    else
                    {
                        var newStory = new Models.Story
                        {
                            StoryId = Guid.NewGuid(),
                            UserId = currentUser.UserId,
                            MediaUrl = mediaUrl,
                            CreatedAt = DateTime.UtcNow,
                            ExpiresAt = DateTime.UtcNow.AddHours(24),
                        };

                        var insertStoryResponse = await supabaseClient
                            .From<Models.Story>()
                            .Insert(newStory);

                        if (insertStoryResponse.Models.Any())
                        {
                            MessageBox.Show("История успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при добавлении истории!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Debug.WriteLine($"Ошибка добавления истории: {insertStoryResponse.Content}");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Ошибка при загрузке!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
