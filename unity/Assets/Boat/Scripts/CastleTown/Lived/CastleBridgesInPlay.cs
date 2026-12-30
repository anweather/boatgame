using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The castle town's drawbridges in the sailing world (#1824): what they do the rule says (CastleBridges). One looks at the windlass's bars inside a gate and holds them with the hands; while they are held they turn, the leaf rises or comes down on its chains, and let go it stays. The machine that keeps the world decides and tells the others; a hand counts as nothing while somebody of the crew or of the town stands on the leaf, asked where the hand is, for only there the town stands. The state is in the save (Shared.Bridges). The leaf is solid as it lies or stands.
public sealed class CastleBridgesInPlay : MonoBehaviour
{
    public const float LooksAtIt = 0.8f, Reaches = 1.9f, HoldsFor = 600f, TellsMoving = 0.12f, TellsRest = 5f, SaysEvery = 0.5f, ClicksEvery = 0.05f, LeafThick = 0.22f, LeafHalf = 2.15f;

    sealed class Gate
    {
        public CastleTownInWorld.Moves leaf, crank;
        public readonly List<CastleTownInWorld.Moves> chains = new();
        public CastleAlive.Span span;
        public Vector3 bars;
        public float level, shown = -1f, clicked;
        public bool moved;
    }

    readonly Dictionary<int, (int gate, int hands, double at)> asked = new();
    CastleBridges rule;
    Gate[] gates;
    Transform laidOn;
    int[] hands;
    int mine = -1, held, saidGate = -1, saidHands;
    float nextTell, nextSay;
    bool pointed;
    string arrived;

    public int Version => rule?.Version ?? 0;

    public ICastleStands town;
    public CastlePeople people;

    static ILandCrew Me => Crews.Here as ILandCrew;

    void Awake()
    {
        rule = new CastleBridges(CastleHanded.Current.Gates);
        hands = new int[rule.all.Length];
        Shared.Bridges.text = () => rule.Text(false);
        Shared.Bridges.told = text => arrived = text;
        Shared.Bridges.asked = (who, gate, many) => asked[who] = (gate, Mathf.Clamp(many, 0, 2), GameClock.RealSeconds);
    }

    void OnDestroy()
    {
        Shared.Bridges.text = null;
        (Shared.Bridges.told, Shared.Bridges.asked) = (null, null);
        LetsGo(Me);
    }

    public IReadOnlyList<CastleAlive.Shut> ShutToday(double world, float seconds)
    {
        var all = new List<CastleAlive.Shut>();
        foreach (var s in rule.Shuts())
        {
            float to = double.IsPositiveInfinity(s.to) ? float.PositiveInfinity : seconds + (float)(s.to - world);
            if (to > 0f) all.Add(new CastleAlive.Shut(s.gate, seconds + (float)(s.from - world), Mathf.Min(to, 1e6f)));
        }
        return all;
    }

    void Update()
    {
        using var cost = Cost.Of("CastleBridgesInPlay.Update");
        if (Shared.Keeper && Shared.Bridges.loaded != null)
        {
            if (!rule.Hears(Shared.Bridges.loaded)) Debug.LogError("CASTLE the saved bridges would not be read: they lie down");
            Shared.Bridges.loaded = null;
        }
        Laid();
        Hand(Me);
        if (Shared.Crew)
        {
            if (arrived != null && !rule.Hears(arrived)) Debug.LogError("CASTLE what the host told of the bridges would not be heard");
            rule.Follows(GameClock.Step);
        }
        else Decides();
        arrived = null;
        Stand();
    }

    void Laid()
    {
        var root = town != null ? town.Root : null;
        if (root == laidOn) return;
        laidOn = root;
        gates = null;
        if (root == null) return;
        var plan = town.Isle.Plan;
        var spans = CastleGates.Spans(plan);
        gates = new Gate[rule.all.Length];
        for (int g = 0; g < gates.Length; g++) gates[g] = new Gate { span = spans[g], bars = plan.gates[g].windlass };
        foreach (var m in town.Moving)
        {
            if (m.of.gate < 0 || m.of.gate >= gates.Length) continue;
            var g = gates[m.of.gate];
            if (m.of.part == CastlePart.Chain) g.chains.Add(m);
            else if (m.of.part == CastlePart.Crank) g.crank = m;
            else if (m.of.part == CastlePart.Leaf) Solid(g, m);
        }
    }

