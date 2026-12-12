using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace Oyun_3
{
    public partial class Form1 : Form
    {
        private System.Random rnd = new System.Random();
        private PointF playerPos;
        private Point mousePos;
        private bool up, down, left, right;
        private int gameState = 0; // 0: Menü, 1: Oyun, 2: Seviye Atlama Kartları, 3: Oyun Bitti

        // Oyuncu İstatistikleri
        private float maxHp, hp, speed, fireRate, fireTimer, bulletDamage, bulletSpeed, magnetRange;
        private int level, xp, nextXp, score, wave, weaponCount, pierceCount;
        private float dashCooldown, dashTimer, screenShake;

        // Oyun Nesneleri
        private List<Bullet> bullets = new List<Bullet>();
        private List<Enemy> enemies = new List<Enemy>();
        private List<Gem> gems = new List<Gem>();
        private List<Particle> particles = new List<Particle>();
        private List<FloatingText> texts = new List<FloatingText>();
        private List<PointF> trail = new List<PointF>();
        private List<UpgradeCard> currentCards = new List<UpgradeCard>();
        private Rectangle[] cardRects = new Rectangle[3];
        private int hoveredCard = -1;

        public Form1()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.KeyPreview = true;
            cardRects[0] = new Rectangle(220, 200, 250, 340);
            cardRects[1] = new Rectangle(515, 200, 250, 340);
            cardRects[2] = new Rectangle(810, 200, 250, 340);
        }

        private void StartNewGame()
        {
            playerPos = new PointF(640, 360);
            up = down = left = right = false;
            screenShake = 0;
            hoveredCard = -1;
            currentCards.Clear();
            maxHp = 100; hp = 100; speed = 5.5f; fireRate = 22f; fireTimer = 0;
            bulletDamage = 25f; bulletSpeed = 14f; magnetRange = 110f;
            level = 1; xp = 0; nextXp = 50; score = 0; wave = 1;
            weaponCount = 1; pierceCount = 1; dashCooldown = 0; dashTimer = 0;
            bullets.Clear(); enemies.Clear(); gems.Clear(); particles.Clear(); texts.Clear(); trail.Clear();
            gameState = 1;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (gameState == 1)
            {
                UpdatePlayer();
                UpdateWeapons();
                UpdateEnemies();
                if (gameState == 1)
                {
                    UpdateBullets();
                    UpdateGems();
                }
            }
            UpdateVisuals();
            this.Invalidate();
        }

        private void UpdatePlayer()
        {
            if (dashCooldown > 0) dashCooldown--;
            if (dashTimer > 0) dashTimer--;

            float moveSpeed = dashTimer > 0 ? speed * 2.6f : speed;
            float dx = 0, dy = 0;
            if (up) dy -= 1; if (down) dy += 1; if (left) dx -= 1; if (right) dx += 1;

            if (dx != 0 || dy != 0)
            {
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                playerPos.X = Math.Max(25, Math.Min(1255, playerPos.X + (dx / len) * moveSpeed));
                playerPos.Y = Math.Max(55, Math.Min(695, playerPos.Y + (dy / len) * moveSpeed));
            }

            trail.Add(playerPos);
            while (trail.Count > (dashTimer > 0 ? 18 : 8)) trail.RemoveAt(0);
        }

        private void UpdateWeapons()
        {
            fireTimer++;
            if (fireTimer >= fireRate && enemies.Count > 0)
            {
                fireTimer = 0;
                Enemy nearest = null;
                float minDist = float.MaxValue;
                foreach (var en in enemies)
                {
                    float d = Dist(playerPos.X, playerPos.Y, en.X, en.Y);
                    if (d < minDist) { minDist = d; nearest = en; }
                }

                if (nearest != null)
                {
                    float baseAngle = (float)Math.Atan2(nearest.Y - playerPos.Y, nearest.X - playerPos.X);
                    float spread = 0.14f;
                    float startAngle = baseAngle - (spread * (weaponCount - 1)) / 2f;

                    for (int i = 0; i < weaponCount; i++)
                    {
                        float a = startAngle + i * spread;
                        bullets.Add(new Bullet { X = playerPos.X, Y = playerPos.Y, VX = (float)Math.Cos(a) * bulletSpeed, VY = (float)Math.Sin(a) * bulletSpeed, Pierce = pierceCount, HitList = new List<Enemy>() });
                    }
                }
            }
        }
        private void UpdateEnemies()
        {
            wave = 1 + (score / 400);
            int maxEnemies = 12 + wave * 4;
            if (enemies.Count < maxEnemies && rnd.Next(100) < 6 + wave)
            {
                float ex = 0, ey = 0; int side = rnd.Next(4);
                if (side == 0) { ex = rnd.Next(0, 1280); ey = 40; }
                else if (side == 1) { ex = rnd.Next(0, 1280); ey = 720; }
                else if (side == 2) { ex = 0; ey = rnd.Next(40, 720); }
                else { ex = 1280; ey = rnd.Next(40, 720); }

                int roll = rnd.Next(100);
                if (roll < 60) enemies.Add(new Enemy { X = ex, Y = ey, Hp = 30 + wave * 8, MaxHp = 30 + wave * 8, Speed = 2.4f + wave * 0.08f, Radius = 14, Color = Color.FromArgb(255, 45, 95), XpValue = 15, ScoreValue = 20 });
                else if (roll < 88) enemies.Add(new Enemy { X = ex, Y = ey, Hp = 18 + wave * 5, MaxHp = 18 + wave * 5, Speed = 4.2f + wave * 0.1f, Radius = 10, Color = Color.FromArgb(255, 190, 0), XpValue = 20, ScoreValue = 30 });
                else enemies.Add(new Enemy { X = ex, Y = ey, Hp = 140 + wave * 35, MaxHp = 140 + wave * 35, Speed = 1.4f, Radius = 26, Color = Color.FromArgb(170, 0, 255), XpValue = 60, ScoreValue = 100 });
            }

            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var en = enemies[i];
                float angle = (float)Math.Atan2(playerPos.Y - en.Y, playerPos.X - en.X);
                en.X += (float)Math.Cos(angle) * en.Speed;
                en.Y += (float)Math.Sin(angle) * en.Speed;

                if (Dist(playerPos.X, playerPos.Y, en.X, en.Y) < en.Radius + 15 && dashTimer <= 0)
                {
                    hp -= 0.6f;
                    screenShake = 4f;
                    if (hp <= 0) { hp = 0; gameState = 3; }
                }
            }
        }

        private void UpdateBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                var b = bullets[i]; b.X += b.VX; b.Y += b.VY;
                if (b.X < 0 || b.X > 1280 || b.Y < 40 || b.Y > 720) { bullets.RemoveAt(i); continue; }

                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    var en = enemies[j];
                    if (!b.HitList.Contains(en) && Dist(b.X, b.Y, en.X, en.Y) < en.Radius + 6)
                    {
                        b.HitList.Add(en);
                        float dmg = bulletDamage * (rnd.Next(90, 115) / 100f);
                        en.Hp -= dmg;
                        texts.Add(new FloatingText { X = en.X, Y = en.Y - 10, Text = ((int)dmg).ToString(), Alpha = 255, Color = Color.White });
                        SpawnParticles(b.X, b.Y, Color.Cyan, 4);

                        if (en.Hp <= 0)
                        {
                            score += en.ScoreValue;
                            screenShake = en.Radius > 20 ? 10f : 3f;
                            SpawnParticles(en.X, en.Y, en.Color, 16);
                            gems.Add(new Gem { X = en.X, Y = en.Y, Value = en.XpValue });
                            enemies.RemoveAt(j);
                        }

                        b.Pierce--;
                        if (b.Pierce <= 0) { bullets.RemoveAt(i); break; }
                    }
                }
            }
        }

        private void UpdateGems()
        {
            for (int i = gems.Count - 1; i >= 0; i--)
            {
                var g = gems[i];
                float d = Dist(playerPos.X, playerPos.Y, g.X, g.Y);
                if (d < magnetRange)
                {
                    float a = (float)Math.Atan2(playerPos.Y - g.Y, playerPos.X - g.X);
                    g.X += (float)Math.Cos(a) * 9f; g.Y += (float)Math.Sin(a) * 9f;
                }
                if (d < 20)
                {
                    xp += g.Value;
                    gems.RemoveAt(i);
                    if (xp >= nextXp) { TriggerLevelUp(); return; }
                }
            }
        }

        private void TriggerLevelUp()
        {
            xp -= nextXp;
            level++;
            nextXp = (int)(nextXp * 1.35f);
            hp = Math.Min(maxHp, hp + 20);
            hoveredCard = -1;
            GenerateCards();
            gameState = 2;
        }

        private void GenerateCards()
        {
            List<UpgradeCard> pool = new List<UpgradeCard>
            {
                new UpgradeCard { Title = "ÇOKLU NAMLU", Desc = "+1 Lazer Mermisi Ekler", Color = Color.Cyan, Apply = () => weaponCount++ },
                new UpgradeCard { Title = "PLAZMA GÜCÜ", Desc = "Hasarı %30 Artırır", Color = Color.OrangeRed, Apply = () => bulletDamage *= 1.30f },
                new UpgradeCard { Title = "HİPER TETİK", Desc = "Ateş Hızını %22 Artırır", Color = Color.Yellow, Apply = () => fireRate = Math.Max(5, fireRate * 0.78f) },
                new UpgradeCard { Title = "DELİCİ IŞIN", Desc = "Mermiler +1 Düşman Deler", Color = Color.Magenta, Apply = () => pierceCount++ },
                new UpgradeCard { Title = "SİBER MOTOR", Desc = "Hareket Hızını %18 Artırır", Color = Color.Lime, Apply = () => speed *= 1.18f },
                new UpgradeCard { Title = "TİTAN ZIRHI", Desc = "+40 Maksimum Can ve İyileşme", Color = Color.DodgerBlue, Apply = () => { maxHp += 40; hp = maxHp; } },
                new UpgradeCard { Title = "KUANTUM MIKNATIS", Desc = "XP Çekim Alanını %50 Büyütür", Color = Color.MediumPurple, Apply = () => magnetRange *= 1.5f }
            };

            currentCards.Clear();
            for (int i = 0; i < 3; i++)
            {
                int idx = rnd.Next(pool.Count);
                currentCards.Add(pool[idx]);
                pool.RemoveAt(idx);
            }
        }

        private void SpawnParticles(float x, float y, Color c, int count)
        {
            for (int i = 0; i < count; i++)
            {
                double a = rnd.NextDouble() * Math.PI * 2; float sp = (float)(rnd.NextDouble() * 5 + 1);
                particles.Add(new Particle { X = x, Y = y, VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp, Alpha = 255, Color = c });
            }
        }

        private void UpdateVisuals()
        {
            if (screenShake > 0) screenShake *= 0.85f; if (screenShake < 0.4f) screenShake = 0;
            for (int i = particles.Count - 1; i >= 0; i--) { particles[i].X += particles[i].VX; particles[i].Y += particles[i].VY; particles[i].Alpha -= 12; if (particles[i].Alpha <= 0) particles.RemoveAt(i); }
            for (int i = texts.Count - 1; i >= 0; i--) { texts[i].Y -= 1.2f; texts[i].Alpha -= 9; if (texts[i].Alpha <= 0) texts.RemoveAt(i); }
        }

        private float Dist(float x1, float y1, float x2, float y2) => (float)Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            if (screenShake > 0) g.TranslateTransform((float)(rnd.NextDouble() * screenShake * 2 - screenShake), (float)(rnd.NextDouble() * screenShake * 2 - screenShake));

            // Izgara Zemin
            using (Pen gridPen = new Pen(Color.FromArgb(20, 0, 255, 255), 1))
            {
                for (int x = 0; x < 1280; x += 60) g.DrawLine(gridPen, x, 40, x, 720);
                for (int y = 40; y < 720; y += 60) g.DrawLine(gridPen, 0, y, 1280, y);
            }

            if (gameState == 0)
            {
                DrawCenteredText(g, "CYBER-ARENA // ROGUELITE", 42, Color.Cyan, 240);
                DrawCenteredText(g, "Hayatta kal, kristalleri topla, kart seçerek güçlen!\n[WASD]: Hareket  |  [BOŞLUK]: Işınlanma (Dash)  |  [ESC]: Çıkış", 14, Color.Silver, 340);
                DrawCenteredText(g, "BAŞLAMAK İÇİN [ENTER] VEYA [SOL TIK] BASIN", 18, Color.Lime, 450);
                return;
            }

            // XP Kristalleri
            foreach (var gem in gems)
            {
                PointF[] pts = { new PointF(gem.X, gem.Y - 7), new PointF(gem.X + 5, gem.Y), new PointF(gem.X, gem.Y + 7), new PointF(gem.X - 5, gem.Y) };
                using (Brush b = new SolidBrush(Color.FromArgb(0, 255, 170))) g.FillPolygon(b, pts);
            }

            // Parçacıklar ve Mermiler
            foreach (var p in particles) using (Brush b = new SolidBrush(Color.FromArgb(Math.Max(0, p.Alpha), p.Color))) g.FillEllipse(b, p.X - 2.5f, p.Y - 2.5f, 5, 5);
            foreach (var b in bullets) using (Pen p = new Pen(Color.Cyan, 3.5f)) g.DrawLine(p, b.X, b.Y, b.X - b.VX * 1.1f, b.Y - b.VY * 1.1f);

            // Düşmanlar ve Can Barları
            foreach (var en in enemies)
            {
                using (Brush b = new SolidBrush(Color.FromArgb(70, en.Color))) using (Pen p = new Pen(en.Color, 2.5f))
                {
                    g.FillEllipse(b, en.X - en.Radius, en.Y - en.Radius, en.Radius * 2, en.Radius * 2);
                    g.DrawEllipse(p, en.X - en.Radius, en.Y - en.Radius, en.Radius * 2, en.Radius * 2);
                }
                if (en.Hp < en.MaxHp)
                {
                    g.FillRectangle(Brushes.DarkRed, en.X - 15, en.Y - en.Radius - 8, 30, 4);
                    g.FillRectangle(Brushes.Lime, en.X - 15, en.Y - en.Radius - 8, 30 * (en.Hp / en.MaxHp), 4);
                }
            }

            // Oyuncu İzi ve Karakteri
            for (int i = 0; i < trail.Count; i++)
            {
                int alpha = (int)((i / (float)trail.Count) * 120);
                using (Brush b = new SolidBrush(Color.FromArgb(alpha, dashTimer > 0 ? Color.Magenta : Color.Cyan)))
                    g.FillEllipse(b, trail[i].X - 10, trail[i].Y - 10, 20, 20);
            }
            using (Brush b = new SolidBrush(Color.Cyan)) g.FillEllipse(b, playerPos.X - 14, playerPos.Y - 14, 28, 28);
            using (Pen p = new Pen(Color.White, 2)) g.DrawEllipse(p, playerPos.X - 14, playerPos.Y - 14, 28, 28);
            // Uçuşan Hasar Yazıları
            using (Font f = new Font("Segoe UI", 10, FontStyle.Bold))
                foreach (var t in texts) using (Brush b = new SolidBrush(Color.FromArgb(Math.Max(0, t.Alpha), t.Color))) g.DrawString(t.Text, f, b, t.X - 10, t.Y);

            // Üst HUD Paneli
            using (var backdrop = new SolidBrush(Color.FromArgb(18, 18, 28)))
                g.FillRectangle(backdrop, 0, 0, 1280, 42);
            g.FillRectangle(Brushes.DarkSlateGray, 15, 12, 220, 18);
            g.FillRectangle(Brushes.LimeGreen, 15, 12, 220 * (hp / maxHp), 18);
            g.FillRectangle(Brushes.DarkSlateGray, 255, 12, 260, 18);
            g.FillRectangle(Brushes.DeepSkyBlue, 255, 12, 260 * Math.Min(1f, xp / (float)nextXp), 18);

            using (Font hudFont = new Font("Segoe UI", 10, FontStyle.Bold))
            {
                g.DrawString($"CAN: {(int)hp}/{(int)maxHp}", hudFont, Brushes.White, 20, 12);
                g.DrawString($"SEVİYE {level}  ({xp}/{nextXp} XP)", hudFont, Brushes.White, 260, 12);
                g.DrawString($"DALGA: {wave}   |   SKOR: {score}   |   [BOŞLUK]: DASH {(dashCooldown == 0 ? "HAZIR" : "DOLUYOR")}", hudFont, Brushes.Cyan, 550, 12);
                g.DrawString("[ESC] ÇIKIŞ", hudFont, Brushes.Crimson, 1180, 12);
            }

            // Seviye Atlama Kart Seçim Ekranı
            if (gameState == 2)
            {
                using (var backdrop = new SolidBrush(Color.FromArgb(200, 5, 5, 12)))
                    g.FillRectangle(backdrop, 0, 0, 1280, 720);
                DrawCenteredText(g, "SEVİYE ATLADIN! BİR GÜÇLENDİRME SEÇ", 26, Color.Gold, 110);

                for (int i = 0; i < 3; i++)
                {
                    var card = currentCards[i];
                    Rectangle r = cardRects[i];
                    bool hover = (hoveredCard == i);
                    using (Brush bg = new SolidBrush(hover ? Color.FromArgb(45, 45, 70) : Color.FromArgb(25, 25, 40)))
                    using (Pen border = new Pen(card.Color, hover ? 4 : 2))
                    {
                        g.FillRectangle(bg, r);
                        g.DrawRectangle(border, r);
                    }
                    using (Font tf = new Font("Segoe UI", 15, FontStyle.Bold))
                    using (Font df = new Font("Segoe UI", 11))
                    {
                        using (var titleBrush = new SolidBrush(card.Color))
                            g.DrawString(card.Title, tf, titleBrush, r.X + 20, r.Y + 40);
                        g.DrawString(card.Desc, df, Brushes.White, new RectangleF(r.X + 20, r.Y + 110, r.Width - 40, 150));
                        g.DrawString("[SEÇMEK İÇİN TIKLA]", df, Brushes.Silver, r.X + 45, r.Y + 280);
                    }
                }
            }
            else if (gameState == 3)
            {
                using (var backdrop = new SolidBrush(Color.FromArgb(210, 10, 0, 5)))
                    g.FillRectangle(backdrop, 0, 0, 1280, 720);
                DrawCenteredText(g, "SİSTEM ÇÖKTÜ // OYUN BİTTİ", 38, Color.Crimson, 250);
                DrawCenteredText(g, $"ULAŞILAN SEVİYE: {level}   |   TOPLAM SKOR: {score}", 18, Color.White, 330);
                DrawCenteredText(g, "TEKRAR OYNAMAK İÇİN [ENTER] VEYA [R] TUŞUNA BAS", 16, Color.Cyan, 410);
            }
        }

        private void DrawCenteredText(Graphics g, string text, float size, Color color, float y)
        {
            using (Font f = new Font("Segoe UI", size, FontStyle.Bold)) using (Brush b = new SolidBrush(color))
            {
                SizeF sz = g.MeasureString(text, f);
                g.DrawString(text, f, b, (1280 - sz.Width) / 2f, y);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Application.Exit();
            if (gameState == 0 && e.KeyCode == Keys.Enter) StartNewGame();
            if (gameState == 3 && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.R)) StartNewGame();

            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) up = true;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) down = true;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) left = true;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) right = true;
            if (e.KeyCode == Keys.Space && gameState == 1 && dashCooldown == 0) { dashTimer = 12; dashCooldown = 75; SpawnParticles(playerPos.X, playerPos.Y, Color.Magenta, 12); }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) up = false;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) down = false;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) left = false;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) right = false;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            mousePos = e.Location;
            if (gameState == 2)
            {
                hoveredCard = -1;
                for (int i = 0; i < 3; i++) if (cardRects[i].Contains(e.Location)) hoveredCard = i;
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (gameState == 0 && e.Button == MouseButtons.Left) StartNewGame();
            else if (gameState == 2 && e.Button == MouseButtons.Left)
            {
                int index = Array.FindIndex(cardRects, rect => rect.Contains(e.Location));
                if (index < 0) return;
                currentCards[index].Apply();
                currentCards.Clear();
                hoveredCard = -1;
                gameState = 1;
            }
        }
    }

    public class Bullet { public float X, Y, VX, VY; public int Pierce; public List<Enemy> HitList; }
    public class Enemy { public float X, Y, Hp, MaxHp, Speed, Radius; public Color Color; public int XpValue, ScoreValue; }
    public class Gem { public float X, Y; public int Value; }
    public class Particle { public float X, Y, VX, VY; public int Alpha; public Color Color; }
    public class FloatingText { public float X, Y; public string Text; public int Alpha; public Color Color; }
    public class UpgradeCard { public string Title, Desc; public Color Color; public Action Apply; }
    static class Program { [STAThread] static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Form1()); } }
}
