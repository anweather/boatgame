using System.Collections.Generic;
using UnityEngine;

// The crew's sheets chafing in play (B512, D23, D7): on the keeper each sail's sheet of each crewed boat, whoever's machine runs her (#1579), is the core's ChafedLines, stepped with the sail's push (the sheet's pull, sent by her runner when that is another machine, Sail.Haul) and the game's one chance book (ChancesInPlay), and its parted sheet is written to Sail.SheetParted on every machine, so the sail flogs and drives nothing; each worn line is sent to the others when it changes and every ToldAgainEvery seconds (Shared.Send.LineChafed), and its moment waiting is the book's, shared. Drawn: a frayed sheet shows a tuft of loose strands where it rubs, one springing out and back while its moment waits; a parted sheet's end whips from the sail's corner. An empty hand that looks at a parted sheet's end where it is made fast on deck (BoatRig.SheetMadeFast) and closes knots it (the keeper's; another player's knot goes to it, Shared.Send.KnotLine); a boat tied up at the village has her worn lines renewed. CHAFE lines in the log on every machine.
public class ChafedSheets : MonoBehaviour
{
    public const float Reach = ChafedSheetsShown.Reach, LooksWithin = ChafedSheetsShown.LooksWithin, RubsAt = ChafedSheetsShown.RubsAt, StrandLong = ChafedSheetsShown.StrandLong, StrandWide = ChafedSheetsShown.StrandWide, SpringsHz = ChafedSheetsShown.SpringsHz, PartedEnd = ChafedSheetsShown.PartedEnd, FlogHz = ChafedSheetsShown.FlogHz, FlogSwing = ChafedSheetsShown.FlogSwing, ToldAgainEvery = ChafedSheetsShown.ToldAgainEvery, StepsAtMost = ChafedSheetsShown.StepsAtMost;

    static readonly Vector3[] strandsAt = new Vector3[ChafedSheetsShown.StrandPoints];

    sealed class Drawn
    {
        public LineRenderer strands;
        public bool frayed, parted;
    }

    static ChafedSheets here;

