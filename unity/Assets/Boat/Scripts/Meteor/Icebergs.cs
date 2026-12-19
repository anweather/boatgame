using System.Collections.Generic;
using UnityEngine;

// The iceberg charm's bergs in play (X25, docs/design/spells/iceberg.md): made the first time one is cast (Here). A cast (Cast) is refused where the berg's waterline grown by clearOf meets a boat or a swimmer, or where any of it is on land (Refusal, which the charm's grey outline shows first). Alone it rises at once; playing together (D19) the cast goes to every peer and the keeper (the host, the domain's wave master today) checks it and sends it again risen (Risen) or refused, and every peer then raises the same berg from the cast (Iceberg.Of). Its drift is the keeper's wind at it, a leg every LegEvery seconds of the world's clock sent to every peer (Leg: the wind in from, the berg's cast tick as the id), so every peer has it in the same place at the same tick. While afloat each berg is on the sea's list of dangers (SeaDangers, R46: where it drifts, half its length round it, until it is gone), so a hurried passage slows for it. It rises over riseSeconds with the bulge, a blue-white glow and a groan, and sends the meteor's ring out as it stands up (ringHeight, ringLength); it cracks from cracksFrom, calves at lastsSeconds into its pieces, each sending a smaller ring (calveHeight) as it falls, and they sink; more than most at once calves the oldest. A boat striking it (IcebergBody's collision, on the keeper who runs the boats) is holed as on rock: Bilge.HoledBy of her closing speed (toward the berg's middle from the contact), laid on her patches as broken ones nearest the contact (Iceberg.BrokenPatches against one broken patch's leak) where she has patches, which then leak by themselves as the sea stands over them (PatchesShown, BoatFire.Leak, B373), and where she has none let in as a fight's holes are (Bilge.Fought, capped so a crew bailing keeps her up); faster than the hull holds she stops dead and comes off it at bounce of her closing speed. Each peer's own player standing on a deck that loses throwsDownOver of its speed in ThrownWithin seconds near a berg is thrown down. ICEBERG lines in the log.
public class Icebergs : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static Icebergs Instance { get; private set; }

    public const int Risen = 0, Refused = 1, Leg = 2;
    public const float LegEvery = 60f, ThrownWithin = 0.5f, ThrownNear = 30f, ThrownFor = 4f, StruckAgainAfter = 1f, GroanPitch = 0.35f;

    public readonly List<IcebergBody> Bergs = new();
    public readonly List<string> StrikeLines = new();
    public int Heards { get; private set; }
    public int Raised { get; private set; }
    public int Refusals { get; private set; }
    public int Thrown { get; private set; }
    public string LastRefusal { get; private set; } = "";
    public IcebergBody Last { get; private set; }
    public StruckLine LastStrike { get; private set; }

    public readonly struct StruckLine
    {
        public readonly string Boat;
        public readonly float Closing, Litres, After;
        public readonly int Broken;
        public readonly Vector3 At;

        public StruckLine(string boat, float closing, float litres, int broken, Vector3 at, float after)
        {
            Boat = boat;
            Closing = closing;
            Litres = litres;
            Broken = broken;
            At = at;
            After = after;
        }
    }

    readonly Dictionary<IcebergBody, (bool risen, int calved, GameObject glow)> shown = new();
    readonly Dictionary<Boat, float> struckAt = new();
    readonly Queue<(float time, float speed)> deck = new();
    Component deckOf;
    readonly Queue<(float time, Vector3 at)> deckWas = new();
    public const float CopySpeedOver = 0.2f;
    float nextLeg, thrownAt = -100f;

    public static Icebergs Here
    {
        get
        {
            if (Instance != null) return Instance;
            if (!Application.isPlaying) throw new System.InvalidOperationException("icebergs are cast in Play mode only");
            return new GameObject("Icebergs").AddComponent<Icebergs>();
        }
    }

    static StrikeRules Rules => Meteors.Here.Play.Rules;

    static int Tps => Meteors.Here.Play.Spell.TicksPerSecond;

    public static double TickNow => GameClock.World * Tps;

    static long WholeTick => Meteors.Here.Play.TickAt(GameClock.World);

    public static double Depth(double x, double z)
    {
        var islands = Islands.Instance;
        if (islands == null) return 1000.0;
        float level = SeaInScene.Handed.Level;
        return level - islands.HeightAt(new Vector2((float)x, (float)z));
    }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        foreach (var b in Bergs)
        {
            if (b == null) continue;
            SeaDangers.Remove(b.Plan);
            Destroy(b.gameObject);
        }
    }

    public static Iceberg Planned(Vector3 from, Vector3 aim) => Iceberg.Of(new MeteorCast(from.x, from.z, aim.x, aim.z, 0), Rules, Tps);

    public static string Refusal(Iceberg plan)
    {
        if (plan.OnLand((x, z) => MeteorTargets.OverLand(x, z, out _))) return "on land";
        var near = new List<(double x, double z)>();
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || !b.isActiveAndEnabled || b.Stowed) continue;
            var along = b.transform.forward;
            along.y = 0f;
            along = along.sqrMagnitude > 1e-6f ? along.normalized * b.design.length * 0.5f : Vector3.zero;
            foreach (var p in new[] { b.transform.position - along, b.transform.position, b.transform.position + along })
                if (plan.Covers(p.x, p.z, plan.X, plan.Z, plan.ClearOf)) return $"within {plan.ClearOf:0} m of {b.name}";
        }
        foreach (var o in Crews.Shared)
            if (Crews.Alive(o) && o.IsSpawned && o.InWater) near.Add((o.Eyes.x, o.Eyes.z));
        var here = Crews.Here;
        if (here != null && here.Swimming) near.Add((here.transform.position.x, here.transform.position.z));
        return plan.ClearOfAll(near, plan.X, plan.Z) ? null : $"within {plan.ClearOf:0} m of a swimmer";
    }

    public bool Cast(Vector3 from, Vector3 aim)
    {
        long tick = WholeTick;
        var cast = new MeteorCast(from.x, from.z, aim.x, aim.z, tick);
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Iceberg, from, aim, tick, Meteors.CastSent, 0);
            Debug.Log($"ICEBERG cast at tick {tick} from ({from.x:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}): sent to every peer");
            return true;
        }
        return Raise(cast, true) != null;
    }

    public static void Heard(Vector3 from, Vector3 aim, long tick, int on, ulong id)
    {
        if (!Application.isPlaying) return;
        var here = Here;
        here.Heards++;
        var cast = new MeteorCast(from.x, from.z, aim.x, aim.z, tick);
        if (on == Meteors.CastSent)
        {
            if (!Shared.Keeper) return;
            var berg = here.Raise(cast, true);
            Shared.Send.Charm((int)CharmKind.Iceberg, from, aim, tick, berg != null ? Risen : Refused, 0);
            if (berg != null) here.SendLeg(berg, tick);
            return;
        }
        if (Shared.Keeper) return;
        if (on == Risen) here.Raise(cast, false);
        else if (on == Refused) Debug.Log($"ICEBERG heard from the keeper: the cast at tick {tick} at ({aim.x:0.0}, {aim.z:0.0}) is refused");
        else if (on == Leg)
        {
            var berg = here.Find((long)id, aim);
            if (berg == null) return;
            berg.Plan.Blow(tick, from.x, from.z);
            Debug.Log($"ICEBERG heard a leg from the keeper: from tick {tick} the wind ({from.x:0.000}, {from.z:0.000}) at the berg of tick {id}");
        }
    }

    public static string Afloat()
    {
        if (Instance == null) return "";
        double tick = TickNow;
        var lines = new List<string>();
        foreach (var b in Instance.Bergs)
            if (b != null && !b.Plan.Gone(tick)) lines.Add(b.Plan.Afloat());
        return string.Join("\n", lines);
    }

    public static int TakeAfloat(string text)
    {
        if (string.IsNullOrEmpty(text) || !Application.isPlaying) return 0;
        var here = Here;
        int raised = 0;
        foreach (var line in text.Split('\n'))
        {
            if (line.Trim().Length == 0) continue;
            var cast = Iceberg.CastOf(line);
            var aim = new Vector3((float)cast.AimX, 0f, (float)cast.AimZ);
            var berg = here.Find(cast.Tick, aim);
            if (berg == null)
            {
                berg = here.Raise(cast, false);
                raised++;
            }
            int blown = berg.Plan.Take(line);
            Debug.Log($"ICEBERG afloat heard on joining: the berg of tick {cast.Tick} at ({berg.Plan.X:0.0}, {berg.Plan.Z:0.0}), {blown} legs taken, {berg.Plan.Legs} held, calving at tick {berg.Plan.CalvesAt}");
        }
        return raised;
    }

    IcebergBody Find(long castTick, Vector3 aim)
    {
        foreach (var b in Bergs)
            if (b != null && b.Plan.Cast.Tick == castTick && (float)b.Plan.Cast.AimX == aim.x && (float)b.Plan.Cast.AimZ == aim.z) return b;
        return null;
    }

    IcebergBody Raise(MeteorCast cast, bool check)
    {
        using var cost = Cost.Of("Icebergs.Raise");
        var plan = Planned(cast);
        if (check)
        {
            string why = RefusalCosted(plan);
            if (why != null)
            {
                Refusals++;
                LastRefusal = why;
                Debug.Log($"ICEBERG refused at tick {cast.Tick} at ({plan.X:0.0}, {plan.Z:0.0}): {why}");
                return null;
            }
        }
        Bergs.RemoveAll(b => b == null);
        var live = Bergs.FindAll(b => !b.Plan.Calved(cast.Tick));
        if (live.Count >= (int)Rules.IcebergMost && live[0].Plan.CalveAt(cast.Tick)) Debug.Log($"ICEBERG the oldest, of tick {live[0].Plan.Cast.Tick}, calves at tick {cast.Tick}: {Rules.IcebergMost:0} at once at most");
        var wind = theSea.Here ? theSea.Weather.Wind : Vector3.zero;
        IcebergBody berg;
        using (Cost.Of("IcebergBody.Make"))
            berg = IcebergBody.Make(plan, Rules, new Vector2(wind.x, wind.z));
        berg.transform.SetParent(transform, true);
        Bergs.Add(berg);
        Last = berg;
        Raised++;
        if (!Shared.Together)
            using (Cost.Of("Icebergs.Blow"))
                Blow(berg, cast.Tick);
        shown[berg] = (false, 0, null);
        unlit.Add(berg);
        using var said = Cost.Of("Icebergs.Said");
        Debug.Log($"ICEBERG raised at tick {cast.Tick} at ({plan.X:0.0}, {plan.Z:0.0}){(plan.Short ? ", short" : "")}: its long way ({plan.WayX:0.000}, {plan.WayZ:0.000}), {plan.Lumps.Length} lumps, {plan.Length:0} by {plan.Width:0} m, {plan.Top:0} m over the sea and {plan.Keel:0} m under, its spur on the {(plan.Spur > 0 ? "right" : "left")}; risen at tick {plan.RisenAt}, cracking from {plan.CracksAt}, calving at {plan.CalvesAt}");
        return berg;
    }

    void Blow(IcebergBody berg, long tick)
    {
        var wind = theSea.Here ? theSea.Weather.Wind : Vector3.zero;
        double wx = System.Math.Round(wind.x * 1000.0) / 1000.0, wz = System.Math.Round(wind.z * 1000.0) / 1000.0;
        if (berg.Plan.Blow(tick, wx, wz)) Debug.Log($"ICEBERG leg from tick {tick}: the wind ({wx:0.000}, {wz:0.000}) at the berg of tick {berg.Plan.Cast.Tick}, drifting {new Vector2((float)wx, (float)wz).magnitude * berg.Plan.DriftShare:0.000} m/s");
    }

    void SendLeg(IcebergBody berg, long tick)
    {
        Blow(berg, tick);
        var wind = theSea.Here ? theSea.Weather.Wind : Vector3.zero;
        float wx = (float)(System.Math.Round(wind.x * 1000.0) / 1000.0), wz = (float)(System.Math.Round(wind.z * 1000.0) / 1000.0);
        Shared.Send.Charm((int)CharmKind.Iceberg, new Vector3(wx, 0f, wz), new Vector3((float)berg.Plan.Cast.AimX, 0f, (float)berg.Plan.Cast.AimZ), tick, Leg, (ulong)berg.Plan.Cast.Tick);
    }

    void Update()
    {
        using var cost = Cost.Of("Icebergs.Update");
        Splashes();
        Bergs.RemoveAll(b => b == null);
        if (Bergs.Count == 0) return;
        double tick = TickNow;
        bool legs = GameClock.Reached(nextLeg) && Shared.Keeper;
        if (legs) nextLeg = GameClock.Next(LegEvery);
        for (int i = Bergs.Count - 1; i >= 0; i--)
        {
            var berg = Bergs[i];
            var plan = berg.Plan;
            if (legs && !plan.Calved(tick))
            {
                if (Shared.Together) SendLeg(berg, WholeTick);
                else Blow(berg, WholeTick);
            }
            if (unlit.Contains(berg) && berg.Steps > 0) Light(berg);
            using (Cost.Of("Icebergs.Show"))
                Show(berg, tick);
            if (!plan.Gone(tick))
            {
                SeaDangers.Put(plan, new SeaDangers.Danger(SeaDangers.Kind.Ice, new Vector2(berg.Place.x, berg.Place.z), (float)plan.DangerReach, plan.GoneSeconds));
                continue;
            }
            SeaDangers.Remove(plan);
            Debug.Log($"ICEBERG of tick {plan.Cast.Tick} gone at tick {(long)tick}: its pieces sunk and melted");
            if (shown.TryGetValue(berg, out var s) && s.glow != null) Destroy(s.glow);
            shown.Remove(berg);
            unlit.Remove(berg);
            Destroy(berg.gameObject);
            Bergs.RemoveAt(i);
        }
        using (Cost.Of("Icebergs.WatchDeck"))
            WatchDeck();
    }

    readonly List<IcebergBody> unlit = new();
    readonly List<Vector3> splashes = new();

    void Splashes()
    {
        if (splashes.Count == 0) return;
        using var cost = Cost.Of("Icebergs.Splashes");
        foreach (var at in splashes) MeteorLooks.Splash(new Vector3(at.x, IcebergBody.SeaAt(at.x, at.z), at.z), 6f, 7f, 2.5f);
        splashes.Clear();
    }

    void Light(IcebergBody berg)
    {
        using var cost = Cost.Of("Icebergs.Light");
        unlit.Remove(berg);
        var plan = berg.Plan;
        var glow = MeteorLooks.Glow(true);
        glow.transform.position = new Vector3((float)plan.X, IcebergBody.SeaAt((float)plan.X, (float)plan.Z) + 0.3f, (float)plan.Z);
        var s = shown.TryGetValue(berg, out var was) ? was : (false, 0, null);
        if (s.risen) Destroy(glow);
        else s.glow = glow;
        shown[berg] = s;
        Groan(glow.transform.position);
    }

    void Show(IcebergBody berg, double tick)
    {
        var plan = berg.Plan;
        if (!shown.TryGetValue(berg, out var s)) s = (false, 0, null);
        if (!s.risen && plan.Risen(tick))
        {
            s.risen = true;
            if (s.glow != null) Destroy(s.glow);
            s.glow = null;
            var at = berg.Place;
            Ring(at.x, at.z, plan.RisenAt, Rules.IcebergRingHeight, plan.Width * 0.5);
            foreach (var (x, z) in plan.Outline(at.x, at.z, 2.0, 10)) splashes.Add(new Vector3((float)x, 0f, (float)z));
            using var said = Cost.Of("Icebergs.RisenSaid");
            var drawn = berg.Drawn();
            Debug.Log($"ICEBERG of tick {plan.Cast.Tick} risen at tick {plan.RisenAt} at ({at.x:0.0}, {at.z:0.0}): its ring {Rules.IcebergRingHeight:0.0} m high, {Rules.IcebergRingLength:0} m long; drawn {drawn.size.x:0.0} by {drawn.size.z:0.0} m in the world's axes, its top {drawn.max.y - IcebergBody.SeaAt(at.x, at.z):0.0} m over the sea");
        }
        if (s.calved == 0 && plan.Cracking(tick))
        {
            s.calved = -1;
            Groan(berg.Place);
            Debug.Log($"ICEBERG of tick {plan.Cast.Tick} cracking at tick {(long)tick}: it groans, cracks down its faces");
        }
        int pieces = (int)Rules.IcebergPieces;
        while (s.calved >= -1 && s.calved < pieces && plan.Calved(tick) && tick >= plan.CalvesAt + System.Math.Max(0, s.calved) * 2 * Tps)
        {
            int p = System.Math.Max(0, s.calved);
            var at = berg.Place;
            var (ox, oz) = plan.Local(plan.Length * (p - (pieces - 1) * 0.5) / pieces, 0.0);
            Ring(at.x + ox, at.z + oz, plan.CalvesAt + p * 2 * Tps, Rules.IcebergCalveHeight, plan.Width * 0.3);
            MeteorLooks.Splash(new Vector3(at.x + (float)ox, at.y, at.z + (float)oz), 10f, 12f, 3f);
            if (p == 0) Groan(at);
            Debug.Log($"ICEBERG of tick {plan.Cast.Tick} calving: piece {p + 1} of {pieces} falls at tick {(long)tick}, a ring {Rules.IcebergCalveHeight:0.0} m high");
            s.calved = p + 1;
        }
        shown[berg] = s;
    }

    public const string GroanSound = "Gong";

    static void Groan(Vector3 at)
    {
        using var cost = Cost.Of("Icebergs.Groan");
        Sounds.Once(GroanSound, at, 0.7f, GroanPitch, 20f, 1500f);
    }

    static Iceberg Planned(MeteorCast cast)
    {
        using var cost = Cost.Of("Icebergs.Plan");
        return Iceberg.Of(cast, Rules, Tps);
    }

    static string RefusalCosted(Iceberg plan)
    {
        using var cost = Cost.Of("Icebergs.Refusal");
        return Refusal(plan);
    }

    public static void Ready()
    {
        Sounds.Ready(GroanSound);
        if (!Application.isPlaying) return;
        _ = EqualityComparer<IcebergBody>.Default;
        Here.WatchDeck();
        IcebergShape.Materials(false);
        IcebergShape.Materials(true);
    }

    void Ring(double x, double z, long tick, double height, double radius)
    {
        var r = Rules;
        var group = new WaveGroup(x, z, tick, Tps, height, r.IcebergRingLength, radius, r.WaveRingLengths, r.WaveFadeSeconds, r.WaveEndsBelow);
        SeaHeightSources.Add(new RingInSea(new RingRise(group), r.WaveShallowShare));
    }

    public static bool StruckSince(Boat boat, float since) => Instance != null && Instance.struckAt.TryGetValue(boat, out float at) && at >= since;

    public static void Struck(IcebergBody berg, Collision hit)
    {
        if (Instance == null || hit.rigidbody == null || hit.contactCount == 0) return;
        var boat = hit.rigidbody.GetComponent<Boat>();
        if (boat == null || boat.remote) return;
        var here = Instance;
        if (here.struckAt.TryGetValue(boat, out float last) && GameClock.Time - last < StruckAgainAfter) return;
        here.struckAt[boat] = GameClock.Time;
        var contact = hit.GetContact(0);
        var normal = contact.normal;
        normal.y = 0f;
        var going = hit.relativeVelocity;
        going.y = 0f;
        var toward = berg.Place - contact.point;
        toward.y = 0f;
        float closing = toward.sqrMagnitude > 0.01f ? Mathf.Abs(Vector3.Dot(going, toward.normalized)) : going.magnitude;
        if (boat.Body != null && closing > Bilge.HullHolds)
        {
            var away = normal.sqrMagnitude > 0.01f ? normal.normalized : going.normalized;
            var off = boat.transform.position - contact.point;
            off.y = 0f;
            if (Vector3.Dot(away, off) < 0f) away = -away;
            var v = boat.Body.linearVelocity;
            float along = v.x * away.x + v.z * away.z;
            boat.Body.AddForce(away * ((float)Rules.IcebergBounce * closing - along), ForceMode.VelocityChange);
        }
        if (Shared.Keeper) Harmed(boat, berg, closing, contact.point);
        else if (boat.Sharing.Shared is { IsSpawned: true } runner) runner.TellIcebergStruck(contact.point, closing);
    }

    public static void HeardStruck(Boat boat, Vector3 at, float closing)
    {
        if (Instance == null || boat == null) return;
        IcebergBody nearest = null;
        float best = float.MaxValue;
        foreach (var b in Instance.Bergs)
        {
            if (b == null) continue;
            float d = (b.Place - at).sqrMagnitude;
            if (d < best) { best = d; nearest = b; }
        }
        if (nearest != null) Harmed(boat, nearest, closing, at);
    }

    static void Harmed(Boat boat, IcebergBody berg, float closing, Vector3 at)
    {
        float litres = Bilge.HoledBy(closing);
        int broken = 0;
        var shownPatches = boat.GetComponent<PatchesShown>();
        if (litres > 0f && shownPatches != null && shownPatches.Set != null)
            broken = Break(shownPatches.Set, boat.transform.InverseTransformPoint(at), Iceberg.BrokenPatches(litres, Bilge.HoledBy(BoatFire.HoleIsABlowOf)));
        if (litres > 0f && boat.Bilge != null && (shownPatches == null || shownPatches.Set == null)) boat.Bilge.Fought(litres);
        berg.Strikes++;
        float beam = boat.design.beam;
        if (Shared.Together) Shared.Send.IcebergKnock(at, closing, beam);
        else Knocked(at, closing, beam);
        Instance.StartCoroutine(Instance.After(boat, berg, closing, litres, broken, at));
    }

    public static void Knocked(Vector3 at, float closing, float beam)
    {
        Wake.Splash(at, 1.5f + beam * 0.4f, 0.2f);
        Sounds.Once("Peg: knock", at, 0.4f + 0.6f * Mathf.Clamp01(closing / 4f), 0.45f, 4f, 200f);
        Debug.Log($"ICEBERG knock heard at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}), the hull closing at {closing:0.00} m/s");
    }

    System.Collections.IEnumerator After(Boat boat, IcebergBody berg, float closing, float litres, int broken, Vector3 at)
    {
        float until = GameClock.Time + 1.2f, after = 0f;
        while (GameClock.Time < until)
        {
            yield return null;
            if (boat == null || boat.Body == null) yield break;
            var v = boat.Body.linearVelocity;
            var away = new Vector3(boat.transform.position.x - berg.Place.x, 0f, boat.transform.position.z - berg.Place.z).normalized;
            after = Mathf.Max(after, Vector3.Dot(new Vector3(v.x, 0f, v.z), away));
        }
        LastStrike = new StruckLine(boat.name, closing, litres, broken, at, after);
        string line = $"ICEBERG struck by {boat.name} at {closing * 1.944f:0.0} knots ({closing:0.00} m/s) at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}): {litres:0.00} L/s, {broken} patches broken, her holes now leaking {Leaking(boat):0.00} L/s; she comes off it at {after:0.00} m/s";
        StrikeLines.Add(line);
        Debug.Log(line);
    }

    public static float Leaking(Boat boat)
    {
        if (boat == null || boat.Bilge == null) return 0f;
        var shown = boat.GetComponent<PatchesShown>();
        return boat.Bilge.fought + (shown != null ? shown.LeakLitres : 0f);
    }

    static int Break(Patches set, Vector3 local, int count)
    {
        if (count <= 0) return 0;
        var near = new List<(float d, int i)>();
        foreach (var skin in set.Skins)
        {
            if (BoatPatches.RoleOf(skin).part != BoatPatches.Part.Hull) continue;
            for (int i = skin.first; i < skin.End; i++)
                if (!set.Broken(i)) near.Add(((set.PlaceOf(i) - local).sqrMagnitude, i));
        }
        near.Sort((a, b) => a.d.CompareTo(b.d));
        int n = 0;
        for (int k = 0; k < near.Count && n < count; k++)
            if (set.Break(near[k].i)) n++;
        return n;
    }

    void WatchDeck()
    {
        var me = LandCrew.Mine;
        var on = me != null ? me.Deck : null;
        var boat = on != null ? on.GetComponentInParent<Boat>() : null;
        if (boat == null || boat.Body == null || me.Swimming)
        {
            deck.Clear();
            deckWas.Clear();
            deckOf = null;
            return;
        }
        float now = GameClock.Time;
        if (deckOf != boat)
        {
            deck.Clear();
            deckWas.Clear();
        }
        deckOf = boat;
        float speed;
        if (!boat.remote)
        {
            var v = boat.Body.linearVelocity;
            speed = new Vector2(v.x, v.z).magnitude;
        }
        else
        {
            var at = boat.transform.position;
            deckWas.Enqueue((now, at));
            while (deckWas.Count > 1 && now - deckWas.Peek().time > CopySpeedOver) deckWas.Dequeue();
            var (then, was) = deckWas.Peek();
            if (now - then < CopySpeedOver * 0.5f) return;
            speed = new Vector2(at.x - was.x, at.z - was.z).magnitude / (now - then);
        }
        deck.Enqueue((now, speed));
        while (deck.Count > 0 && now - deck.Peek().time > ThrownWithin) deck.Dequeue();
        float most = 0f;
        foreach (var (_, s) in deck) most = Mathf.Max(most, s);
        if (now - thrownAt < ThrownFor || !Iceberg.ThrowsDown(most - speed, Rules) || !NearABerg(boat.transform.position)) return;
        thrownAt = now;
        Thrown++;
        me.Shock.Knock(ThrownFor);
        Debug.Log($"ICEBERG thrown down on {boat.name}: her deck lost {most - speed:0.00} m/s in {ThrownWithin:0.0} s against the berg");
    }

    bool NearABerg(Vector3 at)
    {
        foreach (var b in Bergs)
            if (b != null && !b.PiecesFell && b.Plan.Covers(at.x, at.z, b.Place.x, b.Place.z, ThrownNear)) return true;
        return false;
    }
}
