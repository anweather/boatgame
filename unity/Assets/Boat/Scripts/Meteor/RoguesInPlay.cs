using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rogue waves in play (X23, out of Meteors): one raised from a cast alone, so every peer that hears it raises the same, or by a storm, freak or not, and none with its focus on land; kept until it is over, told to the save so that it runs again, and its crest where it breaks at the ship's gunwale: spray on every peer and, on the keeper, her patches soaked and what burns there put out.
public sealed class RoguesInPlay : IRemembersTime
{
    readonly Meteors of;
    readonly MeteorPlay play;

    public RoguesInPlay(Meteors of)
    {
        this.of = of;
        play = of.Play;
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now)
    {
        Clear();
        Raised.Clear();
        raisedBy.Clear();
        SeaHeightSources.Clear();
        SeaFloods.Clear();
        SeaHeightSources.Draw(now);
    }

    public readonly List<WaveGroup> Raised = new();
    readonly Dictionary<WaveGroup, (Vector3 from, Vector3 aim, long tick, int on, ulong fate)> raisedBy = new();
    float nextCrest;

    public int CrestsAboard { get; private set; }
    public int SoakedByCrests { get; private set; }
    public int FiresOutByCrests { get; private set; }
    public int Sprays { get; private set; }
    public int Freaks { get; private set; }

    public static bool AllowedAt(double x, double z) => !MeteorTargets.OverLand(x, z, out _);

    static DeckBreak Deck(StrikeRules r) => new((float)r.RogueDeckInflow, (float)r.RogueDeckReach, (float)r.RogueDeckSurge, (float)r.RogueDeckSpray);

    public static DeckBreak FreakDeck(StrikeRules r) => new(BreakingWater.Inflow, FreakWaves.ReachTimes * BreakingWater.Reach, BreakingWater.Surge, (float)r.RogueDeckSpray);

    public WaveGroup Raise(MeteorCast cast)
    {
        var (x, z, isShort) = RogueWave.Focus(cast, play.Rules);
        if (!AllowedAt(x, z))
        {
            Debug.Log($"ROGUE cast at tick {cast.Tick} at ({x:0.0}, {z:0.0}): its focus is on land, no wave");
            return null;
        }
        var wave = RogueWave.Of(cast, play.Rules, play.Spell.TicksPerSecond);
        var r = play.Rules;
        var ring = new RingInSea(new RingRise(wave), r.RogueShallowShare, Deck(r));
        SeaHeightSources.Add(ring);
        FloodInSea.Of(ring);
        Called(new Vector2((float)cast.FromX, (float)cast.FromZ), wave, cast.Tick / (double)play.Spell.TicksPerSecond);
        Raised.Add(wave);
        raisedBy[wave] = (new Vector3((float)cast.FromX, 0f, (float)cast.FromZ), new Vector3((float)cast.AimX, 0f, (float)cast.AimZ), cast.Tick, Meteors.CastSent, 0UL);
        SeaDangers.Put(wave, new SeaDangers.Danger(SeaDangers.Kind.Wave, new Vector2((float)wave.X, (float)wave.Z), (float)wave.DangerReach, wave.EndSeconds));
        Debug.Log($"ROGUE raised at tick {cast.Tick} from ({cast.FromX:0.0}, {cast.FromZ:0.0}): its focus ({wave.X:0.0}, {wave.Z:0.0}){(isShort ? ", short" : "")}, rising {wave.StartRadius:0} m beyond it {wave.Height * 2:0.00} m trough to crest, peaking at tick {wave.PeakTick:0} ({wave.PeakSeconds:0.0} s), over at tick {wave.EndTick}");
        return wave;
    }

    static void Called(Vector2 from, WaveGroup wave, double world)
    {
        Frights.Tell(from, world);
        Sounds.Once(CharmRest.Calls, new Vector3((float)wave.X, 0f, (float)wave.Z), 1f, 1f, 160f, 900f);
    }