    public static ChafedLines Lines { get; private set; } = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        here = null;
        Lines = new ChafedLines();
        _ = Here;
    }

    public static ChafedSheets Here
    {
        get
        {
            if (here == null)
            {
                here = new GameObject("Chafed sheets").AddComponent<ChafedSheets>();
                DontDestroyOnLoad(here.gameObject);
            }
            return here;
        }
    }

    readonly Dictionary<(string, int), Drawn> drawn = new();
    readonly List<ChafedLines.Hauled> hauled = new();
    readonly Dictionary<Boat, string> names = new();

    string NameOf(Boat b)
    {
        if (!names.TryGetValue(b, out var n)) names[b] = n = b.name;
        return n;
    }

    double steppedAt = double.NaN, toldAgainAt = double.NegativeInfinity;
    bool wasClosed, pointed;

    int Seed => Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;

    void Update()
    {
        using var cost = Cost.Of("ChafedSheets.Update");
        double now = GameClock.World;
        var book = ChancesInPlay.Of(Seed, now);
        bool keeper = Shared.Keeper;
        Lines.Keeps(keeper);
        float dt = ChafedSheetsShown.Step(now, steppedAt);
        steppedAt = now;
        if (keeper)
        {
            Keep(book, now, dt);
            Renew(book, now);
            if (ChafedSheetsShown.ToldAgain(GameClock.Now, toldAgainAt))
            {
                toldAgainAt = GameClock.Now;
                foreach (var s in Lines.Saved()) Told(s.boat, s.mast);
            }
        }
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Step == null) continue;
            for (int m = 0; m < b.MastCount; m++) b.SailOf(m).SheetParted = Lines.Parted(NameOf(b), m);
        }
        var me = Sailor.Mine;
        if (pointed && me != null) me.LooseAt = null;
        pointed = false;
        if (me != null && me.boat != null && !me.boat.Stowed) Hand(me.boat, me);
        if (me != null) wasClosed = me.HandClosed;
        ChancesInPlay.Share(now, keeper, Shared.Together && Shared.Joined, c => Shared.Send.Chance(c.waiting.kind, c.waiting.place, c.waiting.began, c.waiting.settles, c.quietUntil, c.bitesHarmless));
    }

    void Keep(ChanceBook book, double now, float dt)
    {
        hauled.Clear();
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || b.Step == null || b.Crew.Count == 0 || b.design.sailArea <= 0f) continue;
            float strength = ChafedLines.StrengthOf(b.design, b.MastCount);
            if (RaftFires.TakeBurntSheet(b))
            {
                var burnt = Lines.Of(NameOf(b), 0, strength);
                burnt.Restore(1f, true, burnt.Knots);
                Told(NameOf(b), 0);
            }
            for (int m = 0; m < b.MastCount; m++)
                hauled.Add(new ChafedLines.Hauled { boat = NameOf(b), mast = m, strength = strength, pull = b.SailOf(m).Haul(b.remote) });
        }
        if (dt <= 0f) return;
        foreach (var t in Lines.Step(book, hauled, now, dt))
        {
            var line = Lines.Find(t.boat, t.mast);
            Debug.Log(t.news switch
            {
                ChafedLines.News.Frayed => $"CHAFE {t.boat} sheet {t.mast}: frayed, loaded {LoadOn(t.boat, t.mast, line):0.00} of its {line.strength:0} N",
                ChafedLines.News.Straining => $"CHAFE {t.boat} sheet {t.mast}: frayed and hauled hard, a strand springs loose ({ChanceRule.ChafedLine.Odds(LoadOn(t.boat, t.mast, line)):0.00} a minute)",
                ChafedLines.News.Parted => $"CHAFE {t.boat} sheet {t.mast}: parted, her sail flogs",
                _ => $"CHAFE {t.boat} sheet {t.mast}: eased, it holds",
            });
            Told(t.boat, t.mast);
        }
    }

    float LoadOn(string boat, int mast, LineChafe line)
    {
        foreach (var h in hauled)
            if (h.boat == boat && h.mast == mast) return line.Load(h.pull);
        return 0f;
    }

    void Renew(ChanceBook book, double now)
    {
        var village = Village.Instance;
        if (village == null) return;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || !Lines.Worn(NameOf(b))) continue;
            if (!ChafedLines.RenewsAt(b.transform.position, village.Hearth, b.Afloat.TiedTo != null)) continue;
            int renewed = Lines.Renew(book, NameOf(b), now);
            Debug.Log(ChafedSheetsShown.Renewed(NameOf(b), renewed));
            for (int m = 0; m < b.MastCount; m++) Told(NameOf(b), m);
        }
    }

    void Hand(Boat boat, Sailor me)
    {
        var cam = Camera.main;
        if (cam == null || !me.HandsEmpty) return;
        var look = cam.transform;
        for (int m = 0; m < boat.MastCount; m++)
        {
            if (!Lines.Parted(NameOf(boat), m)) continue;
            if (boat.Rig.SheetMadeFast(m) is not Vector3 end) continue;
            var to = end - look.position;
            if (to.magnitude > me.ArmsReach + Reach || Vector3.Angle(look.forward, to) > LooksWithin) continue;
            me.LooseAt = end;
            pointed = true;
            if (me.HandClosed && !wasClosed) Knot(NameOf(boat), m);
            return;
        }
    }

    public static void Knot(string boat, int mast)
    {
        if (Shared.Crew) Shared.Send.KnotLine(boat, mast);
        else KnottedHere(boat, mast);
    }

    public static void KnottedHere(string boat, int mast)
    {
        if (!Lines.Knot(boat, mast)) return;
        Debug.Log($"CHAFE {boat} sheet {mast}: knotted, {Lines.Find(boat, mast).Shortened:0.00} m shorter");
        Here.Told(boat, mast);
    }

    void Told(string boat, int mast)
    {
        if (!Shared.Together || !Shared.Joined || !Shared.Keeper) return;
        var s = Lines.SavedOf(boat, mast);
        Shared.Send.LineChafed(s.boat, s.mast, s.chafe, s.parted, s.knots);
    }

    public static void Shown(ChafeSaved s)
    {
        if (Shared.Keeper) return;
        Lines.Keeps(false);
        Lines.Shown(s);
    }

    public static void Load(List<ChafeSaved> saved)
    {
        var tell = Lines.Load(saved);
        Debug.Log($"CHAFE loaded: {Lines.Saved().Count} worn sheets");
        foreach (var s in tell) Here.Told(s.boat, s.mast);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("ChafedSheets.LateUpdate");
        var book = ChancesInPlay.Book;
        float t = (float)(GameClock.Now % 1000.0);
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Step == null) continue;
            for (int m = 0; m < b.MastCount; m++)
            {
                bool frayed = Lines.Frayed(NameOf(b), m), parted = Lines.Parted(NameOf(b), m);
                if (!frayed && !parted && !drawn.ContainsKey((NameOf(b), m))) continue;
                var d = DrawnOf(NameOf(b), m);
                if (frayed != d.frayed || parted != d.parted)
                {
                    Debug.Log($"CHAFE {NameOf(b)} sheet {m} shown {(parted ? "parted" : frayed ? "frayed" : "whole")}");
                    d.frayed = frayed;
                    d.parted = parted;
                }
                var sheet = b.Stowed ? null : b.Rig.SheetDrawn(m);
                bool seen = sheet != null && sheet.enabled && sheet.positionCount >= 2;
                d.strands.enabled = seen && frayed;
                if (!seen) continue;
                if (frayed) Strands(d.strands, sheet, b.transform, Lines.Straining(book, NameOf(b), m), t);
                if (parted) Flog(sheet, b.transform, t);
            }
        }
    }

    Drawn DrawnOf(string boat, int mast)
    {
        if (drawn.TryGetValue((boat, mast), out var d) && d.strands != null) return d;
        var go = new GameObject($"Frayed strands {boat} {mast}");
        go.transform.SetParent(transform, false);
        var r = go.AddComponent<LineRenderer>();
        r.widthMultiplier = StrandWide;
        r.positionCount = 7;
        r.sharedMaterial = BuildingKit.Of(KitLook.Rope);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.enabled = false;
        d = new Drawn { strands = r };
        drawn[(boat, mast)] = d;
        return d;
    }

    static void Strands(LineRenderer strands, LineRenderer sheet, Transform boat, bool straining, float t)
    {
        ChafedSheetsShown.Strands(sheet.GetPosition(0), sheet.GetPosition(sheet.positionCount - 1), boat.up, boat.right, straining, t, strandsAt);
        for (int k = 0; k < strandsAt.Length; k++) strands.SetPosition(k, strandsAt[k]);
    }

    static void Flog(LineRenderer sheet, Transform boat, float t)
    {
        int n = sheet.positionCount;
        var clew = sheet.GetPosition(n - 1);
        var away = boat.TransformDirection(new Vector3(0f, -0.5f, -1f).normalized) * PartedEnd;
        for (int k = 0; k < n; k++)
        {
            sheet.SetPosition(k, ChafedSheetsShown.Flogged(clew, away, boat.right, k, n, t));
        }
    }
}
