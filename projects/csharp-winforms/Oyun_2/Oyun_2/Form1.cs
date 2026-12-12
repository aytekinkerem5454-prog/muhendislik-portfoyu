using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Oyun_2
{
    public partial class Form1 : Form
    {
        private System.Random rnd;
        private PointF playerPos;
        private Point mousePos;
        private int playerHealth, score, bombs, shootCooldown, spawnTimer;
        private bool isGameOver, isShooting, up, down, left, right;
        private float screenShake;
        private List<Bullet> bullets;
        private List<Enemy> enemies;
        private List<Spark> sparks;
        private List<Star> stars;
        private List<BlastWave> waves;

        public Form1()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.KeyPreview = true;
            rnd = new System.Random();
            stars = new List<Star>();
            for (int i = 0; i < 90; i++) stars.Add(new Star { X = rnd.Next(0, 1200), Y = rnd.Next(45, 720), Speed = (float)(rnd.NextDouble() * 2 + 0.5), Size = rnd.Next(1, 3) });
            ResetGame();
        }

        private void ResetGame()
        {
            playerPos = new PointF(600, 380);
            up = down = left = right = isShooting = false;
            spawnTimer = shootCooldown = 0;
            playerHealth = 100; score = 0; bombs = 3; isGameOver = false; screenShake = 0;
            bullets = new List<Bullet>(); enemies = new List<Enemy>(); sparks = new List<Spark>(); waves = new List<BlastWave>();
            UpdateHUD();
        }

        private void UpdateHUD() { lblScore.Text = $"SKOR: {score}  |  CAN: {Math.Max(0, playerHealth)}  |  BOMBA: {bombs}"; }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            foreach (var s in stars) { s.Y += s.Speed; if (s.Y > this.Height) { s.Y = 45; s.X = rnd.Next(0, this.Width); } }
            if (!isGameOver) { UpdatePlayer(); UpdateShooting(); SpawnEnemies(); UpdateEnemies(); if (!isGameOver) UpdateBullets(); }
            UpdateEffects();
            this.Invalidate();
        }

        private void UpdatePlayer()
        {
            float speed = 6.5f;
            if (up && playerPos.Y > 65) playerPos.Y -= speed;
            if (down && playerPos.Y < this.Height - 20) playerPos.Y += speed;
            if (left && playerPos.X > 20) playerPos.X -= speed;
            if (right && playerPos.X < this.Width - 20) playerPos.X += speed;
        }

        private void UpdateShooting()
        {
            if (shootCooldown > 0) shootCooldown--;
            if (isShooting && shootCooldown == 0)
            {
                float dx = mousePos.X - playerPos.X, dy = mousePos.Y - playerPos.Y, dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist > 0) { bullets.Add(new Bullet { X = playerPos.X, Y = playerPos.Y, VX = (dx / dist) * 16f, VY = (dy / dist) * 16f }); shootCooldown = 6; }
            }
        }

        private void SpawnEnemies()
        {
            spawnTimer++;
            if (spawnTimer >= Math.Max(15, 45 - (score / 150)))
            {
                spawnTimer = 0; float ex = 0, ey = 0; int side = rnd.Next(4);
                if (side == 0) { ex = rnd.Next(0, this.Width); ey = 45; }
                else if (side == 1) { ex = rnd.Next(0, this.Width); ey = this.Height; }
                else if (side == 2) { ex = 0; ey = rnd.Next(45, this.Height); }
                else { ex = this.Width; ey = rnd.Next(45, this.Height); }
                int type = rnd.Next(10);
                if (type < 6) enemies.Add(new Enemy { X = ex, Y = ey, Speed = 3.2f, Radius = 14, HP = 1, Color = Color.FromArgb(255, 30, 100), Points = 10 });
                else if (type < 9) enemies.Add(new Enemy { X = ex, Y = ey, Speed = 5.2f, Radius = 10, HP = 1, Color = Color.FromArgb(255, 200, 0), Points = 20 });
                else enemies.Add(new Enemy { X = ex, Y = ey, Speed = 1.8f, Radius = 24, HP = 4, Color = Color.FromArgb(180, 0, 255), Points = 50 });
            }
        }

        private void UpdateEnemies()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var en = enemies[i];
                float dx = playerPos.X - en.X, dy = playerPos.Y - en.Y, dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist > 0) { en.X += (dx / dist) * en.Speed; en.Y += (dy / dist) * en.Speed; }
                if (dist < en.Radius + 14)
                {
                    playerHealth -= 20; screenShake = 12f; CreateExplosion(en.X, en.Y, en.Color, 18); enemies.RemoveAt(i); UpdateHUD();
                    if (playerHealth <= 0) { isGameOver = true; return; }
                }
            }
        }

        private void UpdateBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                var b = bullets[i]; b.X += b.VX; b.Y += b.VY;
                if (b.X < 0 || b.X > this.Width || b.Y < 45 || b.Y > this.Height) { bullets.RemoveAt(i); continue; }
                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    var en = enemies[j]; float dx = b.X - en.X, dy = b.Y - en.Y;
                    if (dx * dx + dy * dy < (en.Radius + 5) * (en.Radius + 5))
                    {
                        en.HP--; CreateExplosion(b.X, b.Y, Color.Cyan, 5); bullets.RemoveAt(i);
                        if (en.HP <= 0) { score += en.Points; if (score % 500 == 0) bombs++; screenShake = 5f; CreateExplosion(en.X, en.Y, en.Color, 22); enemies.RemoveAt(j); UpdateHUD(); }
                        break;
                    }
                }
            }
        }

        private void CreateExplosion(float x, float y, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                double angle = rnd.NextDouble() * Math.PI * 2; float speed = (float)(rnd.NextDouble() * 6 + 1);
                sparks.Add(new Spark { X = x, Y = y, VX = (float)Math.Cos(angle) * speed, VY = (float)Math.Sin(angle) * speed, Alpha = 255, Color = color });
            }
        }

        private void TriggerMegaBomb()
        {
            if (bombs <= 0 || isGameOver) return;
            bombs--; screenShake = 18f; waves.Add(new BlastWave { X = playerPos.X, Y = playerPos.Y, Radius = 10, Alpha = 255 });
            for (int i = enemies.Count - 1; i >= 0; i--) { score += enemies[i].Points; CreateExplosion(enemies[i].X, enemies[i].Y, enemies[i].Color, 20); enemies.RemoveAt(i); }
            UpdateHUD();
        }

        private void UpdateEffects()
        {
            if (screenShake > 0) screenShake *= 0.85f; if (screenShake < 0.5f) screenShake = 0;
            for (int i = sparks.Count - 1; i >= 0; i--) { sparks[i].X += sparks[i].VX; sparks[i].Y += sparks[i].VY; sparks[i].VX *= 0.95f; sparks[i].VY *= 0.95f; sparks[i].Alpha -= 10; if (sparks[i].Alpha <= 0) sparks.RemoveAt(i); }
            for (int i = waves.Count - 1; i >= 0; i--) { waves[i].Radius += 25f; waves[i].Alpha -= 8; if (waves[i].Alpha <= 0) waves.RemoveAt(i); }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            if (screenShake > 0) g.TranslateTransform((float)(rnd.NextDouble() * screenShake * 2 - screenShake), (float)(rnd.NextDouble() * screenShake * 2 - screenShake));
            foreach (var s in stars) using (Brush b = new SolidBrush(Color.FromArgb(120, Color.White))) g.FillEllipse(b, s.X, s.Y, s.Size, s.Size);
            foreach (var w in waves) using (Pen p = new Pen(Color.FromArgb(Math.Max(0, w.Alpha), Color.Cyan), 4f)) g.DrawEllipse(p, w.X - w.Radius, w.Y - w.Radius, w.Radius * 2, w.Radius * 2);
            foreach (var sp in sparks) using (Brush b = new SolidBrush(Color.FromArgb(Math.Max(0, sp.Alpha), sp.Color))) g.FillEllipse(b, sp.X - 2, sp.Y - 2, 4, 4);
            foreach (var b in bullets) using (Pen p = new Pen(Color.Cyan, 3f)) g.DrawLine(p, b.X, b.Y, b.X - b.VX * 1.2f, b.Y - b.VY * 1.2f);
            foreach (var en in enemies) using (Pen p = new Pen(en.Color, 2.5f)) using (Brush b = new SolidBrush(Color.FromArgb(60, en.Color))) { g.FillEllipse(b, en.X - en.Radius, en.Y - en.Radius, en.Radius * 2, en.Radius * 2); g.DrawEllipse(p, en.X - en.Radius, en.Y - en.Radius, en.Radius * 2, en.Radius * 2); }
            if (!isGameOver)
            {
                float angle = (float)(Math.Atan2(mousePos.Y - playerPos.Y, mousePos.X - playerPos.X) * 180 / Math.PI);
                GraphicsState state = g.Save(); g.TranslateTransform(playerPos.X, playerPos.Y); g.RotateTransform(angle);
                PointF[] ship = { new PointF(18, 0), new PointF(-12, -12), new PointF(-6, 0), new PointF(-12, 12) };
                using (Pen p = new Pen(Color.Lime, 2.5f)) using (Brush b = new SolidBrush(Color.FromArgb(80, Color.Lime))) { g.FillPolygon(b, ship); g.DrawPolygon(p, ship); }
                g.Restore(state);
            }
            else
            {
                using (Font f = new Font("Segoe UI", 32, FontStyle.Bold)) using (Brush b = new SolidBrush(Color.FromArgb(255, 40, 80)))
                {
                    string msg = $"OYUN BİTTİ! SKOR: {score}\nYeniden oynamak için [R] tuşuna bas"; SizeF sz = g.MeasureString(msg, f);
                    g.DrawString(msg, f, b, (this.Width - sz.Width) / 2, (this.Height - sz.Height) / 2);
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) up = true; if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) down = true;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) left = true; if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) right = true;
            if (e.KeyCode == Keys.Space) TriggerMegaBomb(); if (e.KeyCode == Keys.R) ResetGame(); if (e.KeyCode == Keys.Escape) Application.Exit();
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) up = false;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) down = false;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) left = false;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) right = false;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) isShooting = true; }
        private void Form1_MouseUp(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) isShooting = false; }
        private void Form1_MouseMove(object sender, MouseEventArgs e) { mousePos = e.Location; }
        private void btnClose_Click(object sender, EventArgs e) { Application.Exit(); }
    }

    public class Bullet { public float X, Y, VX, VY; }
    public class Enemy { public float X, Y, Speed, Radius; public int HP, Points; public Color Color; }
    public class Spark { public float X, Y, VX, VY; public int Alpha; public Color Color; }
    public class Star { public float X, Y, Speed; public int Size; }
    public class BlastWave { public float X, Y, Radius; public int Alpha; }
    static class Program { [STAThread] static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Form1()); } }
}
