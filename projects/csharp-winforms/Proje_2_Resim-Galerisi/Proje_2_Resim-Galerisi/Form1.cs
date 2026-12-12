using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_2_Resim_Galerisi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PictureBox[] frames = { pictureBox1, pictureBox2, pictureBox3, pictureBox4 };
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i].Image = DrawLandscape(i);
                frames[i].Disposed += ReleaseImage;
            }
        }

        private static void ReleaseImage(object sender, EventArgs e)
        {
            ((PictureBox)sender).Image?.Dispose();
        }

        // Dört farklı saati basit geometrik şekillerle göster.
        private static Bitmap DrawLandscape(int hour)
        {
            Color[] sky = { Color.LightSalmon, Color.SkyBlue, Color.Coral, Color.MidnightBlue };
            Color[] ridge = { Color.SlateBlue, Color.SeaGreen, Color.Maroon, Color.DarkSlateBlue };
            var image = new Bitmap(720, 410);
            using (var g = Graphics.FromImage(image))
            using (var hills = new SolidBrush(ridge[hour]))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(sky[hour]);
                int[] heights = { 135, 30, 155, 55 };
                g.FillEllipse(hour == 3 ? Brushes.WhiteSmoke : Brushes.LemonChiffon,
                    75 + hour * 155, heights[hour], 82, 82);
                g.FillPolygon(hills, new[] { new Point(0, 275), new Point(190, 150),
                    new Point(350, 262), new Point(505, 126), new Point(720, 270),
                    new Point(720, 410), new Point(0, 410) });
                g.FillEllipse(Brushes.DarkSlateGray, -110, 304, 950, 270);
            }
            return image;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox4.Visible = radioButton4.Checked;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Visible = radioButton1.Checked;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Visible = radioButton2.Checked;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox3.Visible = radioButton3.Checked;
        }
    }
}
