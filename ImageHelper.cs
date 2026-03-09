using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace instaloop
{
    public static class ImageHelper
    {
        public static void MakeCircular(PictureBox pb)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, pb.Width - 3, pb.Height - 3); 
            Region rg = new Region(gp);
            pb.Region = rg;
            gp.Dispose(); 
            rg.Dispose();
        }

        public static void MakeCircularWithWhiteBorder(PictureBox pb, int borderWidth = 1)
        {
            Bitmap bmp = new Bitmap(pb.Width, pb.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(borderWidth, borderWidth, pb.Width - borderWidth * 2, pb.Height - borderWidth * 2);

                    g.SetClip(path);

                    g.DrawImage(pb.Image, 0, 0, pb.Width, pb.Height);
                }
            }

            pb.Image = bmp;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, pb.Width, pb.Height);
                pb.Region = new Region(path);
            }
        }

        public static void MakeCircularWithColoredBorder(PictureBox pb, Color borderColor, int borderWidth = 2)
        {
            Bitmap bmp = new Bitmap(pb.Width, pb.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(borderColor);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(borderWidth, borderWidth,
                        pb.Width - borderWidth * 2,
                        pb.Height - borderWidth * 2);

                    g.SetClip(path);

                    if (pb.Image != null)
                    {
                        g.DrawImage(pb.Image, 0, 0, pb.Width, pb.Height);
                    }
                }
            }

            pb.Image = bmp;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, pb.Width, pb.Height);
                pb.Region = new Region(path);
            }
        }

        public static void MakeControlCircular(Control control)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, control.Width, control.Height);
                control.Region = new Region(path);
            }
        }
    }
}
