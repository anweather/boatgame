using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The meteors in play (D41): made the first time one is cast (Meteors.Here), so nothing of it runs in a game where none is. A cast (Cast, or CastAtLook from the eyes, D7: where the look meets the sea or the ground) falls for the spell's fall (MeteorFall, seen: D24) and lands as MeteorPlay resolves it against what lies there now (MeteorTargets): into the sea a splash, steam and a ring wave the hulls ride (SeaHeightSources); onto a boat the blow on her hull at its point and a smaller ring; on land the burst alone, the chemistry cells' CellsCast waiting until the cells are in play. The heat goes to NoPatchesYet until D38's patches. Alone only for now: in a session the keeper would resolve it and send the strike (METEOR lines say so). METEOR lines in the log.
public class Meteors : MonoBehaviour
{
    public static Meteors Instance { get; private set; }

    public MeteorPlay Play { get; private set; }
    public NoPatchesYet Heat { get; private set; }
    public MeteorStrike LastStrike { get; private set; }
    public int Landed { get; private set; }
    public readonly List<MeteorStrike> Strikes = new();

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

    void Awake()
    {
        Instance = this;
        string folder = RulesFolder;
        var spell = MeteorSpell.FromRules(File.ReadAllText(Path.Combine(folder, MeteorSpell.SpellsFile)), File.ReadAllText(Path.Combine(folder, MeteorSpell.SimFile)));
        var rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(folder, StrikeRules.FileName)));
        Heat = new NoPatchesYet();
        Play = new MeteorPlay(spell, rules, Heat);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        SeaHeightSources.Clear();
        SeaHeightSources.Draw(GameClock.World);
    }

    public static float SeaAt(double x, double z) => Sea.Instance != null ? Sea.Instance.HeightAt(new Vector3((float)x, 0f, (float)z)) : 0f;

    public static double GroundYAt(double x, double z) => MeteorTargets.OverLand(x, z, out float ground) ? ground : SeaAt(x, z);

    public MeteorFlight Cast(Vector3 from, Vector3 aim, int charge = 1)
    {
        long tick = Play.TickAt(GameClock.World);
        var flight = Play.Cast(new MeteorCast(from.x, from.z, aim.x, aim.z, tick, charge), GroundYAt);
        if (!Shared.Keeper) Debug.Log("METEOR cast by a crew member: not sent to the keeper yet, played here alone");
        Debug.Log($"METEOR cast at tick {tick} from ({from.x:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}): lands at ({flight.Fall.ToX:0.0}, {flight.Fall.ToZ:0.0}) at tick {flight.Fall.LandsAt}{(flight.Short ? ", short" : "")}");
        rocks[flight] = MeteorLooks.Rock(transform);
        Place(flight, Play.TickAt(GameClock.World));
        return flight;
    }

    public MeteorFlight CastAtLook(Camera eyes)
    {
        if (eyes == null) return null;
        var from = eyes.transform.position;
        var look = eyes.transform.forward;
        double groundAlong = GroundAlong(from, look);
        if (!MeteorAim.Point((from.x, from.y, from.z), (look.x, look.y, look.z), (x, z) => SeaAt(x, z), groundAlong, out var point, out _))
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
        foreach (var flight in Play.Flying) Place(flight, tick);
        if (Play.Flying.Count > 0)
        {
            var targets = MeteorTargets.Now();
            foreach (var strike in Play.Land(Play.TickAt(world), targets)) Show(strike, targets);
        }
        if (rocks.Count > Play.Flying.Count)
            foreach (var gone in new List<MeteorFlight>(rocks.Keys))
            {
                if (Contains(Play.Flying, gone)) continue;
                if (rocks[gone] != null) Destroy(rocks[gone]);
                rocks.Remove(gone);
            }
        SeaHeightSources.DropOver(world);
        SeaHeightSources.Draw(world);
    }

    static bool Contains(IReadOnlyList<MeteorFlight> flying, MeteorFlight one)
    {
        for (int i = 0; i < flying.Count; i++)
            if (flying[i] == one) return true;
        return false;
    }

    void Show(MeteorStrike strike, MeteorTargets targets)
    {
        Landed++;
        LastStrike = strike;
        Strikes.Add(strike);
        float tps = Play.Spell.TicksPerSecond;
        var at = new Vector3((float)strike.X, (float)GroundYAt(strike.X, strike.Z), (float)strike.Z);
        switch (strike.On)
        {
            case StrikeOn.Sea:
                MeteorLooks.Splash(at, (float)strike.Splash.Radius, (float)strike.Splash.Height, strike.Splash.Ticks / tps);
                MeteorLooks.Steam(at, (float)strike.Steam.Radius, strike.Steam.LifeTicks / tps);
                break;
            case StrikeOn.Boat:
                var struck = targets.BoatOf(strike.Boat);
                if (struck != null) at = new Vector3(at.x, struck.transform.position.y + struck.design.depth, at.z);
                MeteorLooks.Burst(at, (float)strike.BurstRadius);
                MeteorLooks.Splash(at, (float)strike.BurstRadius * 0.6f, (float)Play.Rules.SplashHeight * 0.4f, (float)Play.Rules.SplashSeconds);
                break;
            case StrikeOn.Cells:
                MeteorLooks.Burst(at, (float)strike.BurstRadius);
                Debug.Log($"METEOR on the cells at ({strike.Cells.X}, {strike.Cells.Y}) tick {strike.Cells.Tick}: the CellsCast waits for the chemistry cells in play");
                break;
        }
        if (strike.Wave != null) SeaHeightSources.Add(new RingInSea(new RingRise(strike.Wave)));
        foreach (var hit in strike.Boats)
        {
            var boat = targets.BoatOf(hit.Boat);
            if (boat == null || boat.Body == null) continue;
            boat.Body.AddForceAtPosition(new Vector3((float)hit.Blow.X, (float)hit.Blow.Y, (float)hit.Blow.Z), new Vector3((float)hit.Blow.AtX, (float)hit.Blow.AtY, (float)hit.Blow.AtZ), ForceMode.Impulse);
            Debug.Log($"METEOR blow on {boat.name}: {hit.Blow.Size:0} N s at ({hit.Blow.AtX:0.0}, {hit.Blow.AtY:0.0}, {hit.Blow.AtZ:0.0}), heat on {hit.Heat.Count} of her points (no patches yet: kept, not spent)");
        }
        Debug.Log($"METEOR landed on {strike.On} at ({strike.X:0.0}, {strike.Z:0.0}) tick {strike.LandsAt}{(strike.Wave != null ? $", a ring {strike.Wave.Height:0.00} m high, {strike.Wave.Length:0} m long, out to tick {strike.Wave.EndTick}" : "")}");
    }
}
