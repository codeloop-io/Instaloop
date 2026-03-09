namespace instaloop
{
    partial class CommentForm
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
            commentTextBox = new TextBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // commentTextBox
            // 
            commentTextBox.BackColor = Color.Black;
            commentTextBox.ForeColor = SystemColors.ControlLightLight;
            commentTextBox.Location = new Point(12, 12);
            commentTextBox.Multiline = true;
            commentTextBox.Name = "commentTextBox";
            commentTextBox.Size = new Size(360, 150);
            commentTextBox.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(326, 168);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(46, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_ClickAsync;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(12, 168);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(46, 35);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // CommentForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Black;
            ClientSize = new Size(384, 211);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(commentTextBox);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CommentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Comment";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox commentTextBox;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}