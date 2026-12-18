namespace Pearl;

public class MainForm : Form
{
    private readonly Color mint = Color.FromArgb(138, 240, 226);
    private readonly Color pink = Color.FromArgb(255, 165, 212);
    private readonly Color panel = Color.FromArgb(41, 35, 67);
    private readonly ScoreRepository scores = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Pearl", "records.txt"));
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1050 };
    private readonly PictureBox scene = new() { SizeMode = PictureBoxSizeMode.Zoom };
    private readonly Panel side = new();
    private readonly TextBox log = new();
    private readonly ToolTip tips = new();
    private readonly Image? idle, active;
    private GameEngine game = null!;
    private string nickname = "Юнга";

    public MainForm()
    {
        Text = "Последняя жемчужина  /  Pearl";
        ClientSize = new Size(988, 600);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(17, 14, 34);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        using var table = LoadArt("table.png");
        idle = Frame(table, "idle.png") ?? LoadArt("scene.jpg");
        active = Frame(table, "active.png") ?? idle;
        scene.SetBounds(20, 20, 640, 360);
        scene.BackColor = panel;
        side.SetBounds(680, 20, 288, 560);
        log.SetBounds(20, 404, 640, 176);
        log.Multiline = log.ReadOnly = true;
        log.ScrollBars = ScrollBars.Vertical;
        log.BackColor = panel;
        log.ForeColor = mint;
        log.BorderStyle = BorderStyle.None;
        Controls.AddRange(new Control[] { scene, side, log });
        timer.Tick += (_, _) => { timer.Stop(); Act(game.BotStep); };
        FormClosed += (_, _) =>
        {
            timer.Dispose();
            tips.Dispose();
            if (active != idle) active?.Dispose();
            idle?.Dispose();
        };
        Home();
    }

    // Спрайт и фон имеют одинаковую область кадра 16:9.
    private static Image? Frame(Image? table, string file)
    {
        using var sprite = LoadArt(file);
        if (table == null) return sprite == null ? null : new Bitmap(sprite);
        if (sprite == null && file == "active.png") return null;
        var frame = new Bitmap(table.Width, table.Height);
        using var canvas = Graphics.FromImage(frame);
        canvas.DrawImage(table, 0, 0, frame.Width, frame.Height);
        if (sprite != null) canvas.DrawImage(sprite, 0, 0, frame.Width, frame.Height);
        return frame;
    }

    private static Image? LoadArt(string file)
    {
        try { return Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", file)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException)
        { return null; }
    }

    private void ClearSide()
    {
        tips.RemoveAll();
        while (side.Controls.Count > 0) side.Controls[0].Dispose();
    }

    private void Caption(string text, int y, int height, Color color, int size = 11)
    {
        var label = new Label { Text = text, ForeColor = color,
            Font = new Font("Segoe UI", size, FontStyle.Bold), UseMnemonic = false };
        label.SetBounds(0, y, 288, height);
        side.Controls.Add(label);
    }

    private Button Add(string title, int y, Action action, Color? accent = null, int height = 44)
    {
        var button = new Button { Text = title, FlatStyle = FlatStyle.Flat,
            BackColor = accent ?? panel, ForeColor = accent.HasValue ? BackColor : Color.White,
            Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
        button.FlatAppearance.BorderSize = 0;
        button.SetBounds(0, y, 288, height);
        button.Click += (_, _) => action();
        side.Controls.Add(button);
        return button;
    }

    private void Home()
    {
        timer.Stop();
        ClearSide();
        scene.Image = idle;
        Caption("PEARL    /    01", 10, 32, mint);
        Caption("Последняя\r\nжемчужина", 56, 108, pink, 24);
        Add("Новая игра", 197, Setup, mint);
        Add("Правила", 251, Rules);
        Add("Рекорды", 305, Records);
        Add("Выход", 359, Close);
        Caption("Knauts    /    v1.0", 520, 34, mint);
        log.Text = "\r\n   НОЧНАЯ ВАХТА    /    Каюта капитана\r\n\r\n   На столе шесть зарядов. Среди них спрятаны жемчужины.\r\n   Следите за остатком и решайте, когда рискнуть.\r\n\r\n   У каждого по 6 HP. Первый ход за вами.";
    }

    private void Setup()
    {
        ClearSide();
        Caption("Кто на вахте?", 16, 54, pink, 19);
        Caption("Имя игрока", 94, 32, mint);
        var input = new TextBox { Text = nickname };
        input.SetBounds(0, 130, 285, 36);
        side.Controls.Add(input);
        void Start(Difficulty mode)
        {
            string name = input.Text.Trim();
            if (!ScoreRepository.ValidName(name))
            {
                MessageBox.Show(this, "Введите 1–16 символов без пробелов. Допустимы буквы, цифры, дефис и _. Нужна хотя бы одна буква или цифра.");
                input.Focus();
                return;
            }
            nickname = name;
            game = new GameEngine(name, mode);
            log.Text = $"   {mode}   /   Первый барабан. Ваш ход.\r\n";
            RefreshGame();
        }
        Add("Normal    /    3 пули", 209, () => Start(Difficulty.Normal), mint);
        Add("Hard    /    4 пули", 265, () => Start(Difficulty.Hard), pink);
        Add("Назад", 510, Home);
        input.Focus();
        input.SelectAll();
        log.Text = "\r\n   NORMAL    /    3 жемчужины. У вас 3 предмета, у капитана 2.\r\n\r\n   HARD    /    2 жемчужины. У вас 2 предмета, у капитана 3.\r\n   Капитан учитывает долю пустых зарядов.\r\n\r\n   При перезарядке оба получают новый набор предметов.";
    }

    private void Rules() => MessageBox.Show(this,
        "Снизьте HP капитана до нуля. При 0 HP у вас партия проиграна.\n\n" +
        "Пуля отнимает 1 HP. Жемчужина безвредна. Только жемчужина в себя сохраняет ход. Новый барабан заменяет предметы.\n\n" +
        "Предметы не завершают ход. Труба показывает заряд, выброс удаляет его. Ром даёт +1 HP до 6. Цепь отменяет одну передачу хода. Гарпун удваивает урон вашей следующей пули, даже по себе. Эффекты сохраняются при перезарядке.\n\n" +
        "Победа приносит 100 очков на Normal или 150 на Hard плюс 10 за каждый оставшийся HP. В топ попадают только победы.", "Правила");

    private void Records()
    {
        try
        {
            var rows = scores.Load();
            string table = string.Join("\n", rows.Select((s,i) => $"{i+1}.   {s.Name}    •    {s.Points}    /    {s.Mode}"));
            MessageBox.Show(this, rows.Count == 0 ? "Побед пока нет." : table, "Пять лучших партий");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        { MessageBox.Show(this, "Не удалось прочитать рекорды. " + e.Message); }
    }

    private void Act(Func<string> action)
    {
        string lastAction;
        try { lastAction = action(); log.AppendText("   " + lastAction + "\r\n"); }
        catch (EmptyChamberException e)
        {
            MessageBox.Show(this, e.Message + " Вернитесь к новой партии.");
            Home();
            return;
        }
        if (!game.Over) { RefreshGame(); return; }
        string result = game.Score > 0 ? $"Победа!  +{game.Score} очков" : "Поражение";
        if (game.Score > 0)
        {
            try { scores.Save(new ScoreEntry(nickname, game.Score, game.Mode)); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            { result += "\nРекорд не сохранён. " + e.Message; }
        }
        MessageBox.Show(this, result + $"\n\nВы  {game.Human.Health} HP    /    Капитан  {game.Bot.Health} HP\n" + lastAction, "Итог партии");
        Home();
    }

    private static string Status(Player p) =>
        $"{p.Health} / 6 HP" + (p.Boost ? "   ×2" : "") + (p.Skip ? "   цепь" : "");

    private void RefreshGame()
    {
        ClearSide();
        bool human = game.Current == game.Human;
        scene.Image = human ? idle : active;
        Caption(human ? "Ваш ход" : "Ход капитана", 0, 40, mint, 17);
        Caption("Вы              " + Status(game.Human), 46, 28, mint);
        Caption("Капитан    " + Status(game.Bot), 74, 28, pink);
        Caption($"№{game.Round}    Пули  {game.Live}    Жемчуг  {game.Blanks}", 110, 30, Color.White);
        Caption(human && game.Known.HasValue ? "Далее • " + GameEngine.Describe(game.Known.Value) :
            $"{game.Mode}   /   Предметы бота  {game.Bot.Items.Count}", 140, 30, mint);
        Add("В капитана", 182, () => Act(() => game.Shoot(false)), pink).Enabled = human;
        Add("В себя", 234, () => Act(() => game.Shoot(true)), mint).Enabled = human;
        Caption("ПРЕДМЕТЫ", 295, 27, pink, 10);
        for (int i = 0; i < game.Human.Items.Count; i++)
        {
            int index = i;
            var item = game.Human.Items[i];
            var button = Add(item.Name, 324 + i * 46, () => Act(() => game.UseItem(index)), null, 40);
            tips.SetToolTip(button, item.Hint);
            button.Enabled = human;
        }
        Add("В меню", 510, Home);
        if (!human) timer.Start();
    }
}
