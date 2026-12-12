using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Random
{
    public partial class Form1 : Form
    {
        private List<Particle> particles;
        private List<Shockwave> shockwaves;
        private System.Random rnd;
        private Point mousePos;
        private bool isRightMouseDown;
        private bool isDraggingWindow;
        private Point dragStartPoint;
        private int currentTheme;
        private Color[] primaryColors;
        private Color[] secondaryColors;
        private string[] themeNames;

        public Form1()
        {
            InitializeComponent();
            SetupSimulation();
            SetupWindowDragging();
        }

        private void SetupSimulation()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
            particles = new List<Particle>();
            shockwaves = new List<Shockwave>();
            rnd = new System.Random();
            mousePos = new Point(-999, -999);
            isRightMouseDown = false;
            currentTheme = 0;
            primaryColors = new Color[] { Color.FromArgb(0, 255, 255), Color.FromArgb(50, 255, 100), Color.FromArgb(255, 0, 180), Color.FromArgb(255, 140, 0) };
            secondaryColors = new Color[] { Color.FromArgb(255, 20, 147), Color.FromArgb(220, 255, 0), Color.FromArgb(0, 150, 255), Color.FromArgb(255, 230, 50) };
            themeNames = new string[] { "SİBERPUNK", "MATRIX", "NEON", "GÜNEŞ" };
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            InitParticles(145);
        }

        private void SetupWindowDragging()
        {
            panelControls.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { isDraggingWindow = true; dragStartPoint = new Point(e.X, e.Y); } };
            panelControls.MouseMove += (s, e) => { if (isDraggingWindow) { Point p = PointToScreen(e.Location); this.Location = new Point(p.X - dragStartPoint.X, p.Y - dragStartPoint.Y); } };
            panelControls.MouseUp += (s, e) => { isDraggingWindow = false; };
        }

        private void InitParticles(int count)
        {
            particles.Clear();
            for (int i = 0; i < count; i++)
            {
                particles.Add(new Particle { X = rnd.Next(30, this.Width - 30), Y = rnd.Next(65, this.Height - 30), VX = (float)(rnd.NextDouble() * 3.6 - 1.8), VY = (float)(rnd.NextDouble() * 3.6 - 1.8), Radius = (float)(rnd.NextDouble() * 2.5 + 2.2) });
            }
        }

        private void renderTimer_Tick(object sender, EventArgs e)
        {
            UpdatePhysics();
            this.Invalidate();
        }

        private void UpdatePhysics()
        {
            foreach (var p in particles)
            {
                if (isRightMouseDown)
                {
                    float dx = mousePos.X - p.X;
                    float dy = mousePos.Y - p.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist > 8 && dist < 520) { p.VX += (dx / dist) * 0.9f; p.VY += (dy / dist) * 0.9f; }
                }
                float currentSpeed = (float)Math.Sqrt(p.VX * p.VX + p.VY * p.VY);
                if (currentSpeed > 15f) { p.VX = (p.VX / currentSpeed) * 15f; p.VY = (p.VY / currentSpeed) * 15f; }
                p.VX *= 0.992f;
                p.VY *= 0.992f;
                if (Math.Abs(p.VX) < 0.45f) p.VX += (float)(rnd.NextDouble() * 0.4 - 0.2);
                if (Math.Abs(p.VY) < 0.45f) p.VY += (float)(rnd.NextDouble() * 0.4 - 0.2);
                p.X += p.VX;
                p.Y += p.VY;
                if (p.X < 5) { p.X = 5; p.VX *= -1; }
                if (p.X > this.Width - 5) { p.X = this.Width - 5; p.VX *= -1; }
                if (p.Y < 52) { p.Y = 52; p.VY *= -1; }
                if (p.Y > this.Height - 5) { p.Y = this.Height - 5; p.VY *= -1; }
            }
            for (int i = shockwaves.Count - 1; i >= 0; i--)
            {
                shockwaves[i].Radius += 15f;
                shockwaves[i].Alpha -= 9;
                if (shockwaves[i].Alpha <= 0) shockwaves.RemoveAt(i);
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color c1 = primaryColors[currentTheme];
            Color c2 = secondaryColors[currentTheme];
            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    float dx = particles[i].X - particles[j].X;
                    float dy = particles[i].Y - particles[j].Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist < 115)
                    {
                        int alpha = (int)((1 - (dist / 115)) * 175);
                        using (Pen p = new Pen(Color.FromArgb(alpha, c1), 1.1f)) g.DrawLine(p, particles[i].X, particles[i].Y, particles[j].X, particles[j].Y);
                    }
                }
                float mdx = particles[i].X - mousePos.X;
                float mdy = particles[i].Y - mousePos.Y;
                float mDist = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                if (mDist < 175)
                {
                    int alpha = (int)((1 - (mDist / 175)) * 255);
                    using (Pen p = new Pen(Color.FromArgb(alpha, c2), 1.9f)) g.DrawLine(p, particles[i].X, particles[i].Y, mousePos.X, mousePos.Y);
                }
            }
            using (Brush coreBrush = new SolidBrush(Color.White))
            using (Brush glowBrush = new SolidBrush(Color.FromArgb(185, c1)))
            {
                foreach (var p in particles)
                {
                    g.FillEllipse(glowBrush, p.X - p.Radius, p.Y - p.Radius, p.Radius * 2, p.Radius * 2);
                    float coreSize = p.Radius * 0.48f;
                    g.FillEllipse(coreBrush, p.X - coreSize, p.Y - coreSize, coreSize * 2, coreSize * 2);
                }
            }
            foreach (var sw in shockwaves)
            {
                using (Pen p = new Pen(Color.FromArgb(Math.Max(0, sw.Alpha), c2), 3.2f)) g.DrawEllipse(p, sw.X - sw.Radius, sw.Y - sw.Radius, sw.Radius * 2, sw.Radius * 2);
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e) { mousePos = e.Location; }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                shockwaves.Add(new Shockwave { X = e.X, Y = e.Y, Radius = 12, Alpha = 255 });
                foreach (var p in particles)
                {
                    float dx = p.X - e.X;
                    float dy = p.Y - e.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist < 270 && dist > 0) { float force = (270 - dist) / 14f; p.VX += (dx / dist) * force; p.VY += (dy / dist) * force; }
                }
            }
            else if (e.Button == MouseButtons.Right) isRightMouseDown = true;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Right) isRightMouseDown = false; }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) InitParticles(145);
            else if (e.KeyCode == Keys.R) SwitchTheme();
            else if (e.KeyCode == Keys.Escape) Application.Exit();
        }

        private void SwitchTheme()
        {
            currentTheme = (currentTheme + 1) % primaryColors.Length;
            Color activeColor = primaryColors[currentTheme];
            lblTitle.ForeColor = activeColor;
            lblTitle.Text = $"CYBER-MATRIX // {themeNames[currentTheme]} MODU";
            btnTheme.ForeColor = activeColor;
            btnTheme.FlatAppearance.BorderColor = activeColor;
        }

        private void btnTheme_Click(object sender, EventArgs e) { SwitchTheme(); }
        private void btnClose_Click(object sender, EventArgs e) { Application.Exit(); }
    }

    public class Particle { public float X { get; set; } public float Y { get; set; } public float VX { get; set; } public float VY { get; set; } public float Radius { get; set; } }
    public class Shockwave { public float X { get; set; } public float Y { get; set; } public float Radius { get; set; } public int Alpha { get; set; } }
    static class Program { [STAThread] static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Form1()); } }
}
