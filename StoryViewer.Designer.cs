namespace instaloop
{
    partial class StoryViewer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            _pictureBox = new PictureBox();
            _timer = new System.Windows.Forms.Timer(components);
            progressBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)_pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)progressBox).BeginInit();
            SuspendLayout();
            // 
            // _pictureBox
            // 
            _pictureBox.Location = new Point(0, 24);
            _pictureBox.Margin = new Padding(4, 3, 4, 3);
            _pictureBox.Name = "_pictureBox";
            _pictureBox.Size = new Size(334, 617);
            _pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            _pictureBox.TabIndex = 0;
            _pictureBox.TabStop = false;
            // 
            // _timer
            // 
            _timer.Interval = 5000;
            // 
            // progressBox
            // 
            progressBox.BackColor = Color.Transparent;
            progressBox.Location = new Point(0, 0);
            progressBox.Name = "progressBox";
            progressBox.Size = new Size(334, 18);
            progressBox.SizeMode = PictureBoxSizeMode.CenterImage;
            progressBox.TabIndex = 1;
            progressBox.TabStop = false;
            // 
            // StoryViewer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(334, 641);
            Controls.Add(progressBox);
            Controls.Add(_pictureBox);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "StoryViewer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StoryViewer";
            ((System.ComponentModel.ISupportInitialize)_pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)progressBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox _pictureBox;
        private System.Windows.Forms.Timer _timer;
        private PictureBox progressBox;
    }
}