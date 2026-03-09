using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace instaloop
{
    public partial class editprofile : Form
    {
        string selectedFilePath;
        int edited = 0;

        public editprofile()
        {
            InitializeComponent();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ActiveControl = panel1;
            this.Icon = new Icon(Globals.LogoicoPath);
            backBox.Image = Image.FromFile(Globals.BackImagePath);
            pictureBox1.Image = Image.FromFile(Globals.loadingPath);
            pictureBox2.Visible = false;
            pictureBox2.Image = Image.FromFile(Globals.loadingPath);
        }

        private void backBox_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Файлы изображений |*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Выбрать файл";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = openFileDialog.FileName;
                    pictureBox1.Image = Image.FromFile(selectedFilePath);
                    edited += 1;
                }
            }
        }

        private async void editprofile_Load(object sender, EventArgs e)
        {
            ImageHelper.MakeCircular(pictureBox1);
            await LoadImage(GlobalUserData.CurrentUser?.ProfilePicture);
            usernameBox.Text = GlobalUserData.CurrentUser.Username.ToString();
            bioBox.Text = GlobalUserData.CurrentUser.Bio.ToString();
        }

        private async Task LoadImage(string url)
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
                Debug.WriteLine($"Ошибка при загрузке изображения: {ex.Message}");
            }
        }

        private void usernameBox_Enter(object sender, EventArgs e)
        {
            edited += 1;
        }

        private void bioBox_Enter(object sender, EventArgs e)
        {
            edited += 1;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (edited > 0)
            {
                try
                {
                    pictureBox2.Visible = true;
                    var supabaseClient = Globals.GetSupabaseClient();
                    var currentUser = GlobalUserData.CurrentUser;

                    if (currentUser == null)
                    {
                        MessageBox.Show("Текущий пользователь не найден. Пожалуйста, войдите снова.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string mediaUrl = currentUser.ProfilePicture;
                    if (!string.IsNullOrEmpty(selectedFilePath))
                    {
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
                            mediaUrl = result.url;
                        }
                    }

                    var updateData = new Models.User
                    {
                        UserId = currentUser.UserId,
                        Username = usernameBox.Text.Trim(),
                        Email = currentUser.Email,
                        Password = currentUser.Password,
                        Bio = bioBox.Text.Trim(),
                        ProfilePicture = mediaUrl,
                    };

                    var updateResponse = await supabaseClient
                        .From<Models.User>()
                        .Update(updateData);

                    if (updateResponse.Models.Any())
                    {
                        currentUser.Username = usernameBox.Text.Trim();
                        currentUser.Bio = bioBox.Text.Trim();
                        currentUser.ProfilePicture = mediaUrl;
                        GlobalUserData.CurrentUser = currentUser;

                        MessageBox.Show("Профиль успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при обновлении профиля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Debug.WriteLine($"Ошибка при обновлении пользователя: {updateResponse.Content}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении профиля: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"Ошибка в button1_Click: {ex.Message}");
                }
                finally
                {
                    pictureBox2.Visible = false;
                }
            }
        }
    }
}