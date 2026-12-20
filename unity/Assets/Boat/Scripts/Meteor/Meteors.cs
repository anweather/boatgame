using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The meteors and the rogue waves in play (D41, X23): made the first time one is cast (Meteors.Here), so nothing of it runs in a game where none is. A cast (Cast, or CastAtLook from the eyes, D7: where the look meets the sea or the ground) falls for the spell's fall (MeteorFall, seen: D24) and lands as MeteorPlay resolves it against what lies there now (MeteorTargets): into the sea a splash, steam and a ring wave the hulls ride (SeaHeightSources); onto a boat the blow on her hull at its point and a smaller ring; on land the burst alone, the chemistry cells' CellsCast waiting until the cells are in play. On the keeper the strike's harm goes to the struck boats' patches (StrikePatches over MeteorTargets.PatchesOf): it tears the deck where it lands and her side where it reaches over the rail, and its heat chars or lights the wood round it, by the patch rules; the patches' changes go to every peer as theirs do (X17), and a broken hull patch under the sea leaks (B373). Playing together (D19) a cast goes to every peer (Shared.Send.Charm) and each draws its fall; the keeper, the domain's wave master, alone resolves it and sends what it landed on and the boat's id, from which every other peer rebuilds the same strike (MeteorPlay.Rebuilt); the blow is the keeper's, who runs the boats. A rogue wave (CastWave, X23) is a wave group raised on the sea from the cast alone (RogueWave): every peer that hears the cast raises the same one, none raised with its focus on land, and puts it on the sea's list of dangers (SeaDangers, R46: its focus, as far as it rises beyond it and a wave's length more, until it is over) for a hurried passage to slow for; where its crest breaks at the ship's gunwale it throws spray up there on every peer (the rules' deckSpray, by how hard it breaks) and, on the keeper, comes aboard and soaks her patches round it, putting out what burns there (CrestAboard, PatchWeather.Crest). A meteor landing on the ice wall or a piece of drifting ice bites or shatters it on every peer alike (IceStrikes, W07). Playing together every charm's cast is one message, Shared.Send.Charm(kind, ...); a lightning charm's is Lightnings' (X24), an iceberg charm's Icebergs' (X25). METEOR and ROGUE lines in the log.
public class Meteors : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static Meteors Instance { get; private set; }

    public MeteorPlay Play { get; private set; }
    public StrikePatches Patches { get; private set; }
    public MeteorStrike LastStrike { get; private set; }
    public int Landed { get; private set; }
    public readonly List<MeteorStrike> Strikes = new();
    public readonly List<WaveGroup> Rogues = new();
    readonly Dictionary<WaveGroup, (Vector3 from, Vector3 aim, long tick, int on, ulong fate)> raisedBy = new();
    public int CrestsAboard { get; private set; }
    public int SoakedByCrests { get; private set; }
    public int FiresOutByCrests { get; private set; }
    public int Sprays { get; private set; }

    public const float CrestEvery = 0.5f, CrestReach = 2.5f, CrestBreaks = 0.05f;
    public const int CrestStations = 7;
    float nextCrest;

    readonly Dictionary<MeteorFlight, GameObject> rocks = new();

    public static Meteors Here
    {
        get
        {
            if (Instance != null) return Instance;
            if (!Application.isPlaying) throw new System.InvalidOperationException("meteors are cast in Play mode only");
            var go = new GameObject("Meteors");
            return go.AddComponent<Meteors>();
        }
    }

    public static string RulesFolder => Path.Combine(Application.streamingAssetsPath, "Chemistry");

    static System.Threading.Tasks.Task<(StrikeSpell spell, StrikeRules rules)> readAhead;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ReadAhead()
    {
        string folder = RulesFolder;
        readAhead = System.Threading.Tasks.Task.Run(() =>
        {
            var read = Warmed(Read(folder));
            var (meteor, meteorLeft) = Compiled(typeof(Meteors).Assembly);
            var (strike, strikeLeft) = Compiled(typeof(WaveGroup).Assembly);
            Debug.Log($"METEOR rules read and {meteor + strike} methods of the casts compiled ahead, off the main thread ({meteorLeft + strikeLeft} left to compile at their first call)");
            return read;
        });
    }

    public static (int ready, int left) Compiled(System.Reflection.Assembly assembly)
    {
        const System.Reflection.BindingFlags Declared = System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        int ready = 0, left = 0;
        System.Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (System.Reflection.ReflectionTypeLoadException e)
        {
            types = e.Types;
        }
        var closed = new List<System.Type>();
        foreach (var type in types)
        {
            if (type == null || type.ContainsGenericParameters) continue;
            closed.Add(type);
            foreach (var field in type.GetFields(Declared))
                if (field.FieldType.IsGenericType && !field.FieldType.ContainsGenericParameters && !closed.Contains(field.FieldType)) closed.Add(field.FieldType);
        }
        foreach (var type in closed)
        {
            var methods = new List<System.Reflection.MethodBase>(type.GetMethods(Declared));
            methods.AddRange(type.GetConstructors(Declared));
            foreach (var method in methods)
            {
                if (method.IsAbstract || method.ContainsGenericParameters || method.GetMethodBody() == null) continue;
                try
                {
                    System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(method.MethodHandle);
                    ready++;
                }
                catch (System.Exception e) when (e is System.ArgumentException || e is System.NotSupportedException || e is System.TypeLoadException || e is System.BadImageFormatException)
                {
                    left++;
                }
            }
        }
        return (ready, left);
    }

    public static (StrikeSpell spell, StrikeRules rules) Read(string folder)
    {
        var spell = MeteorSpell.FromRules(File.ReadAllText(Path.Combine(folder, MeteorSpell.SpellsFile)), File.ReadAllText(Path.Combine(folder, MeteorSpell.SimFile)));
        var rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(folder, StrikeRules.FileName)));
        return (spell, rules);
    }

    static (StrikeSpell spell, StrikeRules rules) Warmed((StrikeSpell spell, StrikeRules rules) read)
    {
        var cast = new MeteorCast(0.0, 0.0, 0.0, 100.0, 0);
        MeteorStrike.Landing(cast, read.rules);
        RogueWave.Focus(cast, read.rules);
        RogueWave.Of(cast, read.rules, read.spell.TicksPerSecond).HeightAt(0.0, 0.0, 6.0);
        LightningStrike.Aim(cast, read.rules);
        LightningStrike.StrikeTick(cast, read.rules);
        var berg = Iceberg.Of(cast, read.rules, read.spell.TicksPerSecond);
        System.Linq.Enumerable.Count(berg.Outline(berg.X, berg.Z));
        return read;
    }

    static (StrikeSpell spell, StrikeRules rules) RulesRead()
    {
        var ahead = readAhead;
        if (ahead != null && !ahead.IsFaulted && !ahead.IsCanceled) return ahead.Result;
        return Read(RulesFolder);
    }

    void Awake()
    {
        using var cost = Cost.Of("Meteors.Awake");
        Instance = this;
        var (spell, rules) = RulesRead();
        Patches = new StrikePatches(MeteorTargets.PatchesOf);
        Play = new MeteorPlay(spell, rules, Patches);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        foreach (var w in Rogues) SeaDangers.Remove(w);
        SeaHeightSources.Clear();
        SeaHeightSources.Draw(GameClock.World);
    }

    public static float SeaAt(double x, double z) => SeaInScene.Handed.Here ? SeaInScene.Handed.HeightAt(new Vector3((float)x, 0f, (float)z)) : 0f;

    public static double GroundYAt(double x, double z) => MeteorTargets.OverLand(x, z, out float ground) ? ground : SeaAt(x, z);

    public const int AlongAtOnce = 64;
    public static readonly System.Func<double, double, double> SeaHeight = (x, z) => SeaAt(x, z);
    public static readonly MeteorAim.SeaAlong SeasAlong = SeaAlong;
    static readonly Vector3[] alongAt = new Vector3[AlongAtOnce];
    static readonly float[] alongHeight = new float[AlongAtOnce];
    static readonly Vector3[] alongFlow = new Vector3[AlongAtOnce];

    public static void SeaAlong(double[] x, double[] z, int n, double[] heights)
    {
        if (!SeaInScene.Handed.Here)
        {
            System.Array.Clear(heights, 0, n);
            return;
        }
        for (int from = 0; from < n; from += AlongAtOnce)
        {
            int m = Mathf.Min(AlongAtOnce, n - from);
            for (int i = 0; i < m; i++) alongAt[i] = new Vector3((float)x[from + i], 0f, (float)z[from + i]);
            SeaInScene.Handed.SampleMany(alongAt, m, alongHeight, alongFlow);
            for (int i = 0; i < m; i++) heights[from + i] = alongHeight[i];
        }
    }

    public static void GroundYsAt(Vector3[] places, int n)
    {
        for (int from = 0; from < n; from += AlongAtOnce)
        {
            int m = Mathf.Min(AlongAtOnce, n - from);
            if (SeaInScene.Handed.Here)
            {
                for (int i = 0; i < m; i++) alongAt[i] = new Vector3(places[from + i].x, 0f, places[from + i].z);
                SeaInScene.Handed.SampleMany(alongAt, m, alongHeight, alongFlow);
            }
            else System.Array.Clear(alongHeight, 0, m);
            for (int i = 0; i < m; i++)
            {
                var p = places[from + i];
                places[from + i].y = MeteorTargets.OverLand(p.x, p.z, out float ground) ? ground : alongHeight[i];
            }
        }
    }

    public const int CastSent = -1, GatherBegun = -20, GatherCast = -21, GatherCancelled = -22, StormRogueSent = -30, FreakSent = -31;

    public MeteorFlight Cast(Vector3 from, Vector3 aim, int charge = 1)
    {
        long tick = Play.TickAt(GameClock.World);
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Meteor, from, aim, tick, CastSent, 0);
            Debug.Log($"METEOR cast at tick {tick} from ({from.x:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}): sent to every peer");
            return null;
        }
        return Fly(new MeteorCast(from.x, from.z, aim.x, aim.z, tick, charge));
    }

    MeteorFlight Fly(MeteorCast cast)
    {
        var flight = Play.Cast(cast, GroundYAt);
        Debug.Log($"METEOR cast at tick {cast.Tick} from ({cast.FromX:0.0}, {cast.FromZ:0.0}) at ({cast.AimX:0.0}, {cast.AimZ:0.0}): lands at ({flight.Fall.ToX:0.0}, {flight.Fall.ToZ:0.0}) at tick {flight.Fall.LandsAt}{(flight.Short ? ", short" : "")}");
        rocks[flight] = MeteorLooks.Rock(transform);
        Place(flight, Play.TickAt(GameClock.World));
        return flight;
    }

    public static void Heard(CharmKind kind, Vector3 from, Vector3 aim, long tick, int on, ulong boat)
    {
        if (!Application.isPlaying) return;
        if (on == GatherBegun || on == GatherCast || on == GatherCancelled)
        {
            CharmHands.HeardGather(kind, from, on, (int)boat);
            return;
        }
        var cast = new MeteorCast(from.x, from.z, aim.x, aim.z, tick);
        if (kind == CharmKind.Wave && (on == StormRogueSent || on == FreakSent))
        {
            Here.RaiseStorm(from, aim, tick, on == FreakSent ? FreakFate.Unpacked(boat, tick / (double)Play.Spell.TicksPerSecond) : null);
            return;
        }
        if (kind == CharmKind.Wave)
        {
            Here.Heards++;
            Here.Raise(cast);
            return;
        }
        if (kind == CharmKind.Lightning)
        {
            Lightnings.Heard(from, aim, tick, on, boat);
            return;
        }
        if (kind == CharmKind.Iceberg)
        {
            Icebergs.Heard(from, aim, tick, on, boat);
            return;
        }
        if (kind != CharmKind.Meteor) return;
        Here.Hear(cast, on, boat);
    }

    public bool CastWave(Vector3 from, Vector3 aim)
    {
        long tick = Play.TickAt(GameClock.World);
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Wave, from, aim, tick, CastSent, 0);
            Debug.Log($"ROGUE cast at tick {tick} from ({from.x:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}): sent to every peer");
            return true;
        }
        return Raise(new MeteorCast(from.x, from.z, aim.x, aim.z, tick)) != null;
    }

    public bool StormRogue(Vector3 focus, Vector2 wind, float hs, long risesAt, FreakFate? fate = null)
    {
        var from = new Vector3(focus.x, hs, focus.z);
        var way = new Vector3(wind.x, 0f, wind.y);
        bool freak = fate != null;
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Wave, from, way, risesAt, freak ? FreakSent : StormRogueSent, fate?.Packed ?? 0UL);
            Debug.Log($"ROGUE storm{(freak ? " freak" : "")} at ({focus.x:0.0}, {focus.z:0.0}) rising at tick {risesAt}: sent to every peer");
            return true;
        }
        return RaiseStorm(from, way, risesAt, fate) != null;
    }

    public static DeckBreak FreakDeck(StrikeRules r) => new(BreakingWater.Inflow, FreakWaves.ReachTimes * BreakingWater.Reach, BreakingWater.Surge, (float)r.RogueDeckSpray);

    public long TickNow => Play.TickAt(GameClock.World);

    public int TicksPerSecond => Play.Spell.TicksPerSecond;

    WaveGroup RaiseStorm(Vector3 from, Vector3 way, long risesAt, FreakFate? fate = null)
    {
        bool freak = fate != null;
        if (!RogueAllowedAt(from.x, from.z))
        {
            Debug.Log($"ROGUE storm at ({from.x:0.0}, {from.z:0.0}): its place is on land, no wave");
            return null;
        }
        var wave = StormRogues.At(from.x, from.z, risesAt, way.x, way.z, from.y, Play.Spell.TicksPerSecond);
        var r = Play.Rules;
        var deck = freak ? FreakDeck(r) : new DeckBreak((float)r.RogueDeckInflow, (float)r.RogueDeckReach, (float)r.RogueDeckSurge, (float)r.RogueDeckSpray);
        SeaHeightSources.Add(new RingInSea(new RingRise(wave), r.RogueShallowShare, deck, fate));
        Rogues.Add(wave);
        raisedBy[wave] = (from, way, risesAt, freak ? FreakSent : StormRogueSent, fate?.Packed ?? 0UL);
        if (freak) Freaks++;
        Debug.Log($"ROGUE storm{(freak ? " freak" : "")} raised at tick {risesAt} at ({wave.X:0.0}, {wave.Z:0.0}), the sea {from.y:0.0} m: {wave.Length:0} m long, rising {wave.StartRadius:0} m upwind, peaking {StormRogues.Height(from.y):0.0} m over the sea {StormRogues.SecondsToPeak(from.y):0} s after it rises{(fate is { } f ? $", its crest {(f.breaks ? "breaks" : "rolls under")} (odds {f.odds:0.00}), settled {f.settles - f.began:0} s after it rises" : "")}");
        return wave;
    }

    public int Freaks { get; private set; }

    public static string Running()
    {
        if (Instance == null) return "";
        long now = Instance.Play.TickAt(GameClock.World);
        var lines = new List<string>();
        foreach (var w in Instance.Rogues)
            if (!w.Over(now) && Instance.raisedBy.TryGetValue(w, out var r))
                lines.Add(string.Join(" ", new[] { r.from.x, r.from.y, r.from.z, r.aim.x, r.aim.y, r.aim.z }.Select(f => f.ToString("R", System.Globalization.CultureInfo.InvariantCulture))) + $" {r.tick} {r.on} {r.fate}");
        return string.Join("\n", lines);
    }

    public static int TakeRunning(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        int raised = 0;
        foreach (var line in text.Split('\n'))
        {
            var p = line.Split(' ');
            if (p.Length != 8 && p.Length != 9) continue;
            float F(int i) => float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture);
            var from = new Vector3(F(0), F(1), F(2));
            var aim = new Vector3(F(3), F(4), F(5));
            long tick = long.Parse(p[6], System.Globalization.CultureInfo.InvariantCulture);
            int on = int.Parse(p[7], System.Globalization.CultureInfo.InvariantCulture);
            ulong fate = p.Length > 8 ? ulong.Parse(p[8], System.Globalization.CultureInfo.InvariantCulture) : 0UL;
            if (Instance != null && Instance.raisedBy.Values.Any(r => r.tick == tick && r.on == on && r.from == from && r.aim == aim)) continue;
            Heard(CharmKind.Wave, from, aim, tick, on, fate);
            raised++;
        }
        return raised;
    }

    static bool Gone(WaveGroup wave, long tick)
    {
        if (!wave.Over(tick)) return false;
        SeaDangers.Remove(wave);
        return true;
    }

    public static bool RogueAllowedAt(double x, double z) => !MeteorTargets.OverLand(x, z, out _);

    WaveGroup Raise(MeteorCast cast)
    {
        var (x, z, isShort) = RogueWave.Focus(cast, Play.Rules);
        if (!RogueAllowedAt(x, z))
        {
            Debug.Log($"ROGUE cast at tick {cast.Tick} at ({x:0.0}, {z:0.0}): its focus is on land, no wave");
            return null;
        }
        var wave = RogueWave.Of(cast, Play.Rules, Play.Spell.TicksPerSecond);
        var r = Play.Rules;
        SeaHeightSources.Add(new RingInSea(new RingRise(wave), r.RogueShallowShare, new DeckBreak((float)r.RogueDeckInflow, (float)r.RogueDeckReach, (float)r.RogueDeckSurge, (float)r.RogueDeckSpray)));
        Rogues.Add(wave);
        raisedBy[wave] = (new Vector3((float)cast.FromX, 0f, (float)cast.FromZ), new Vector3((float)cast.AimX, 0f, (float)cast.AimZ), cast.Tick, CastSent, 0UL);
        SeaDangers.Put(wave, new SeaDangers.Danger(SeaDangers.Kind.Wave, new Vector2((float)wave.X, (float)wave.Z), (float)wave.DangerReach, wave.EndSeconds));
        Debug.Log($"ROGUE raised at tick {cast.Tick} from ({cast.FromX:0.0}, {cast.FromZ:0.0}): its focus ({wave.X:0.0}, {wave.Z:0.0}){(isShort ? ", short" : "")}, rising {wave.StartRadius:0} m beyond it {wave.Height * 2:0.00} m trough to crest, peaking at tick {wave.PeakTick:0} ({wave.PeakSeconds:0.0} s), over at tick {wave.EndTick}");
        return wave;
    }

    void CrestAboard(double world)
    {
        var shown = PatchesShown.Instance;
        if (shown == null || shown.Weather == null || !SeaHeightSources.CanBreak || !theSea.Here) return;
        var ship = shown.GetComponent<Boat>();
        if (ship == null || ship.Stowed) return;
        var d = ship.design;
        bool keeper = Shared.Keeper;
        int soaked = 0, burning = shown.Burning, came = 0;
        float hardest = 0f;
        var hardestAt = Vector3.zero;
        for (int s = 0; s < CrestStations; s++)
            for (int side = -1; side <= 1; side += 2)
            {
                var local = new Vector3(side * d.beam * 0.5f, d.depth, -d.length * 0.5f + (s + 0.5f) * d.length / CrestStations);
                var at = ship.transform.TransformPoint(local);
                float breaking = SeaHeightSources.BreakingAt(at, world);
                if (breaking < CrestBreaks) continue;
                came++;
                if (breaking > hardest)
                {
                    hardest = breaking;
                    hardestAt = at;
                }
                if (keeper) soaked += shown.Weather.Crest(local, CrestReach * (1f + breaking));
            }
        if (came == 0) return;
        float spray = SeaHeightSources.Deck.Spray * hardest;
        if (spray > 0.5f) MeteorLooks.Splash(hardestAt, d.beam * 0.5f, spray, CrestEvery * 3f);
        Sprays++;
        if (!keeper) return;
        CrestsAboard++;
        SoakedByCrests += soaked;
        int outed = Mathf.Max(0, burning - shown.Burning);
        FiresOutByCrests += outed;
        Debug.Log($"ROGUE crest aboard {ship.name} at {came} of her gunwale's points (breaking {hardest:0.00}): {soaked} patches soaked, {outed} fires put out");
    }

    void Hear(MeteorCast cast, int on, ulong boat)
    {
        Heards++;
        if (on == CastSent)
        {
            Fly(cast);
            return;
        }
        if (Shared.Keeper) return;
        var targets = MeteorTargets.Now();
        var strike = Play.Rebuilt(cast, (StrikeOn)on, targets.IdOfShared(boat));
        Debug.Log($"METEOR heard from the keeper: landed on {strike.On} at tick {strike.LandsAt}");
        Show(strike, targets);
    }

    public int Heards { get; private set; }

    public MeteorFlight CastAtLook(Camera eyes)
    {
        if (eyes == null) return null;
        var from = eyes.transform.position;
        var look = eyes.transform.forward;
        double groundAlong = GroundAlong(from, look);
        if (!MeteorAim.Point((from.x, from.y, from.z), (look.x, look.y, look.z), SeaHeight, SeasAlong, groundAlong, out var point, out _))
        {
            Debug.Log("METEOR the look meets neither the sea nor the ground: no cast");
            return null;
        }
        return Cast(from, new Vector3((float)point.x, (float)point.y, (float)point.z));
    }

    public static double GroundAlong(Vector3 from, Vector3 look)
    {
        double along = double.NaN;
        foreach (var hit in Physics.RaycastAll(from, look, (float)MeteorAim.Farthest, ~0, QueryTriggerInteraction.Ignore))
            if (hit.distance > 0.6f && (double.IsNaN(along) || hit.distance < along) && hit.collider.GetComponentInParent<Boat>() == null && (Crews.Here == null || !hit.transform.IsChildOf(Crews.Here.transform))) along = hit.distance;
        return along;
    }

    void Place(MeteorFlight flight, double tick)
    {
        if (!rocks.TryGetValue(flight, out var rock) || rock == null) return;
        var (x, y, z) = flight.Fall.At(tick);
        rock.transform.position = new Vector3((float)x, (float)y, (float)z);
    }

    void Update()
    {
        using var cost = Cost.Of("Meteors.Update");
        double world = GameClock.World;
        double tick = world * Play.Spell.TicksPerSecond;
        Looks();
        if (rocks.Count > Play.Flying.Count)
            using (Cost.Of("Meteors.Rocks"))
                foreach (var gone in new List<MeteorFlight>(rocks.Keys))
                {
                    if (Contains(Play.Flying, gone)) continue;
                    if (rocks[gone] != null) Destroy(rocks[gone]);
                    rocks.Remove(gone);
                }
        using (Cost.Of("Meteors.Place"))
            foreach (var flight in Play.Flying) Place(flight, tick);
        if (Play.Flying.Count > 0 && Shared.Keeper && Landing(Play.TickAt(world)))
        {
            var targets = MeteorTargets.Near(landings);
            List<MeteorStrike> landed;
            using (Cost.Of("Meteors.Land"))
                landed = Play.Land(Play.TickAt(world), targets);
            for (int i = 0; i < landed.Count; i++)
            {
                Show(landed[i], targets);
                if (!Shared.Together) continue;
                var cast = Play.LandedCasts[i];
                var struck = landed[i].On == StrikeOn.Boat ? targets.BoatOf(landed[i].Boat) : null;
                ulong id = struck != null && struck.Sharing.Shared != null ? struck.Sharing.Shared.Id : 0;
                Shared.Send.Charm((int)CharmKind.Meteor, new Vector3((float)cast.FromX, 0f, (float)cast.FromZ), new Vector3((float)cast.AimX, 0f, (float)cast.AimZ), cast.Tick, (int)landed[i].On, id);
            }
        }
        if (GameClock.Reached(nextCrest))
        {
            nextCrest = GameClock.Next(CrestEvery);
            CrestAboard(world);
        }
        if (Rogues.Count > 0 && Rogues.RemoveAll(w => Gone(w, Play.TickAt(world))) > 0)
            foreach (var w in raisedBy.Keys.Where(k => !Rogues.Contains(k)).ToList()) raisedBy.Remove(w);
        SeaHeightSources.DropOver(world);
        SeaHeightSources.Draw(world);
    }

    static bool Contains(IReadOnlyList<MeteorFlight> flying, MeteorFlight one)
    {
        for (int i = 0; i < flying.Count; i++)
            if (flying[i] == one) return true;
        return false;
    }

    readonly List<(double x, double z, double reach)> landings = new();

    bool Landing(long tick)
    {
        landings.Clear();
        foreach (var flight in Play.Flying)
        {
            if (flight.Fall.LandsAt > tick) continue;
            var (x, z, _) = MeteorStrike.Landing(flight.Cast, Play.Rules);
            landings.Add((x, z, MeteorStrike.BurstRadiusOf(Play.Spell, flight.Cast.Charge, Play.Rules)));
        }
        return landings.Count > 0;
    }

    readonly List<(MeteorStrike strike, Vector3 at)> unseen = new();

    void Looks()
    {
        if (unseen.Count == 0) return;
        using var cost = Cost.Of("Meteors.Looks");
        float tps = Play.Spell.TicksPerSecond;
        foreach (var (strike, at) in unseen)
            switch (strike.On)
            {
                case StrikeOn.Sea:
                    MeteorLooks.Splash(at, (float)strike.Splash.Radius, (float)strike.Splash.Height, strike.Splash.Ticks / tps);
                    MeteorLooks.Steam(at, (float)strike.Steam.Radius, strike.Steam.LifeTicks / tps);
                    break;
                case StrikeOn.Boat:
                    MeteorLooks.Burst(at, (float)strike.BurstRadius);
                    MeteorLooks.Splash(at, (float)strike.BurstRadius * 0.6f, (float)Play.Rules.SplashHeight * 0.4f, (float)Play.Rules.SplashSeconds);
                    break;
                case StrikeOn.Cells:
                    MeteorLooks.Burst(at, (float)strike.BurstRadius);
                    Debug.Log($"METEOR on the cells at ({strike.Cells.X}, {strike.Cells.Y}) tick {strike.Cells.Tick}: the CellsCast waits for the chemistry cells in play");
                    break;
            }
        unseen.Clear();
    }

    void Show(MeteorStrike strike, MeteorTargets targets)
    {
        using var cost = Cost.Of("Meteors.Show");
        Landed++;
        LastStrike = strike;
        Strikes.Add(strike);
        var at = new Vector3((float)strike.X, (float)GroundYAt(strike.X, strike.Z), (float)strike.Z);
        if (strike.On == StrikeOn.Boat)
        {
            var struck = targets.BoatOf(strike.Boat);
            if (struck != null) at = new Vector3(at.x, struck.transform.TransformPoint(new Vector3(0f, MastLightning.DeckOf(struck.design), 0f)).y, at.z);
        }
        unseen.Add((strike, at));
        if (strike.Wave != null) SeaHeightSources.Add(new RingInSea(new RingRise(strike.Wave), Play.Rules.WaveShallowShare));
        if (strike.On == StrikeOn.Sea) IceStrikes.Landed((float)strike.X, (float)strike.Z, (float)strike.BurstRadius, strike.LandsAt / Play.Spell.TicksPerSecond);
        foreach (var hit in strike.Boats)
        {
            var boat = targets.BoatOf(hit.Boat);
            if (boat == null || boat.Body == null) continue;
            var blow = new Vector3((float)hit.Blow.X, (float)hit.Blow.Y, (float)hit.Blow.Z);
            var blowAt = new Vector3((float)hit.Blow.AtX, (float)hit.Blow.AtY, (float)hit.Blow.AtZ);
            if (boat.remote && boat.Sharing.Shared is { IsSpawned: true } runner) runner.AskBlow(blow, blowAt);
            else boat.Body.AddForceAtPosition(blow, blowAt, ForceMode.Impulse);
            var set = MeteorTargets.PatchesOf(hit.Boat);
            Debug.Log($"METEOR blow on {boat.name}: {hit.Blow.Size:0} N s at ({hit.Blow.AtX:0.0}, {hit.Blow.AtY:0.0}, {hit.Blow.AtZ:0.0}), heat on {hit.Heat.Count} of her {(set != null ? "patches" : "points (no patches: counted, not spent)")}{(hit.Torn.Count > 0 ? $", {hit.Torn.Count} torn" : "")}");
        }
        Debug.Log($"METEOR landed on {strike.On} at ({strike.X:0.0}, {strike.Z:0.0}) tick {strike.LandsAt}{(strike.Wave != null ? $", a ring {strike.Wave.Height:0.00} m high, {strike.Wave.Length:0} m long, out to tick {strike.Wave.EndTick}" : "")}");
    }
}
