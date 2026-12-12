using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

static class Checks
{
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static Form form;
    static List<string> messages;
    static int assertions;

    static readonly Dictionary<string, Action> cases = new Dictionary<string, Action>
    {
        { "03.12.2026-Uygulama", GradeAndTheme }, { "03.12.2026-Uygulama2", Hardware },
        { "03.12.2026-Uygulama3", Counter }, { "03.12.2026-Uygulama4", Motion },
        { "At_Yarışı", Race }, { "Perf_Soru", Multiples },
        { "10.12.2026-Uygulama5", SplitHardware }, { "10.12.2026-Uygulama6", Sequence },
        { "10.12.2026-Uygulama7", Sum }, { "10.12.2026-Uygulama8", Contacts },
        { "Random", Simulation }, { "Oyun_2", Shooter }, { "Oyun_3", Arena },
        { "Akıllı_Ev", Home }, { "benim mekan", Menu }, { "OkulNo_Salon_Secimi", Room },
        { "Proje_1", Keypad }, { "Proje_2_Resim-Galerisi", Gallery },
        { "Proje_3_Lamba-Kontrol", Switches }, { "Proje_4_DortIslem", Arithmetic },
        { "Proje_5_indirimli_urun", Discount }, { "Proje_6-Net_Hesaplama", Net }, { "soru", Grades }
    };

    [STAThread]
    static int Main(string[] args)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        int failed = 0, opened = 0, tested = 0;
        bool capture = args[1] == "DialogTests";
        var solutions = Directory.GetDirectories(args[0]).SelectMany(d => Directory.GetFiles(d, "*.sln"))
            .Select(Path.GetFileNameWithoutExtension).ToArray();
        if (solutions.Length != cases.Count || !new HashSet<string>(solutions).SetEquals(cases.Keys))
            throw new Exception("Solution list and tests disagree");

        foreach (var entry in cases)
        {
            string name = entry.Key;
            string dir = Path.Combine(args[0], name, name);
            bool hasDialogs = File.ReadAllText(Path.Combine(dir, "Form1.cs")).Contains("MessageBox.Show(");
            if (capture && !hasDialogs) continue;
            try
            {
                var assembly = Assembly.LoadFrom(Path.Combine(dir, "bin", args[1], name + ".exe"));
                var recorder = assembly.GetType("MessageBox");
                Check((recorder != null) == capture, "dialog isolation");
                messages = capture ? (List<string>)recorder.GetField("Messages").GetValue(null) : null;
                var type = assembly.GetTypes().Single(t => t.Name == "Form1");
                using (form = (Form)Activator.CreateInstance(type))
                {
                    form.ShowInTaskbar = false;
                    form.StartPosition = FormStartPosition.Manual;
                    form.Location = new Point(-5000, -5000);
                    form.Opacity = 0;
                    form.Show();
                    Check(form.IsHandleCreated && form.Visible, "load");
                    opened++;
                    if (capture || !hasDialogs)
                    {
                        entry.Value();
                        if (capture) Check(messages.Count == 0, "unexpected dialog");
                        tested++;
                        Console.WriteLine("PASS " + name);
                    }
                    form.Close();
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine("FAIL " + name + ": " + ex.GetBaseException());
            }
        }
        Console.WriteLine("{0}: opened={1} functional={2} assertions={3} failed={4}",
            args[1], opened, tested, assertions, failed);
        return failed == 0 && tested > 0 ? 0 : 1;
    }

