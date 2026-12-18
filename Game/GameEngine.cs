namespace Pearl;

public class GameEngine
{
    private readonly List<ShellType> chamber = new();
    private readonly Random random;
    private int round;
    public int Round
    {
        get => round;
        private set => round = value > 0 ? value : throw new ArgumentOutOfRangeException();
    }
    public Player Human { get; }
    public Player Bot { get; } = new("Капитан");
    public Player Current { get; private set; }
    public Player Other => Current == Human ? Bot : Human;
    public Difficulty Mode { get; }
    public int Live => chamber.Count(x => x == ShellType.Live);
    public int Blanks => chamber.Count - Live;
    public ShellType? Known { get; private set; }
    public bool Over => Human.Health == 0 || Bot.Health == 0;
    public int Score => Bot.Health == 0 ? Human.Health * 10 + (Mode == Difficulty.Hard ? 150 : 100) : 0;

    public GameEngine(string name, Difficulty mode, int? seed = null)
    {
        Human = new Player(name);
        Current = Human;
        Mode = mode;
        random = seed.HasValue ? new Random(seed.Value) : new Random();
        Reload();
    }

    private void Reload()
    {
        Round++;
        bool hard = Mode == Difficulty.Hard;
        for (int i = 0; i < 6; i++)
            chamber.Add(i < (hard ? 4 : 3) ? ShellType.Live : ShellType.Blank);
        ShellType[] shuffled = chamber.ToArray();
        random.Shuffle(shuffled);
        chamber.Clear();
        chamber.AddRange(shuffled);
        Human.Deal(Draw(hard ? 2 : 3));
        Bot.Deal(Draw(hard ? 3 : 2));
    }

    private IEnumerable<GameItem> Draw(int count)
    {
        GameItem[] pool = { new RumItem(), new SpyglassItem(), new HarpoonItem(),
                            new AnchorChainItem(), new OverboardItem() };
        random.Shuffle(pool);
        return pool.Take(count);
    }

    internal ShellType Peek()
    {
        if (chamber.Count == 0) throw new EmptyChamberException();
        return chamber[0];
    }

    private ShellType Take()
    {
        ShellType shell = Peek();
        chamber.RemoveAt(0);
        Known = null;
        return shell;
    }

    public static string Describe(ShellType shell) => shell == ShellType.Live ? "пуля" : "жемчужина";

    internal string Inspect()
    {
        Known = Peek();
        return Current == Human ? "труба → " + Describe(Known.Value) : "смотрит в трубу";
    }

    internal string Discard() => "за борт → " + Describe(Take());

    // Сначала списываем предмет из старой руки, затем при необходимости раздаём новую.
    private string Finish(string message)
    {
        if (!Over && chamber.Count == 0)
        {
            Reload();
            message += $" • Новый барабан №{Round}";
        }
        return message;
    }

    public string UseItem(int index)
    {
        if (Over || index < 0 || index >= Current.Items.Count) return "Предмет недоступен.";
        GameItem item = Current.Items[index];
        if (!item.CanUse(this)) return item.Hint;
        string result = item.Apply(this);
        Current.Spend(index);
        return Finish(Current.Name + " • " + result);
    }

    public string Shoot(bool self)
    {
        if (Over) return "Партия окончена.";
        Player target = self ? Current : Other;
        ShellType shell = Take();
        string result = $"{Current.Name} → {(self ? "себя" : target.Name)} • {Describe(shell)}";
        if (shell == ShellType.Live)
        {
            int damage = Current.Boost ? 2 : 1;
            Current.Boost = false;
            target.ChangeHealth(-damage);
            result += $" −{damage} HP";
        }
        // Цепь расходуется только в момент реальной передачи хода.
        if (!Over && !(self && shell == ShellType.Blank))
        {
            if (Other.Skip)
            {
                result += $" • {Other.Name} пропускает ход";
                Other.Skip = false;
            }
            else Current = Other;
        }
        return Finish(result);
    }

    // Один шаг за тик таймера. Бот знает порядок только после трубы.
    public string BotStep()
    {
        if (Over || Current != Bot) return "Ход недоступен.";
        bool hard = Mode == Difficulty.Hard;
        for (int i = 0; i < Bot.Items.Count; i++)
        {
            GameItem item = Bot.Items[i];
            if (!item.CanUse(this)) continue;
            if (item is OverboardItem && (hard || Known != null || Blanks <= Live)) continue;
            if (item is SpyglassItem && (Live == 0 || Blanks == 0)) continue;
            if (item is AnchorChainItem && (Known == ShellType.Blank || Live == 0)) continue;
            return UseItem(i);
        }
        bool self = Known == ShellType.Blank ||
            (Known == null && (Live == 0 || (hard && Blanks > 2 * Live)));
        return Shoot(self);
    }
}