    public WaveGroup RaiseStorm(Vector3 from, Vector3 way, long risesAt, FreakFate? fate = null)
    {
        bool freak = fate != null;
        if (!AllowedAt(from.x, from.z))
        {
            Debug.Log($"ROGUE storm at ({from.x:0.0}, {from.z:0.0}): its place is on land, no wave");
            return null;
        }
        var wave = StormRogues.At(from.x, from.z, risesAt, way.x, way.z, from.y, play.Spell.TicksPerSecond);
        var r = play.Rules;
        var deck = freak ? FreakDeck(r) : Deck(r);
        SeaHeightSources.Add(new RingInSea(new RingRise(wave), r.RogueShallowShare, deck, fate));
        Raised.Add(wave);
        raisedBy[wave] = (from, way, risesAt, freak ? Meteors.FreakSent : Meteors.StormRogueSent, fate?.Packed ?? 0UL);
        if (freak) Freaks++;
        Debug.Log($"ROGUE storm{(freak ? " freak" : "")} raised at tick {risesAt} at ({wave.X:0.0}, {wave.Z:0.0}), the sea {from.y:0.0} m: {wave.Length:0} m long, rising {wave.StartRadius:0} m upwind, peaking {StormRogues.Height(from.y):0.0} m over the sea {StormRogues.SecondsToPeak(from.y):0} s after it rises{(fate is { } f ? $", its crest {(f.breaks ? "breaks" : "rolls under")} (odds {f.odds:0.00}), settled {f.settles - f.began:0} s after it rises" : "")}");
        return wave;
    }

    public string Running(long now)
    {
        var lines = new List<string>();
        foreach (var w in Raised)
            if (!w.Over(now) && raisedBy.TryGetValue(w, out var r))
                lines.Add(MeteorRules.RunningLine(r.from, r.aim, r.tick, r.on, r.fate));
        return string.Join("\n", lines);
    }

    public bool Runs(Vector3 from, Vector3 aim, long tick, int on) => raisedBy.Values.Any(r => r.tick == tick && r.on == on && r.from == from && r.aim == aim);

    public void Clear()
    {
        foreach (var w in Raised) SeaDangers.Remove(w);
    }

    public void Step(double world)
    {
        if (GameClock.Reached(nextCrest))
        {
            nextCrest = GameClock.Next(StormsInPlay.CrestEvery);
            CrestAboard(world);
        }
        if (Raised.Count > 0 && Raised.RemoveAll(w => Gone(w, play.TickAt(world))) > 0)
            foreach (var w in raisedBy.Keys.Where(k => !Raised.Contains(k)).ToList()) raisedBy.Remove(w);
    }

    static bool Gone(WaveGroup wave, long tick)
    {
        if (!wave.Over(tick)) return false;
        SeaDangers.Remove(wave);
        return true;
    }

    void CrestAboard(double world)
    {
        var shown = PatchesShown.Instance;
        if (shown == null || shown.Weather == null || !SeaHeightSources.CanBreak || !of.theSea.Here) return;
        var ship = shown.GetComponent<Boat>();
        if (ship == null || ship.Stowed) return;
        var d = ship.design;
        bool keeper = Shared.Keeper;
        int soaked = 0, burning = shown.Burning, came = 0;
        float hardest = 0f;
        var hardestAt = Vector3.zero;
        for (int s = 0; s < StormsInPlay.CrestStations; s++)
            for (int side = -1; side <= 1; side += 2)
            {
                var local = StormsInPlay.Station(d.beam, d.depth, d.length, s, side);
                var at = ship.transform.TransformPoint(local);
                float breaking = SeaHeightSources.BreakingAt(at, world);
                if (breaking < StormsInPlay.CrestBreaks) continue;
                came++;
                if (breaking > hardest)
                {
                    hardest = breaking;
                    hardestAt = at;
                }
                if (keeper) soaked += shown.Weather.Crest(local, StormsInPlay.CrestReach * (1f + breaking));
            }
        if (came == 0) return;
        float spray = SeaHeightSources.Deck.Spray * hardest;
        if (spray > 0.5f) MeteorLooks.Splash(hardestAt, d.beam * 0.5f, spray, StormsInPlay.CrestEvery * 3f);
        Sprays++;
        if (!keeper) return;
        CrestsAboard++;
        SoakedByCrests += soaked;
        int outed = Mathf.Max(0, burning - shown.Burning);
        FiresOutByCrests += outed;
        Debug.Log($"ROGUE crest aboard {ship.name} at {came} of her gunwale's points (breaking {hardest:0.00}): {soaked} patches soaked, {outed} fires put out");
    }
}