    static void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException(label);
        assertions++;
    }

    static T Get<T>(string name) => (T)form.GetType().GetField(name, Fields).GetValue(form);
    static void Set(string name, object value) => form.GetType().GetField(name, Fields).SetValue(form, value);
    static TextBox Input(string name) => Get<TextBox>(name);
    static string LabelText(string name) => Get<Label>(name).Text;
    static ListBox List(string name = "listBox1") => Get<ListBox>(name);
    static void Click(string name = "button1")
    {
        var button = Get<Button>(name);
        Check(button.CanSelect, "disabled or hidden: " + name);
        button.PerformClick();
    }

    static void ExpectDialog(string fragment)
    {
        Check(messages.Count == 1 && messages[0].Contains(fragment), "expected one dialog: " + fragment);
        messages.Clear();
    }

    // Raise the framework events so the wiring in each designer is exercised too.
    static void Raise(object target, string name, EventArgs args)
    {
        target.GetType().GetMethod("On" + name, Fields, null, new[] { args.GetType() }, null)
            .Invoke(target, new object[] { args });
    }
    static void Key(Keys key, bool down = true) => Raise(form, down ? "KeyDown" : "KeyUp", new KeyEventArgs(key));
    static void Mouse(string action, int x, int y, MouseButtons button = MouseButtons.Left) =>
        Raise(form, "Mouse" + action, new MouseEventArgs(button, 1, x, y, 0));
    static void Tick(int count = 1, string name = "gameTimer")
    {
        var timer = Get<Timer>(name);
        if (!timer.Enabled) throw new Exception("Stopped timer: " + name);
        var tick = typeof(Timer).GetMethod("OnTick", Fields);
        for (int i = 0; i < count; i++) tick.Invoke(timer, new object[] { EventArgs.Empty });
    }
    static void Paint()
    {
        using (var bmp = new Bitmap(form.ClientSize.Width, form.ClientSize.Height))
        using (var g = Graphics.FromImage(bmp))
        using (var args = new PaintEventArgs(g, form.ClientRectangle))
            Raise(form, "Paint", args);
    }

    static void GradeAndTheme()
    {
        var box = Get<ComboBox>("comboBox1");
        Check(box.Items.Count == 17, "class count");
        for (int i = 0; i < 17; i++)
        {
            box.SelectedIndex = i;
            ExpectDialog(i < 4 ? "İlkokul" : i < 8 ? "Ortaokul" : i < 12 ? "Lise" : "Üniversite");
        }
        box.SelectedIndex = -1;
        for (int i = 1; i <= 2; i++)
        {
            Get<RadioButton>("radioButton" + i).Checked = true;
            Click();
            Check(form.BackColor == (i == 1 ? Color.Black : Color.White) &&
                  form.ForeColor == (i == 1 ? Color.White : Color.Black), "contrast");
        }
    }

    static void Hardware()
    {
        var box = Get<ComboBox>("comboBox1");
        Click();
        ExpectDialog("Hatalı Seçim");
        foreach (string name in new[] { "Mouse", "Klavye", "Yazıcı", "Hoparlör", "Scanner", "Ekran Kartı", "Ses Kartı" })
        {
            box.SelectedItem = name;
            Check(box.Text == name, "hardware item " + name);
            Click();
            ExpectDialog(name.EndsWith("Kartı") ? "İç Donanım" : "Dış Donanım");
        }
    }

    static void Counter()
    {
        var t = Input("textBox1");
        Click("button2");
        Check(t.Text == "1", "increment");
        Click();
        Check(t.Text == "0", "decrement");
        foreach (string s in new[] { "", "x", "-2147483648", "2147483647" })
        {
            t.Text = s;
            Click(s.StartsWith("-") ? "button1" : "button2");
            ExpectDialog("tam sayı");
            Check(t.Text == s, "no wrap");
        }
    }

    static void Motion()
    {
        var picture = Get<PictureBox>("pictureBox1");
        Check(picture.Image != null, "embedded graphic");
        for (int i = 0; i < 3; i++)
        {
            Click("button" + (i + 1));
            picture.Left = 1;
            Tick(1, "timer1");
            Check(picture.Left == 1 + new[] { 5, 15, 35 }[i], "distance");
            Check(Get<Timer>("timer1").Interval == new[] { 50, 20, 10 }[i], "interval");
            picture.Left = form.Width;
            Tick(1, "timer1");
            Check(picture.Left == -picture.Width, "wrap");
        }
    }

    static void Multiples()
    {
        Action<string, string> run = (a, b) => { Input("textBox1").Text = a; Input("textBox2").Text = b; Click(); };
        for (int i = 0; i < 2; i++)
        {
            run("-6", "10");
            Check(List().Items.Cast<int>().SequenceEqual(new[] { -5, 0, 5, 10 }), "negative and repeat");
        }
        run("2147483645", "2147483647");
        Check(List().Items.Count == 1 && (int)List().Items[0] == 2147483645, "int.MaxValue");
        run("5", "5");
        Check(List().Items.Count == 1, "equal");
        run("1", "4");
        Check(List().Items.Count == 0, "no multiple");
        run("10", "1"); ExpectDialog("tam sayı");
        run("x", "1"); ExpectDialog("tam sayı");
        run("-2147483648", "2147483647"); ExpectDialog("10000");
        Check(List().Items.Count == 0, "oversized range");
    }

    static void Race()
    {
        var timer = Get<Timer>("timer1");
        var choice = Get<ComboBox>("cmbAtSec");
        var bet = Input("txtBahis");
        var start = Get<Button>("btnBaslat");
        var reset = Get<Button>("btnSifirla");
        var horses = Enumerable.Range(1, 3).Select(i => Get<PictureBox>("pictureBox" + i)).ToArray();
        int origin = horses[0].Left;
        Set("rastgele", new Random(42));
        Check(choice.Items.Cast<string>().Distinct().Count() == 3 && choice.SelectedIndex == 0, "choices");
        foreach (var s in new[] { "", "a", "0", "-1", "1001" })
        {
            bet.Text = s;
            Click("btnBaslat");
            ExpectDialog("tutar");
            Check(!timer.Enabled && Get<long>("bakiye") == 1000, "invalid stake");
        }
        bet.Text = "100";
        Click("btnBaslat");
        start.PerformClick();
        reset.PerformClick();
        Check(timer.Enabled && !choice.Enabled && !start.Enabled && !reset.Enabled && !bet.Enabled &&
              Get<long>("bakiye") == 900, "single debit");
        for (int i = 0; i < 300 && timer.Enabled; i++) Tick(1, "timer1");
        Check(!timer.Enabled && messages.Count == 1 && start.Enabled && reset.Enabled, "finish");
        long balance = messages[0].Contains("Kazancın") ? 1200 : 900;
        Check(Get<long>("bakiye") == balance, "settlement");
        messages.Clear();
        for (int i = 0; i < 3; i++)
        {
            choice.SelectedIndex = i;
            Click("btnBaslat");
            Check(horses.All(h => h.Left == origin), "fresh track");
            horses[i].Left = Get<Label>("lblBitis").Left - horses[i].Width - 1;
            Tick(1, "timer1");
            ExpectDialog("Kazancın: 300");
            balance += 200;
            Check(Get<long>("bakiye") == balance, "payout");
        }
        while (balance > 0)
        {
            bet.Text = Math.Min(balance, 1000).ToString();
            Click("btnBaslat");
            horses[0].Left = Get<Label>("lblBitis").Left;
            Tick(1, "timer1");
            ExpectDialog("Kaybettin");
            balance -= long.Parse(bet.Text);
            Check(Get<long>("bakiye") == balance, "loss");
        }
        Click("btnSifirla");
        Check(horses.All(h => h.Left == origin) && Get<long>("bakiye") == 1000, "play again");
    }

    static void SplitHardware()
    {
        Click(); Click();
        Check(List("listBox3").Items.Cast<string>().SequenceEqual(new[] {
            "Ram", "Anakart", "Ekran Kartı", "İşlemci", "Sabit Disk" }), "internal");
        Check(List("listBox2").Items.Cast<string>().SequenceEqual(new[] {
            "Hoparlör", "Yazıcı", "Mikrofon", "Monitör", "Klavye" }), "external");
    }

    static void Sequence()
    {
        Click(); Click();
        Check(List().Items.Cast<int>().SequenceEqual(Enumerable.Range(1, 10)), "1..10 once");
    }

    static void Sum()
    {
        Action<string> add = s => { Input("txtSayi").Text = s; Click("btnEkle"); };
        Click("btnTopla"); ExpectDialog("hiç sayı");
        add(" "); ExpectDialog("sayı giriniz");
        foreach (var s in new[] { "NaN", "1.25", "x" })
        {
            add(s); ExpectDialog("geçerli");
        }
        add("1,25"); add("2,5"); Click("btnTopla");
        Check(LabelText("lblSonuc") == "3,75", "decimal");
        Input("txtSayi").Text = "-1";
        Raise(Input("txtSayi"), "KeyDown", new KeyEventArgs(Keys.Enter));
        ExpectDialog("Kota doldu");
        Check(!Get<Button>("btnEkle").Enabled && List("lstSayilar").Items.Count == 3, "quota");
        Click("btnTopla");
        Check(LabelText("lblSonuc") == "2,75", "negative");
        Click("btnSifirla");
        Check(Get<Button>("btnEkle").Enabled && List("lstSayilar").Items.Count == 0 &&
              LabelText("lblSonuc") == "0", "reset");
        add(decimal.MaxValue.ToString()); add("1"); Click("btnTopla");
        ExpectDialog("aralığını");
        Click("btnSifirla");
        add("0,001"); Click("btnTopla");
        Check(LabelText("lblSonuc") == "0,001", "small decimal");
    }

    static void Contacts()
    {
        var list = List("lstKisiler");
        Action<string> add = name => {
            Input("txtAd").Text = name;
            Input("txtSoyad").Text = "test";
            Click("btnEkle");
        };
        Click("btnSil"); ExpectDialog("seçiniz");
        add(" "); ExpectDialog("doldurunuz");
        add("Zeta"); add(" ipek "); add("Ada"); add("İPEK"); ExpectDialog("mevcut");
        Check(list.Items.Cast<string>().SequenceEqual(new[] { "Ada Test", "İpek Test", "Zeta Test" }), "Turkish sort");
        Input("txtArama").Text = "ipek";
        Check(list.Items.Count == 1 && LabelText("lblKayitSayisi").EndsWith("1 / 3"), "Turkish filter");
        list.SelectedIndex = 0;
        Click("btnSil");
        Check(list.Items.Count == 0 && LabelText("lblKayitSayisi").EndsWith("0 / 2"), "delete filtered");
        Input("txtArama").Clear();
        Check(list.Items.Count == 2, "clear filter");
    }

    static void Home()
    {
        Click();
        Check(List().Items.Cast<string>().SequenceEqual(new[] { "Lambalar Kapalı", "Kombi Kapalı" }), "report");
        foreach (bool on in new[] { true, false })
        {
            Get<CheckBox>("checkBox1").Checked = Get<CheckBox>("checkBox2").Checked = on;
            string status = on ? "Açık" : "Kapalı";
            Check(List().Items.Cast<string>().Reverse().Take(2).All(s => s.EndsWith(status)), "home state");
        }
        Check(List().Items.Count == 6, "events");
        Click("button2");
        Check(List().Items.Count == 0, "clear report");
    }

    static void Menu()
    {
        int[][] prices = { new[] { 50, 100, 70, 30 }, new[] { 30, 30, 30, 30 },
                           new[] { 50, 50, 50, 50 }, new[] { 20, 25, 40, 30 } };
        for (int code = 0; code < 625; code++)
        {
            int total = 0, options = code;
            for (int group = 0; group < 4; group++)
            {
                int item = options % 5 - 1;
                options /= 5;
                Get<ComboBox>("comboBox" + (group + 1)).SelectedIndex = item;
                if (item >= 0) total += prices[group][item];
            }
            Click();
            decimal[] expected = { total, total / 2m, total * 0.90m };
            for (int i = 0; i < expected.Length; i++)
            {
                string text = Input("textBox" + (i + 1)).Text;
                Check(text.EndsWith(" TL") && decimal.Parse(text.Replace(" TL", "")) == expected[i], "menu " + code);
            }
        }
    }

    static void Room()
    {
        foreach (var s in new[] { "1", "7331", "7332", "0", "-1", "", "A", "2147483648" })
        {
            Input("textBox1").Text = s;
            Click();
            string expected = s == "7332" ? "413" : s == "7331" || s == "1" ? "402" : "Geçerli";
            Check(LabelText("label5").StartsWith(expected), "room " + s);
        }
    }

    static void Keypad()
    {
        for (int i = 1; i <= 10; i++)
        {
            Click("button" + i);
            Check(LabelText("label1") == (i % 10).ToString(), "digit");
        }
    }

    static void Gallery()
    {
        var colors = new HashSet<int>();
        for (int i = 1; i <= 4; i++)
        {
            Get<RadioButton>("radioButton" + i).Checked = true;
            for (int j = 1; j <= 4; j++)
            {
                var image = Get<PictureBox>("pictureBox" + j);
                Check(image.Visible == (j == i), "exactly one image");
                if (j == i) colors.Add(((Bitmap)image.Image).GetPixel(0, 0).ToArgb());
            }
        }
        Check(colors.Count == 4, "distinct scenes");
    }

    static void Switches()
    {
        var names = new[] { "checkBox1_salon", "checkBox2_mutfak", "checkBox3_garaj" };
        for (int bits = 0; bits < 8; bits++)
        {
            for (int i = 0; i < 3; i++) Get<CheckBox>(names[i]).Checked = (bits & (1 << i)) != 0;
            for (int i = 0; i < 3; i++)
                Check(LabelText("label" + (i + 2) + "_sonuc") == ((bits & (1 << i)) != 0 ? "Açık" : "Kapalı"), "switch");
        }
    }

    static void Arithmetic()
    {
        Input("textBox1").Text = "7"; Input("textBox2").Text = "2";
        string[] operations = { "button1_textBox_topla", "button1", "button3", "button4" };
        string[] results = { "9", "5", "14", "3,5" };
        for (int i = 0; i < operations.Length; i++)
        {
            Click(operations[i]);
            Check(Input("textBox3").Text == results[i], operations[i]);
        }
        Input("textBox2").Text = "0"; Click("button4"); ExpectDialog("Sıfıra");
        Check(Input("textBox3").Text == "", "stale result");
        Input("textBox2").Clear(); Click(); ExpectDialog("Geçerli");
        Input("textBox4").Text = "-3"; Click("button2"); ExpectDialog("= 9");
        Input("textBox5").Text = "3"; Input("textBox6").Text = "8";
        Click("cevap"); ExpectDialog("= 49");
        Input("textBox4").Text = decimal.MaxValue.ToString();
        Click("button2"); ExpectDialog("aralığını");
    }

    static void Discount()
    {
        Input("textBox1").Text = "10,50";
        string[] expected = { "9,45", "7,88", "5,25", "2,63" };
        for (int i = 0; i < 4; i++)
        {
            Click("button" + (i + 1));
            Check(LabelText("label3") == expected[i], "discount");
        }
        foreach (var s in new[] { "a", "", "-20" })
        {
            Input("textBox1").Text = s; Click();
            Check(LabelText("label3") == "Geçersiz fiyat", "invalid price");
        }
    }

    static void Net()
    {
        Click(); ExpectDialog("tam sayı");
        Input("TextBox_td").Text = "20"; Input("TextBox_ty").Text = "3";
        Input("TextBox_md").Text = "0"; Input("TextBox_my").Text = "2";
        Click();
        Check(Input("TextBox_tn").Text == "19" && Input("TextBox_mn").Text == "-0,67", "net");
        foreach (var s in new[] { "1,5", "-1", "?" })
        {
            Input("TextBox_ty").Text = s; Click(); ExpectDialog("tam sayı");
            Check(Input("TextBox_tn").Text + Input("TextBox_mn").Text == "", "clear both");
        }
    }

    static void Grades()
    {
        Click("button2"); ExpectDialog("adını");
        Input("textBox1").Text = "Test";
        Input("textBox5").Text = "5";
        foreach (int mark in new[] { 0, 50, 51, 69, 70, 84, 85, 100 })
        {
            for (int i = 2; i <= 4; i++) Input("textBox" + i).Text = mark.ToString();
            Click();
            string letter = mark >= 85 ? "AA" : mark >= 70 ? "BB" : mark > 50 ? "CC" : "FF";
            Check(LabelText("label_harfnotu").StartsWith(letter) && LabelText("label8") == mark + ",00", "grade boundary");
            if (mark >= 70) Check(LabelText("label6").StartsWith(mark >= 85 ? "Takdir" : "Teşekkür"), "certificate");
        }
        Input("textBox2").Text = "60"; Input("textBox3").Text = "80";
        Click("button2");
        Check(LabelText("label8") == "77,00" && List().Items.Count == 1, "weighted grade");
        Input("textBox5").Text = "6"; Click();
        Check(LabelText("label6").Contains("alamaz"), "absence");
        Input("textBox5").Text = "0"; Get<CheckBox>("checkBox1").Checked = true; Click();
        Check(LabelText("label6").Contains("alamaz"), "discipline");
        Input("textBox5").Text = "-1"; Click("button2"); ExpectDialog("Devamsızlık");
        Input("textBox2").Text = "101"; Click("button2"); ExpectDialog("0 ile 100");
        Check(List().Items.Count == 1 && LabelText("label8") == "—", "invalid grade not saved");
    }

    static IList Items(string field) => Get<IList>(field);

    static object Add(string collection, params object[] pairs)
    {
        var items = Items(collection);
        var type = items.GetType().GetGenericArguments()[0];
        var item = Activator.CreateInstance(type);
        for (int i = 0; i < pairs.Length; i += 2)
            type.GetField((string)pairs[i]).SetValue(item, pairs[i + 1]);
        items.Add(item);
        return item;
    }

    static void Simulation()
    {
        Set("rnd", new Random(10));
        var initial = Items("particles")[0];
        for (int i = 1; i <= 4; i++)
        {
            if (i % 2 == 0) Click("btnTheme"); else Key(Keys.R);
            Check(Get<int>("currentTheme") == i % 4, "theme cycle");
        }
        Key(Keys.Space);
        Check(Items("particles").Count == 145 && Items("particles")[0] != initial, "redistribution");
        Mouse("Move", 600, 300);
        Mouse("Down", 600, 300);
        Check(Items("shockwaves").Count == 1, "wave");
        Mouse("Down", 600, 300, MouseButtons.Right);
        Check(Get<bool>("isRightMouseDown"), "attraction");
        Tick(60, "renderTimer");
        Mouse("Up", 600, 300, MouseButtons.Right);
        Check(!Get<bool>("isRightMouseDown") && Items("shockwaves").Count == 0, "release");
        Tick(9940, "renderTimer");
        foreach (var p in Items("particles"))
        {
            var type = p.GetType();
            float x = (float)type.GetProperty("X").GetValue(p);
            float y = (float)type.GetProperty("Y").GetValue(p);
            Check(x >= 0 && x <= form.Width && y >= 0 && y <= form.Height, "particle bounds");
        }
        Paint();
    }

    static void Shooter()
    {
        Set("rnd", new Random(42));
        Key(Keys.W); Tick(); Key(Keys.W, false);
        PointF player = Get<PointF>("playerPos");
        Check(player.Y < 380, "movement");
        Add("enemies", "X", player.X + 32f, "Y", player.Y, "HP", 1, "Radius", 10f, "Points", 20);
        Mouse("Move", 900, (int)player.Y); Mouse("Down", 900, (int)player.Y);
        Tick(2);
        Check(Get<int>("score") == 20 && Items("enemies").Count == 0, "hit");
        Mouse("Up", 900, 300);
        Tick(43);
        Check(Items("enemies").Count > 0, "spawn");
        Key(Keys.Space);
        Check(Items("enemies").Count == 0 && Get<int>("bombs") == 2 && Get<int>("score") > 20, "clear");
        Paint();
        for (int i = 0; i < 3000 && !Get<bool>("isGameOver"); i++) Tick();
        Check(Get<bool>("isGameOver") && Get<int>("playerHealth") == 0, "game over");
        Paint();
        Key(Keys.A); Mouse("Down", 800, 300); Key(Keys.R);
        Check(Get<int>("score") == 0 && Get<int>("playerHealth") == 100 && Get<int>("bombs") == 3 &&
              Get<int>("spawnTimer") == 0 && Get<int>("shootCooldown") == 0, "restart");
        Tick();
        Check(Get<PointF>("playerPos").X == 600 && Items("bullets").Count == 0, "no leaked inputs");
        int replays = 0;
        for (int i = 0; i < 10000; i++)
        {
            Tick();
            if (i % 250 == 0) Paint();
            if (Get<bool>("isGameOver")) { Key(Keys.R); replays++; }
        }
        Check(replays > 1, "repeated play");
    }

    static int State() => Get<int>("gameState");
    static string Upgrades() => string.Join("|", new[] { "weaponCount", "bulletDamage", "fireRate",
        "pierceCount", "speed", "maxHp", "magnetRange" }.Select(n => Get<object>(n).ToString()));

    static void Arena()
    {
        Set("rnd", new Random(75));
        Check(State() == 0, "menu");
        Paint();
        Key(Keys.Enter);
        Check(State() == 1, "start");
        Key(Keys.D); Key(Keys.Space); Tick(); Key(Keys.D, false);
        var p = Get<PointF>("playerPos");
        Check(p.X > 650 && Get<float>("dashCooldown") > 0, "dash");
        Tick(15);
        Check(Items("trail").Count == 8, "trail length");
        Items("enemies").Clear();
        Add("enemies", "X", p.X + 56f, "Y", p.Y, "Hp", 1f, "MaxHp", 1f,
            "Radius", 10f, "XpValue", 50, "ScoreValue", 400);
        for (int i = 0; i < 80 && State() == 1; i++) Tick();
        Check(State() == 2 && Get<int>("level") == 2 && Get<int>("score") == 400, "progression");
        Check(Items("currentCards").Count == 3, "cards");
        Paint();
        var rect = Get<Rectangle[]>("cardRects")[0];
        Mouse("Move", rect.X + 10, rect.Y + 10);
        Mouse("Down", 2, 2);
        Check(State() == 2, "ignore stale hover");
        string before = Upgrades();
        Mouse("Down", rect.X + 10, rect.Y + 10);
        Check(State() == 1 && before != Upgrades(), "apply upgrade");
        Tick();
        Check(Get<int>("wave") == 2, "next wave");

        // Losing the last health point must end the game even with a gem at the same position.
        Set("hp", 0.1f);
        Add("enemies", "X", p.X, "Y", p.Y, "Hp", 10f, "MaxHp", 10f, "Radius", 12f);
        Add("gems", "X", p.X, "Y", p.Y, "Value", Get<int>("nextXp"));
        Tick();
        Check(State() == 3 && Get<float>("hp") == 0, "final hit wins over XP");
        Paint();
        Key(Keys.W); Key(Keys.R);
        Check(State() == 1 && Get<int>("level") == 1 && Get<int>("score") == 0 &&
              Get<int>("hoveredCard") == -1 && Items("gems").Count == 0 &&
              Items("currentCards").Count == 0 && !Get<bool>("up"), "restart");
        int replays = 0;
        for (int i = 0; i < 10000; i++)
        {
            Tick();
            if (i % 250 == 0) Paint();
            if (State() == 2) Mouse("Down", rect.X + 10, rect.Y + 10);
            if (State() == 3) { Key(Keys.Enter); replays++; }
        }
        Check(replays > 0 && State() == 1, "repeated play");
    }
}

