using System.Collections.Generic;
using UnityEngine;

// The lightning charm's bolts in play (X24, docs/design/spells/lightning.md): made the first time one is cast (Here). A cast (Cast) gathers for the rules' gatherTicks on every peer that hears it: a small black cloud with its hum over the aim, and the glow on what it would take now (St Elmo's fire on a masthead, a blue shimmer on the water: its warning, D24). At its strike tick the keeper (the host, the domain's wave master today, D19) resolves it against what stands there (LightningStrike.Resolve over LightningTargets) and sends what it struck (Shared.Send.Charm with the struck point as its from, the bolt's Code as landedOn and the struck boat's network id or the struck player's), and every peer draws the same bolt from the cloud to it, its flash and its thunder (Lightning.Call). On the water each peer judges its own player against the struck point: knocked down within knockDown, alone with no boat near washing up at once, jolted with both hands open out to jolt (Shocked), the view flashing white. On a mast its sail splits as the storm's bolt splits it (Sail.SplitMast), anyone on it over throwsDownOver above the deck is thrown down and anyone at its foot knocked down by the side flash, and on the keeper the bolt runs down the mast's patches (MastLightning.Hit): dry wood catches at the head, wet wood bursts, splinters and steam, and a soaked head is blown off; the patches' changes go out as theirs do (X17). A player struck standing is knocked down. A bolt another player cast knocks, jolts or washes up no player while the host keeps players from hurting players (PlayerHarm, B492): the cast carries its caster's id, and the masts, the patches and the sea are struck as ever. On land the cells' rows wait as the meteor's do (LIGHTNING lines say what they would be). A storm's strike down a mast (B511, StormStrike from MastLightningInPlay on the keeper) is shown and sent as a cast bolt's mast strike, its tick FromTheStorm: nobody cast it, so it spares no player. LIGHTNING lines in the log.
public class Lightnings : MonoBehaviour, IRemembersTime
{
    public static Lightnings Instance { get; private set; }

    public const float FlashFor = StormsInPlay.FlashFor;
    const float FlashComesWithin = 10f;
    public const long FromTheStorm = StormsInPlay.FromTheStorm;

    sealed class Gathering
    {
        public MeteorCast cast;
        public int by;
        public double x, z;
        public long strikesAt;
        public GameObject cloud, glow;
        public bool glowOnWater;
        public TallThing? target;
    }

    readonly List<Gathering> gathering = new();
    public readonly List<LightningBolt> Bolts = new();
    public LightningBolt LastBolt { get; private set; }
    public Vector3 LastFoot { get; private set; }
    public PatchFire.BoltMark LastMark { get; private set; }
    public string LastHarm { get; private set; } = "";
    public int Heards { get; private set; }
    public int Gathered { get; private set; }
    public int Gathers => gathering.Count;
    public TallThing? Showing => gathering.Count > 0 ? gathering[^1].target : null;
    float flashedAt = -100f;
    int castBy = PlayerHarm.NotHeard;

    public static Lightnings Here
    {
        get
        {
            if (Instance != null) return Instance;
            if (!Application.isPlaying) throw new System.InvalidOperationException("lightning is cast in Play mode only");
            return new GameObject("Lightnings").AddComponent<Lightnings>();
        }
    }

    static StrikeRules Rules => Meteors.Here.Play.Rules;

    static long TickNow => Meteors.Here.Play.TickAt(GameClock.World);

    static float TicksPerSecond => Meteors.Here.Play.Spell.TicksPerSecond;

    public float GatherSeconds => (float)Rules.LightningGatherTicks / TicksPerSecond;

    void Awake()
    {
        Instance = this;
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now)
    {
        for (int i = gathering.Count - 1; i >= 0; i--)
        {
            if (gathering[i].cloud != null) Destroy(gathering[i].cloud);
            Drop(i);
        }
    }

