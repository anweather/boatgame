using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A game post in the world (G2; GLOSSARY: game post, ribbon, notch, round, count-in): a post with a crossbar and a knocker the village lays by VillageLayout. An empty hand closed on it and opened again within StrikeWithin is a strike (ties or unties the player's ribbon); held longer it holds the post, stamped from the moment it closed; opened it lets go. The host (or a lone player) keeps the post's GameRound and steps it on the shared clock, taking out of it anyone no longer in the session (GameRound.KeepOnly), and a strike unties first every ribbon whose owner is more than GameRound.UntieFrom off the post; a crew member's strike, hold and let go to the host (Shared.Send.PostDeed) and the host sends the post's whole state when it changes and every SendsEvery seconds (Shared.Send.PostState), which every machine shows the same way: a ribbon in each player's colour on the crossbar in the order tied, a notch under it for each round won, the knocks of the count-in and the falling knocks heard StrikeHeard metres off. The race stake (G3) is a post whose round is a race to the dock's bell (BellRace): its round's start begins the race, DockBell hands it each strike with its stamp, and the bell tolls the winner home; a racer reaching the bell up to LaterFor after the race is won is tolled once and brings no raft.
public class GamePost : MonoBehaviour
{
    public const float Reach = 1.6f, Round = 0.4f, StrikeWithin = 0.35f, SendsEvery = 2f, StrikeHeard = 150f, KnockLevel = 0.8f, LaterFor = 60f;
    public const float RibbonLong = 0.38f, RibbonWide = 0.05f, RibbonsApart = 0.11f, NotchApart = 0.035f;

    public static readonly List<GamePost> All = new();

    public bool race;
    public Vector3 Top { get; set; }
    public Vector3 BarFrom { get; set; }
    public Vector3 BarTo { get; set; }

    public readonly GameRound round = new();
    public BellRace Race { get; private set; }
    public RoundPhase Phase { get; private set; }
    public int Knock { get; private set; }
    public int FallingKnock { get; private set; }
    public double StartedAt { get; private set; }
    public IReadOnlyList<int> Players => players;
    public IReadOnlyList<int> Winners => winners;
    public int Notches(int player) => notches.TryGetValue(player, out int n) ? n : 0;
    public bool Holding(int player) => holding.Contains(player);
    public int Heard { get; private set; }

    readonly List<int> players = new(), holding = new(), winners = new();
    readonly Dictionary<int, int> notches = new();
    readonly List<GameObject> drawn = new();
    readonly List<int> present = new();
    string shown = "";
    bool pointed, wasClosed, holdingHere;
    double closedAt = double.NaN;
    float nextSend;
    int sentVersion = -1;

    public int Index => All.IndexOf(this);

    public static GamePost Of(int i) => i >= 0 && i < All.Count ? All[i] : null;

    public static bool AnyPlaying
    {
        get
        {
            foreach (var p in All)
                if (p != null && p.Phase == RoundPhase.Playing) return true;
            return false;
        }
    }

    public static GamePost RaceOn
    {
        get
        {
            foreach (var p in All)
                if (p != null && p.race && p.Race != null && (p.round.Phase == RoundPhase.Playing || p.Race.Decided)) return p;
            return null;
        }
    }

    void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    void OnDisable() => All.Remove(this);

    bool LookedAt(Transform eye, float reach)
    {
        foreach (var at in new[] { Top, (BarFrom + BarTo) * 0.5f })
        {
            var to = at - eye.position;
            float t = Vector3.Dot(to, eye.forward);
            if (t < 0f || t > reach) continue;
            if ((eye.position + eye.forward * t - at).magnitude < Round) return true;
        }
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("GamePost.Update");
        Hands();
        if (Shared.Keeper) Keep();
    }

    void Hands()
    {
        var s = LandCrew.Mine;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        var cam = Camera.main;
        if (s == null || cam == null) return;
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving && !s.Swimming;
        bool closed = s.HandHeld;
        bool on = afoot && s.HandsEmpty && LookedAt(cam.transform, s.ArmsReach + Reach);
        double now = GameClock.Now;
        if (on)
        {
            s.LooseAt = Top;
            pointed = true;
            if (closed && !wasClosed) closedAt = now;
        }
        if (closed && !double.IsNaN(closedAt) && !holdingHere && now - closedAt > StrikeWithin)
        {
            holdingHere = true;
            Deed(1, closedAt);
        }
        if (!closed && wasClosed && !double.IsNaN(closedAt))
        {
            if (holdingHere) Deed(2, now);
            else if (now - closedAt <= StrikeWithin) Deed(0, closedAt);
            holdingHere = false;
            closedAt = double.NaN;
        }
        if (!on && !closed) closedAt = double.NaN;
        wasClosed = closed;
    }

    void Deed(int deed, double stamp)
    {
        if (Shared.Crew) Shared.Send.PostDeed(Index, deed, stamp);
        else DoHere(Shared.Me, deed, stamp);
    }

    public void DoHere(int player, int deed, double stamp)
    {
        if (deed == 0)
        {
            var struck = round.StrikeAmong(player, Apart);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "POST {0} struck by player {1}: {2}", name, player, struck));
        }
        else if (deed == 1) round.Hold(player, stamp);
        else round.Let(player);
    }

    float Apart(int player)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && c.Who == player) return Vector3.Distance(c.Feet, Top);
        return 0f;
    }

    void Present()
    {
        present.Clear();
        if (!Shared.Joined)
        {
            present.Add(Shared.Me);
            return;
        }
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned) present.Add(c.Who);
    }

    void Keep()
    {
        double now = GameClock.Now;
        Present();
        var phase = round.Phase;
        int before = round.Players.Count;
        round.KeepOnly(present, now);
        if (round.Players.Count < before)
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "POST {0} took out {1} gone from the session: {2} in, the round {3}", name, before - round.Players.Count, round.Players.Count, phase == RoundPhase.Playing && round.Phase == RoundPhase.Over ? "over with no winner" : round.Phase.ToString()));
        var heard = round.Step(now);
        if (heard == RoundHeard.Started)
        {
            Race = race ? new BellRace(round) : null;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "POST {0} round {1} started at {2:0.00} s of the shared clock with {3} in{4}", name, round.Rounds, round.StartedAt, round.Players.Count, race ? ": a race to the dock's bell" : ""));
        }
        if (heard == RoundHeard.CalledOff) Debug.Log("POST " + name + " round called off");
        if (Race != null && Race.Step(now))
        {
            Debug.Log("POST " + name + " race won by " + string.Join(", ", Race.Winners()));
            if (DockBell.Instance != null) DockBell.Instance.Tolls(BellRace.WinnerTolls);
        }
        if (Race != null && Race.Decided && round.Phase != RoundPhase.Playing && now - round.EndedAt > LaterFor) Race = null;
        if (round.Version != sentVersion || GameClock.Reached(nextSend))
        {
            nextSend = GameClock.Next(SendsEvery);
            sentVersion = round.Version;
            string state = State();
            if (Shared.Together && Shared.Joined) Shared.Send.PostState(Index, state);
            Show(state);
        }
    }

    string State()
    {
        var inv = CultureInfo.InvariantCulture;
        var held = new List<int>();
        foreach (int p in round.Players) if (round.Holding(p)) held.Add(p);
        var cut = new List<string>();
        foreach (int p in round.Players) if (round.Notches(p) > 0) cut.Add(p.ToString(inv) + ":" + round.Notches(p).ToString(inv));
        foreach (var w in round.Winners) if (!round.In(w) && round.Notches(w) > 0) cut.Add(w.ToString(inv) + ":" + round.Notches(w).ToString(inv));
        return string.Join(";", (int)round.Phase, round.Knock, round.FallingKnock, round.StartedAt.ToString("R", inv),
            string.Join(",", round.Players), string.Join(",", held), string.Join(",", cut), string.Join(",", round.Winners));
    }

    static List<int> Ints(string s)
    {
        var l = new List<int>();
        if (string.IsNullOrEmpty(s)) return l;
        foreach (var x in s.Split(',')) if (int.TryParse(x, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)) l.Add(v);
        return l;
    }

    public void Show(string state)
    {
        if (state == shown) return;
        var f = state.Split(';');
        if (f.Length < 8) return;
        var inv = CultureInfo.InvariantCulture;
        var phase = (RoundPhase)int.Parse(f[0], inv);
        int knock = int.Parse(f[1], inv), falling = int.Parse(f[2], inv);
        if (phase != Phase || knock != Knock || falling != FallingKnock)
        {
            if (knock > Knock || phase == RoundPhase.Playing && Phase != RoundPhase.Playing && knock == 0) Hear("Game: knock", 1f);
            if (falling > FallingKnock) Hear("Game: falling knock", 1f - 0.12f * falling);
            if (Phase == RoundPhase.Playing && phase == RoundPhase.Over && FallingKnock == GameRound.CountTo - 1) Hear("Game: falling knock", 1f - 0.12f * GameRound.CountTo);
        }
        Phase = phase;
        Knock = knock;
        FallingKnock = falling;
        StartedAt = double.Parse(f[3], inv);
        players.Clear();
        players.AddRange(Ints(f[4]));
        holding.Clear();
        holding.AddRange(Ints(f[5]));
        notches.Clear();
        if (!string.IsNullOrEmpty(f[6]))
            foreach (var x in f[6].Split(','))
            {
                var pn = x.Split(':');
                if (pn.Length == 2) notches[int.Parse(pn[0], inv)] = int.Parse(pn[1], inv);
            }
        winners.Clear();
        winners.AddRange(Ints(f[7]));
        shown = state;
        Draw();
    }

    void Hear(string what, float pitch)
    {
        Heard++;
        Sounds.Once(what, Top, KnockLevel, pitch, 3f, StrikeHeard);
    }

    void Draw()
    {
        foreach (var g in drawn) if (g != null) Destroy(g);
        drawn.Clear();
        var along = (BarTo - BarFrom).normalized;
        var cloth = BuildingKit.Of(KitLook.Cloth);
        var cutLook = BuildingKit.Of(KitLook.Log);
        var ids = new List<int>(players);
        foreach (var n in notches) if (!ids.Contains(n.Key)) ids.Add(n.Key);
        for (int k = 0; k < ids.Count; k++)
        {
            int p = ids[k];
            var hang = BarFrom + along * (0.15f + k * RibbonsApart);
            if (players.Contains(p))
            {
                var ribbon = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ribbon.name = "Ribbon " + p;
                Destroy(ribbon.GetComponent<Collider>());
                ribbon.transform.SetParent(transform, false);
                ribbon.transform.SetPositionAndRotation(hang + Vector3.down * (RibbonLong * 0.5f + 0.04f), Quaternion.LookRotation(Vector3.Cross(along, Vector3.up), Vector3.up));
                ribbon.transform.localScale = new Vector3(RibbonWide, RibbonLong, 0.008f);
                var r = ribbon.GetComponent<MeshRenderer>();
                if (cloth != null) r.material = new Material(cloth) { color = KitPalette.Dye(p), hideFlags = HideFlags.DontSave };
                drawn.Add(ribbon);
            }
            for (int n = 0; n < Notches(p); n++)
            {
                var notch = GameObject.CreatePrimitive(PrimitiveType.Cube);
                notch.name = "Notch " + p + "." + n;
                Destroy(notch.GetComponent<Collider>());
                notch.transform.SetParent(transform, false);
                notch.transform.SetPositionAndRotation(hang + Vector3.down * (0.07f + n * NotchApart) - Vector3.Cross(along, Vector3.up) * 0.06f, Quaternion.LookRotation(Vector3.Cross(along, Vector3.up), Vector3.up));
                notch.transform.localScale = new Vector3(0.05f, 0.012f, 0.02f);
                var r = notch.GetComponent<MeshRenderer>();
                if (cutLook != null) r.material = new Material(cutLook) { color = new Color(0.12f, 0.08f, 0.05f), hideFlags = HideFlags.DontSave };
                drawn.Add(notch);
            }
        }
    }

    void OnDestroy()
    {
        foreach (var g in drawn) if (g != null) Destroy(g);
    }

    public static string Said()
    {
        var inv = CultureInfo.InvariantCulture;
        var parts = new List<string>();
        foreach (var p in All)
        {
            if (p == null) continue;
            var cut = new List<string>();
            foreach (var n in p.notches) cut.Add(n.Key + ":" + n.Value);
            parts.Add(string.Format(inv, "{0}{1} phase={2} knock={3} falling={4} players={5} holding={6} notches={7} winners={8} heard={9}", p.name, p.race ? " (race)" : "", p.Phase, p.Knock, p.FallingKnock, string.Join(",", p.players), string.Join(",", p.holding), string.Join(",", cut), string.Join(",", p.winners), p.Heard));
        }
        return string.Join(" | ", parts);
    }
}
