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
    public partial class StoryViewer : Form
    {
        private readonly Story _story;

        public StoryViewer(Story story)
        {
            InitializeComponent();
            _story = story;
            progressBox.Image = Image.FromFile(Globals.ProgressImagePath);

            if (!string.IsNullOrEmpty(_story.MediaUrl))
            {
                _pictureBox.LoadAsync(_story.MediaUrl);
            }

            _timer.Tick += Timer_Tick;
            
            _timer.Start();

            this.Click += StoryViewer_Click;
            _pictureBox.Click += StoryViewer_Click;

            this.FormClosed += StoryViewer_FormClosed;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _timer.Stop();
            this.Close();
        }

        private void StoryViewer_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            this.Close();
        }

        private void StoryViewer_FormClosed(object sender, FormClosedEventArgs e)
        {
            _timer.Dispose();
        }
    }
}