    public static void Ready()
    {
        MeteorLooks.ReadyHum();
        Sounds.Ready(Lightning.ThunderRumble);
        Sounds.Ready(Lightning.ThunderCrack);
        if (Application.isPlaying) _ = Here;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool Cast(Vector3 from, Vector3 aim)
    {
        long tick = TickNow;
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Lightning, from, aim, tick, Meteors.CastSent, (ulong)System.Math.Max(0, LightningTargets.MyId()));
            Debug.Log($"LIGHTNING cast at tick {tick} from ({from.x:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}): sent to every peer");
            return true;
        }
        Gather(new MeteorCast(from.x, from.z, aim.x, aim.z, tick), LightningTargets.MyId());
        return true;
    }

    public static void Heard(Vector3 from, Vector3 aim, long tick, int on, ulong id)
    {
        if (!Application.isPlaying) return;
        var here = Here;
        here.Heards++;
        if (on == Meteors.CastSent)
        {
            here.Gather(new MeteorCast(from.x, from.z, aim.x, aim.z, tick), (int)id);
            return;
        }
        if (Shared.Keeper) return;
        here.HeardStrike(from, aim, tick, on, id);
    }

    void Gather(MeteorCast cast, int by)
    {
        var (x, z, isShort) = LightningStrike.Aim(cast, Rules);
        var g = new Gathering { cast = cast, by = by, x = x, z = z, strikesAt = LightningStrike.StrikeTick(cast, Rules) };
        g.cloud = MeteorLooks.Cloud(new Vector3((float)x, LightningTargets.SeaUnder(new Vector3((float)x, 0f, (float)z)), (float)z), GatherSeconds);
        gathering.Add(g);
        Lightning.ComingWithin(GatherSeconds + FlashComesWithin);
        Gathered++;
        Debug.Log($"LIGHTNING gathering over ({x:0.0}, {z:0.0}){(isShort ? ", short" : "")} from tick {cast.Tick}: strikes at tick {g.strikesAt}");
    }

    void Update()
    {
        using var cost = Cost.Of("Lightnings.Update");
        if (gathering.Count == 0) return;
        long tick = TickNow;
        var targets = LightningTargets.Now();
        for (int i = gathering.Count - 1; i >= 0; i--)
        {
            var g = gathering[i];
            bool overLand = MeteorTargets.OverLand(g.x, g.z, out _);
            var bolt = LightningStrike.Resolve(g.cast, Rules, targets.Tall, overLand);
            Mark(g, bolt);
            if (tick < g.strikesAt) continue;
            if (!Shared.Keeper)
            {
                if (tick > g.strikesAt + 10 * (long)TicksPerSecond) Drop(i);
                continue;
            }
            Drop(i);
            var boat = bolt.On == BoltOn.Mast ? targets.BoatOf(bolt.Id) : null;
            var foot = FootOf(bolt, boat);
            Show(bolt, foot, boat, g.by);
            if (!Shared.Together) continue;
            ulong id = bolt.On == BoltOn.Mast && boat != null && boat.Sharing.Shared != null ? boat.Sharing.Shared.Id : bolt.On == BoltOn.Body ? (ulong)System.Math.Max(0, bolt.Id) : 0UL;
            Shared.Send.Charm((int)CharmKind.Lightning, foot, new Vector3((float)g.cast.AimX, 0f, (float)g.cast.AimZ), g.cast.Tick, bolt.Code, id);
        }
    }

    void Mark(Gathering g, LightningBolt bolt)
    {
        bool onWater = bolt.On == BoltOn.Water || bolt.On == BoltOn.Ground;
        if (g.glow != null && g.glowOnWater != onWater)
        {
            Destroy(g.glow);
            g.glow = null;
        }
        if (g.glow == null)
        {
            g.glow = MeteorLooks.Glow(onWater);
            g.glowOnWater = onWater;
        }
        var at = new Vector3((float)bolt.X, 0f, (float)bolt.Z);
        at.y = onWater ? (float)Meteors.GroundYAt(bolt.X, bolt.Z) + 0.2f : LightningTargets.SeaUnder(at) + (float)bolt.Top;
        g.glow.transform.position = at;
        g.target = bolt.On == BoltOn.Water || bolt.On == BoltOn.Ground ? null : new TallThing(bolt.On, bolt.Id, bolt.Part, bolt.X, bolt.Top, bolt.Z);
    }

    void Drop(int i)
    {
        var g = gathering[i];
        if (g.glow != null) Destroy(g.glow);
        gathering.RemoveAt(i);
    }

    static Vector3 FootOf(LightningBolt bolt, Boat boat)
    {
        if (boat != null) return LightningTargets.HeadOf(boat, bolt.Part);
        var at = new Vector3((float)bolt.X, 0f, (float)bolt.Z);
        if (bolt.On == BoltOn.Water || bolt.On == BoltOn.Ground) at.y = (float)Meteors.GroundYAt(bolt.X, bolt.Z);
        else at.y = LightningTargets.SeaUnder(at) + (float)bolt.Top;
        return at;
    }

    public void StormStrike(Boat boat, int mast)
    {
        var head = LightningTargets.HeadOf(boat, mast);
        var bolt = new LightningBolt { Cast = new MeteorCast(head.x, head.z, head.x, head.z, FromTheStorm), AimX = head.x, AimZ = head.z, On = BoltOn.Mast, Part = mast, Id = boat.GetInstanceID(), X = head.x, Z = head.z, Top = head.y - LightningTargets.SeaUnder(head), StrikesAt = TickNow };
        Debug.Log($"LIGHTNING from the storm down {boat.name}'s mast {mast} at ({head.x:0.0}, {head.y:0.0}, {head.z:0.0}){(Shared.Together ? ": sent to every peer" : "")}");
        Show(bolt, head, boat, PlayerHarm.NoPlayer);
        if (!Shared.Together || boat.Sharing.Shared == null) return;
        Shared.Send.Charm((int)CharmKind.Lightning, head, new Vector3(head.x, 0f, head.z), FromTheStorm, bolt.Code, boat.Sharing.Shared.Id);
    }

    void HeardStrike(Vector3 foot, Vector3 aim, long tick, int code, ulong id)
    {
        int by = tick == FromTheStorm ? PlayerHarm.NoPlayer : PlayerHarm.NotHeard;
        for (int i = gathering.Count - 1; i >= 0; i--)
            if (gathering[i].cast.Tick == tick && (float)gathering[i].cast.AimX == aim.x && (float)gathering[i].cast.AimZ == aim.z)
            {
                by = gathering[i].by;
                Drop(i);
            }
        var (on, part) = LightningBolt.OfCode(code);
        var boat = on == BoltOn.Mast ? LightningTargets.SharedBoat(id) : null;
        var bolt = new LightningBolt { Cast = new MeteorCast(foot.x, foot.z, aim.x, aim.z, tick), AimX = aim.x, AimZ = aim.z, On = on, Part = on == BoltOn.Mast ? part : -1, Id = on == BoltOn.Body ? (int)id : boat != null ? boat.GetInstanceID() : -1, X = foot.x, Z = foot.z, Top = foot.y - LightningTargets.SeaUnder(foot), StrikesAt = LightningStrike.StrikeTick(new MeteorCast(0, 0, 0, 0, tick), Rules) };
        Debug.Log($"LIGHTNING heard from the keeper: struck {on}{(on == BoltOn.Mast ? $" {part} of {(boat != null ? boat.name : "a boat not here")}" : "")} at ({foot.x:0.0}, {foot.y:0.0}, {foot.z:0.0}) tick {bolt.StrikesAt}");
        Show(bolt, boat != null ? LightningTargets.HeadOf(boat, part) : foot, boat, by);
    }

    void Show(LightningBolt bolt, Vector3 foot, Boat boat, int by)
    {
        castBy = by;
        LastBolt = bolt;
        LastFoot = foot;
        Bolts.Add(bolt);
        float sea = LightningTargets.SeaUnder(foot);
        var cloud = new Vector3((float)bolt.AimX, sea + MeteorLooks.CloudOver, (float)bolt.AimZ);
        Lightning.Call(foot, cloud, GameClock.World);
        LastHarm = "";
        switch (bolt.On)
        {
            case BoltOn.Water:
                MeteorLooks.Steam(foot, 2.5f, 6f);
                Wake.Splash(foot, 2f, 0.3f);
                InTheWater(foot);
                break;
            case BoltOn.Mast:
                OnTheMast(bolt, foot, boat);
                break;
            case BoltOn.Body:
                if (bolt.Id == LightningTargets.MyId()) Knock("struck standing");
                break;
            case BoltOn.Ground:
                MeteorLooks.Burst(foot, 1.5f);
                Debug.Log($"LIGHTNING on the cells at ({Mathf.FloorToInt(foot.x / 1.5f)}, {Mathf.FloorToInt(foot.z / 1.5f)}) tick {bolt.StrikesAt}: shocking-grasp held to full (lightning-flammable, lightning-fuse, lightning-conduct) waits for the chemistry cells in play");
                break;
        }
        float heard = Camera.main != null ? Vector3.Distance(Camera.main.transform.position, foot) : 0f;
        Debug.Log($"LIGHTNING struck {bolt.On}{(bolt.On == BoltOn.Mast ? $" {bolt.Part} of {(boat != null ? boat.name : "?")}" : bolt.On == BoltOn.Body ? $" player {bolt.Id}" : "")} at ({foot.x:0.00}, {foot.y:0.00}, {foot.z:0.00}), {bolt.Top:0.0} m over the sea, aimed at ({bolt.AimX:0.0}, {bolt.AimZ:0.0}), tick {bolt.StrikesAt}; thunder here in {LightningStrike.ThunderSeconds(heard):0.0} s ({heard:0} m){(LastHarm.Length > 0 ? "; " + LastHarm : "")}");
    }

    void InTheWater(Vector3 foot)
    {
        var me = LandCrew.Mine;
        if (me == null || !(me.Swimming || me.Hanging)) return;
        var at = me.transform.position;
        float distance = new Vector2(at.x - foot.x, at.z - foot.z).magnitude;
        var harm = LightningStrike.InWater(distance, Rules);
        if (harm == WaterHarm.KnockedDown)
        {
            if (!Knock($"in the water {distance:0.0} m off")) return;
            bool alone = WashUp.NearestBoat(at) > WashUp.BoatWithin;
            if (alone && WashUp.Instance != null && WashUp.Instance.Lose()) LastHarm += ", alone: washes up";
        }
        else if (harm == WaterHarm.Jolted) Jolt($"in the water {distance:0.0} m off");
        else LastHarm = $"in the water {distance:0.0} m off: not felt";
    }

    void OnTheMast(LightningBolt bolt, Vector3 head, Boat boat)
    {
        if (boat == null) return;
        int m = bolt.Part;
        var sail = boat.SailOf(m);
        sail?.SplitMast();
        RaftFires.Struck(boat);
        var d = boat.design;
        var shown = boat.GetComponent<PatchesShown>();
        if (Shared.Keeper && shown != null && shown.Fire != null)
        {
            var toward = boat.transform.InverseTransformDirection(new Vector3((float)bolt.AimX - head.x, 0f, (float)bolt.AimZ - head.z));
            if (new Vector2(toward.x, toward.z).sqrMagnitude < 0.01f) toward = Vector3.forward;
            var mark = MastLightning.Hit(shown.Fire, d, m, toward);
            LastMark = mark;
            Debug.Log($"LIGHTNING down {boat.name}'s mast {m}: {mark.broken} patches burst ({mark.topBroken} of her head all round{(mark.soaked ? ", soaked: blown off" : "")}), {mark.warmed} dry ones warmed on its path, {mark.heated} heated at the head");
            if (mark.broken > 0) MeteorLooks.Splinters(head, Vector3.down, 2.5f);
        }
        var me = LandCrew.Mine;
        if (me == null || !ReferenceEquals(me.Deck, boat)) return;
        var feet = boat.transform.InverseTransformPoint(me.transform.position);
        var foot = MastLightning.Head(d, m);
        string knocked = StormsInPlay.MastKnock(feet, foot, MastLightning.DeckOf(d), Rules);
        if (knocked != null) Knock(knocked);
    }

    bool Spared(string why)
    {
        if (PlayerHarm.Hurts(castBy, LightningTargets.MyId(), HostRules.PlayersHurtPlayers)) return false;
        LastHarm = "spared, players cannot hurt players here: " + why;
        return true;
    }

    bool Knock(string why)
    {
        var me = LandCrew.Mine;
        if (me == null || Spared(why)) return false;
        me.Shock.Knock(Shocked.DownFor);
        flashedAt = GameClock.Time;
        LastHarm = "knocked down: " + why;
        return true;
    }

    void Jolt(string why)
    {
        var me = LandCrew.Mine;
        if (me == null || Spared(why)) return;
        me.Shock.Jolt((float)Rules.LightningJoltSeconds);
        flashedAt = GameClock.Time;
        LastHarm = "jolted, hands open: " + why;
    }

    void OnGUI()
    {
        using var cost = Cost.Of("Lightnings.OnGUI");
        float a = StormsInPlay.Flash(GameClock.Time, flashedAt);
        if (a <= 0f || Event.current.type != EventType.Repaint) return;
        var was = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(a) * 0.85f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = was;
    }
}