    static void Solid(Gate g, CastleTownInWorld.Moves leaf)
    {
        g.leaf = leaf;
        var t = leaf.of;
        Vector3 along = t.other - t.at;
        g.level = (t.at.y + t.other.y) * 0.5f;
        var on = new GameObject("The leaf, solid").transform;
        on.SetParent(leaf.on, false);
        on.localRotation = Quaternion.LookRotation(along, Vector3.Cross(along, t.axis));
        leaf.on.gameObject.AddComponent<Rigidbody>().isKinematic = true;
        var box = on.gameObject.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, -LeafThick * 0.5f, along.magnitude * 0.5f);
        box.size = new Vector3(LeafHalf * 2f, LeafThick, along.magnitude);
    }

    static bool Afoot(ILandCrew s) => s != null && !s.Aboard && !s.Swimming && !s.Diving && !s.Hanging;

    void LetsGo(ILandCrew s)
    {
        if (!pointed || s == null) return;
        s.LooseAt = null;
        pointed = false;
    }

    void Hand(ILandCrew s)
    {
        LetsGo(s);
        int was = held, before = mine;
        held = 0;
        var eye = Camera.main;
        if (gates != null && Afoot(s) && eye != null && s.HandsEmpty)
        {
            mine = At(eye.transform, was > 0 ? mine : -1);
            if (mine >= 0 && s.LooseAt == null)
            {
                s.LooseAt = Grip(gates[mine]);
                pointed = true;
                held = (s.Down(0) ? 1 : 0) + (s.Down(1) ? 1 : 0);
            }
        }
        else mine = -1;
        if (s != null && gates != null && held > was && mine >= 0) s.Touch(gates[mine].crank.on, gates[mine].crank.on.InverseTransformPoint(Grip(gates[mine])), HoldsFor);
        if (s != null && gates != null && was > 0 && held == 0 && before >= 0) s.Touch(gates[before].crank.on, Vector3.zero, 0f);
        if (!Shared.Crew) return;
        int counts = held > 0 && !Somebody(mine) ? held : 0;
        if (mine == saidGate && counts == saidHands && !(counts > 0 && GameClock.Reached(nextSay))) return;
        (saidGate, saidHands, nextSay) = (mine, counts, GameClock.Next(SaysEvery));
        Shared.Send.BridgeHand(mine, counts);
    }

    Vector3 Grip(Gate g) => laidOn.TransformPoint(g.bars);

    int At(Transform eye, int kept)
    {
        for (int g = 0; g < gates.Length; g++)
        {
            if (gates[g].crank == null) continue;
            var to = Grip(gates[g]) - eye.position;
            if (to.magnitude < Reaches + (g == kept ? 0.5f : 0f) && (g == kept || Vector3.Dot(eye.forward, to.normalized) > LooksAtIt)) return g;
        }
        return -1;
    }

    bool Somebody(int gate)
    {
        if (gates == null || gate < 0) return false;
        var g = gates[gate];
        bool On(Vector3 feet) => CastleGates.On(g.span, g.level, laidOn.InverseTransformPoint(feet));
        var s = Me;
        if (Afoot(s) && On(s.transform.position)) return true;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && !c.InWater && On(c.Feet)) return true;
        return rule.Down(gate) && people != null && people.Alive != null && people.Alive.On(gate, people.Seconds);
    }

    void Decides()
    {
        System.Array.Clear(hands, 0, hands.Length);
        if (mine >= 0) hands[mine] += held;
        double now = GameClock.RealSeconds;
        foreach (var (gate, many, at) in asked.Values)
            if (gate >= 0 && gate < hands.Length && now - at < SaysEvery * 4f) hands[gate] += many;
        int version = rule.Version;
        rule.Step(GameClock.World, GameClock.Step, hands, Somebody);
        if (!Shared.Together || version == rule.Version && !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(rule.Busy ? TellsMoving : TellsRest);
        Shared.Send.BridgesText(rule.Text());
    }

    void Stand()
    {
        if (gates == null) return;
        for (int k = 0; k < gates.Length; k++)
        {
            var g = gates[k];
            float down = rule.all[k].down;
            if (rule.all[k].turning != g.moved) Turned(g, k);
            if (g.leaf == null || down == g.shown) continue;
            g.shown = down;
            CastleTownInWorld.Pose(g.leaf, CastlePosed.Leaf(g.leaf.of, down));
            CastleTownInWorld.Pose(g.crank, CastlePosed.Crank(g.crank.of, down));
            foreach (var c in g.chains) CastleTownInWorld.Pose(c, CastlePosed.Chain(c.of, g.leaf.of, down));
            if (Mathf.Abs(down - g.clicked) < ClicksEvery) continue;
            g.clicked = down;
            Sounds.Once("Peg: knock", Grip(g), 0.5f, 0.75f, 2f, 50f);
        }
    }

    void Turned(Gate g, int k)
    {
        g.moved = rule.all[k].turning;
        var b = rule.all[k];
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "CASTLE bridge {0}: {1}, {2:0.00} down{3}", k, b.turning ? b.draws ? "drawn up" : "let down" : "at rest", b.down, b.blocked ? ", somebody stands on it" : ""));
        if (!g.moved && b.down is >= 1f or <= 0f) Sounds.Once("Door: bar", laidOn.TransformPoint(g.leaf.of.at), 1f, 0.6f, 6f, 160f);
    }
}
