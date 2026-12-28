using System.Collections.Generic;
using UnityEngine;

// The sounds of what is done (B05): this machine's player's footsteps by the way walked, on sand (quieter), on boards (the dock, a deck: a soft wooden thump, every fourth step with a creak, B190), and wading in the shallows a low swish and slosh, deeper the deeper the water (B80), a heavier one landing from a jump; going into the water and coming out of it (not each time a wave lifts a wader off its feet), a swimming stroke by the way swum, and under water a low hum and one's own breath going out in bubbles, on the clock (B104); and from the boat nearest the ears, placed where each comes from, its sail flapping while it luffs and a thump as it fills, the line as the sail is hauled up or let down (rope through hands, hand over hand, and the cloth), the oars' dip and pull each stroke (a soft splash and a wash, B190), the anchor's splash and its line running out; and the raft's logs and mast thudding on sand, knocking on each other and splashing in. Each a sound made from numbers (Sound/Noise).
public class DeedSound : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float HalyardShare = DeedRecipes.HalyardShare, SandShare = DeedRecipes.SandShare, CreakShare = DeedRecipes.CreakShare;
    public const float StepLevel = DeedRecipes.StepLevel, WaterLevel = DeedRecipes.WaterLevel, StrokeLevel = DeedRecipes.StrokeLevel, UnderLevel = DeedRecipes.UnderLevel, BubbleLevel = DeedRecipes.BubbleLevel, SailLevel = DeedRecipes.SailLevel, OarLevel = DeedRecipes.OarLevel, AnchorLevel = DeedRecipes.AnchorLevel, DragLevel = DeedRecipes.DragLevel, LogLevel = DeedRecipes.LogLevel;
    public const float WadeShallow = DeedRecipes.WadeShallow, WadeDeep = DeedRecipes.WadeDeep, WadeKnee = DeedRecipes.WadeKnee, WadeWaist = DeedRecipes.WadeWaist, WadeAgain = DeedRecipes.WadeAgain;
    public const float HumShare = DeedRecipes.HumShare;
    public const float Stride = DeedRecipes.Stride, RunStride = DeedRecipes.RunStride, SwimStroke = DeedRecipes.SwimStroke;

    AudioClip[] sand, boards, creak, oar;
    AudioClip[][] wade;
    AudioClip[] bubbles;
    AudioClip into, outOf, stroke, fill, dip, pull, plunge, thud, knock, splash;
    Voice under, flap, halyard, line, drags;

    Vector3 stepFrom;
    Boat stepOn;
    float walked, swum, sloshed = -10f, nextBreath;
    int steps, breaths, strokes;
    bool wasSwimming, wasInAir, wasAboard, known;

    HandsAndFeetHeard heard;

    Boat boat;
    bool wasLuffing;
    float setBefore, strokeBefore, outBefore, stoneBefore;
    float nextBoats;
    System.Collections.Generic.List<Boat> boats = new();

    readonly Dictionary<Loose, (Vector3 at, Vector3 speed, bool wet, float said)> parts = new();
    readonly List<Loose> gone = new();

    void OnEnable()
    {
        if (NewSounds.Ears)
        {
            Eared();
            return;
        }
        sand = Three(DeedRecipes.SandPlayed);
        boards = Three(DeedRecipes.BoardsPlayed);
        creak = Three(DeedRecipes.Creak);
        wade = new[] { Three(DeedRecipes.WadePlayed(0)), Three(DeedRecipes.WadePlayed(1)), Three(DeedRecipes.WadePlayed(2)) };
        into = Noise.Once(DeedRecipes.Into);
        outOf = Noise.Once(DeedRecipes.OutOf);
        stroke = Noise.Once(DeedRecipes.Stroke);
        fill = Noise.Once(DeedRecipes.Fill);
        dip = Noise.Once(DeedRecipes.Dip);
        if (NewSounds.On) oar = Three(DeedRecipes.Oar2);
        pull = Noise.Once(DeedRecipes.Pull);
        plunge = Noise.Once(DeedRecipes.Plunge);
        thud = Noise.Once(DeedRecipes.Thud);
        knock = Noise.Once(DeedRecipes.KnockPlayed);
        splash = Noise.Once(DeedRecipes.Splash);
        under = Voices.Loop("Under", Noise.Loop(DeedRecipes.Under), transform, false);
        bubbles = Three(DeedRecipes.Bubbles);
        flap = Voices.Loop("Sail", Noise.Loop(DeedRecipes.FlapPlayed), transform, true, 2f, 80f);
        halyard = Voices.Loop("Sail", Noise.Loop(DeedRecipes.Halyard), transform, false, 1.5f, 50f);
        line = Voices.Loop("Anchor", Noise.Loop(DeedRecipes.Line), transform, false, 1.5f, 50f);
        drags = Voices.Loop("Anchor", Noise.Loop(DeedRecipes.StoneDrags), transform, false, 4f, AnchorSign.HeardWithin);
        known = false;
    }

    void Eared()
    {
        under = Voices.Loop("Under", null, transform, false);
        line = Voices.Loop("Anchor", null, transform, false, 1.5f, 50f);
        LoopsHeld.Into(under, DeedRecipes.Under, 31);
        LoopsHeld.Into(line, DeedRecipes.Line, 32);
        drags = Voices.Loop("Anchor", null, transform, false, 4f, AnchorSign.HeardWithin);
        LoopsHeld.Into(drags, DeedRecipes.StoneDrags, 33);
        known = false;
        Listens();
    }

    void Listens()
    {
        if (heard != null || !NewSounds.Ears || !TouchSounds.Ready) return;
        heard = new HandsAndFeetHeard();
        heard.Begin();
    }

    static void Say(string group, AudioClip clip, SoundRecipe recipe, Vector3? at, float volume, float pitch = 1f, float near = 2f, float far = 120f)
    {
        if (NewSounds.Ears) OneShots.Play(group, recipe, at, volume, pitch, near, far);
        else Voices.Play(group, clip, at, volume, pitch, near, far);
    }

    public static bool Creaks(int step) => DeedRecipes.Creaks(step);

    static AudioClip[] Three(SoundRecipe[] made)
    {
        var clips = new AudioClip[made.Length];
        for (int i = 0; i < made.Length; i++) clips[i] = Noise.Once(made[i]);
        return clips;
    }

    void OnDisable()
    {
        heard?.End();
        heard = null;
        foreach (var v in new[] { under, flap, halyard, line, drags })
            if (v != null)
            {
                if (v.source != null && v.source.clip != null) Destroy(v.source.clip);
                Voices.Forget(v);
            }
        var all = new List<AudioClip> { into, outOf, stroke, fill, dip, pull, plunge, thud, knock, splash };
        foreach (var set in new[] { sand, boards, creak, bubbles, oar }) if (set != null) all.AddRange(set);
        if (wade != null) foreach (var set in wade) all.AddRange(set);
        foreach (var c in all) if (c != null) Destroy(c);
        parts.Clear();
    }

    void Update()
    {
        using var cost = Cost.Of("DeedSound.Update");
        var cam = Camera.main;
        if (cam == null || under == null) return;
        var ear = cam.transform.position;
        float dt = Mathf.Max(GameClock.Step, 1e-4f);
        Listens();
        Feet(dt);
        heard?.Step(Sailor.Mine, theSea, ear, dt);
        Boats(ear, dt);
        Logs(dt);
    }

    void Feet(float dt)
    {
        var s = Sailor.Mine;
        var sea = theSea;
        if (s == null || !sea.Here)
        {
            Fade(under, 0f, dt);
            return;
        }
        var feet = s.transform.position;
        bool swimming = s.Swimming && !s.Aboard, aboard = s.Aboard, inAir = s.InAir;
        var ears = UnderEar.Now;
        Fade(under, UnderLevel * ears.Amount, dt);
        Breathe(ears);
        if (!known)
        {
            known = true;
            wasSwimming = swimming;
            wasAboard = aboard;
            wasInAir = inAir;
            stepFrom = feet;
            stepOn = s.boat;
            return;
        }
        bool fromOwnFeet = !wasAboard && !wasInAir && !s.Diving;
        if (swimming && !wasSwimming)
        {
            if (!fromOwnFeet) Say("Water", into, DeedRecipes.Into, null, WaterLevel);
            else Slosh(1.2f);
        }
        if (!swimming && wasSwimming)
        {
            if (aboard) Say("Water", outOf, DeedRecipes.OutOf, null, WaterLevel * 0.7f);
            else Slosh(1.2f);
        }

        Vector3 here = s.boat != null ? s.boat.transform.InverseTransformPoint(feet) : feet;
        if (s.boat != stepOn) stepFrom = here;
        stepOn = s.boat;
        var moved = here - stepFrom;
        moved.y = 0f;
        stepFrom = here;
        float way = Mathf.Min(moved.magnitude, 2f);

        if (swimming)
        {
            if (s.HangingOn == null) swum += way;
            if (swum > SwimStroke)
            {
                swum = 0f;
                Say(ears.Under ? "Under" : "Water", stroke, DeedRecipes.Stroke, null, StrokeLevel * (ears.Under ? 0.6f : 1f), 0.9f + 0.1f * (steps++ % 3));
            }
            walked = 0f;
        }
        else if (!NewSounds.Ears && !inAir && s.HangingOn == null)
        {
            float depth = sea.HeightAt(feet) - feet.y;
            var isles = Islands.Instance;
            float ground = TownWalk.GroundOr(feet, isles != null ? isles.HeightAt(new Vector2(feet.x, feet.z)) : -100f);
            bool wading = depth > 0.05f && !aboard;
            var kind = wading ? WadeAt(depth) : aboard || feet.y > ground + 0.2f ? boards : sand;
            float level = StepLevel * (wading ? Mathf.Lerp(WadeShallow, WadeDeep, Mathf.InverseLerp(0.05f, 1.1f, depth)) : kind == sand ? SandShare : 1f);
            float pitch = wading ? 1.05f - 0.15f * Mathf.InverseLerp(0.05f, 1.1f, depth) : 1f;
            if (wasInAir) Voices.Play("Steps", kind[steps++ % 3], null, level * 1.4f, 0.8f * pitch);
            walked += way;
            if (walked > (s.Running ? RunStride : Stride))
            {
                walked = 0f;
                if (kind == boards && Creaks(steps)) Voices.Play("Steps", creak[steps % 3], null, level * CreakShare, pitch);
                int take = DeedRecipes.StepTake(steps);
                float jig = DeedRecipes.StepPitch(steps);
                steps++;
                Voices.Play("Steps", kind[take], null, level * (s.Running ? 1.2f : 1f), pitch * jig);
            }
            swum = 0f;
        }
        wasSwimming = swimming;
        wasAboard = aboard;
        wasInAir = inAir;
    }

    void Breathe(Muffle ears)
    {
        if (!ears.Under)
        {
            nextBreath = GameClock.Time + Muffle.FirstBreath;
            return;
        }
        if (GameClock.Time < nextBreath) return;
        nextBreath = GameClock.Time + Muffle.BreathAfter(breaths);
        Say("Under", bubbles?[breaths % 3], DeedRecipes.Bubbles[breaths % 3], null, BubbleLevel, (0.92f + 0.08f * (breaths % 4)) * Deeper());
        breaths++;
    }

    static float Deeper() => SwumPlace.Now != null && Sailor.Mine is { } s ? Mathf.Max(1f, DeepHearing.BubblePitch(s.Under)) : 1f;

    AudioClip[] WadeAt(float depth) => wade[depth < WadeKnee ? 0 : depth < WadeWaist ? 1 : 2];

    void Slosh(float louder)
    {
        if (GameClock.Time - sloshed < WadeAgain) return;
        sloshed = GameClock.Time;
        if (NewSounds.Ears)
        {
            heard?.Slosh(louder);
            return;
        }
        Voices.Play("Steps", wade[2][steps++ % 3], null, StepLevel * WadeDeep * louder, 0.85f);
    }

    void Boats(Vector3 ear, float dt)
    {
        if (GameClock.Reached(nextBoats))
        {
            nextBoats = GameClock.Next(1f);
            boats = Every<Boat>.All;
        }
        Boat near = null;
        float best = 60f * 60f;
        foreach (var b in boats)
        {
            if (b == null || b.Stowed || b.LashedTo != null) continue;
            float d = (b.transform.position - ear).sqrMagnitude;
            if (d < best) { best = d; near = b; }
        }
        if (near != boat)
        {
            boat = near;
            if (boat != null)
            {
                wasLuffing = boat.Sail != null && boat.Sail.Luffing;
                setBefore = boat.Sail != null ? boat.Sail.set : 0f;
                strokeBefore = boat.Rowing.ShownStroke;
                outBefore = boat.Anchor != null ? boat.Anchor.Out : 0f;
                stoneBefore = boat.Anchor != null ? boat.Anchor.Stone.y : 0f;
            }
        }
        if (boat == null)
        {
            Fade(flap, 0f, dt);
            Fade(halyard, 0f, dt);
            Fade(line, 0f, dt);
            Fade(drags, 0f, dt);
            return;
        }
        var t = boat.transform;
        var sail = boat.Sail;
        bool rigged = sail != null && sail.area > 0f && !boat.Rig.MastBroken;
        if (rigged)
        {
            var mast = t.TransformPoint(new Vector3(0f, 1.6f, boat.design.mastForward));
            if (flap != null) flap.source.transform.position = mast;
            float air = sail.ApparentWind.magnitude;
            bool luffing = sail.Luffing;
            Fade(flap, luffing ? SailLevel * Mathf.Clamp01(air / 8f) * sail.set : 0f, dt);
            if (flap != null) flap.source.pitch = 0.8f + Mathf.Clamp01(air / 12f) * 0.5f;
            if (!NewSounds.Ears && wasLuffing && !luffing && sail.set > 0.3f && air > 2f)
                Voices.Play("Sail", fill, mast, SailLevel * Mathf.Clamp01(air / 7f), 1f, 2f, 80f);
            wasLuffing = luffing;
            float hauled = Mathf.Abs(sail.set - setBefore) / dt;
            setBefore = sail.set;
            if (halyard != null) halyard.source.transform.position = t.TransformPoint(new Vector3(0f, 0.8f, boat.design.mastForward));
            Fade(halyard, hauled > 0.05f ? SailLevel * HalyardShare : 0f, dt);
            if (halyard != null) halyard.source.pitch = 0.9f + Mathf.Clamp01(hauled) * 0.2f;
        }
        else
        {
            Fade(flap, 0f, dt);
            Fade(halyard, 0f, dt);
        }

        heard?.Told(boat);
        var oars = boat.Oars;
        if (oars != null && oars.rowers > 0)
        {
            float now = boat.Rowing.ShownStroke;
            bool rowing = Mathf.Abs(oars.port) > 0.01f || Mathf.Abs(oars.starboard) > 0.01f;
            if (rowing)
            {
                float wide = oars.beam + 0.9f;
                for (int side = 0; side < 2; side++)
                {
                    float effort = Mathf.Abs(side == 0 ? oars.port : oars.starboard);
                    if (effort < 0.01f) continue;
                    var at = t.TransformPoint(new Vector3(side == 0 ? -wide : wide, 0f, oars.forward));
                    at.y = theSea.Here ? theSea.Level : at.y;
                    bool caught = now < strokeBefore - 0.5f || strokeBefore == 0f && now > 0f;
                    if (NewSounds.Ears)
                    {
                        if (caught) heard?.Rowed(boat, strokes, oars.period, side, at, effort);
                        continue;
                    }
                    if (caught && oar != null)
                        Voices.Play("Oars", oar[DeedRecipes.OarTake(strokes, side)], at, OarLevel * DeedRecipes.OarLoud(strokes, side) * Mathf.Lerp(0.6f, 1f, effort), DeedRecipes.OarPitch(strokes, side), 1.5f, 60f);
                    else if (caught)
                        Voices.Play("Oars", dip, at, OarLevel * Mathf.Lerp(0.6f, 1f, effort), 0.95f + 0.1f * side, 1.5f, 60f);
                    if (oar == null && strokeBefore < 0.12f && now >= 0.12f)
                        Voices.Play("Oars", pull, at, OarLevel * 0.7f * Mathf.Lerp(0.6f, 1f, effort), 0.95f + 0.1f * side, 1.5f, 60f);
                }
            }
            if (!rowing && heard != null) strokes = 0;
            else if (now < strokeBefore - 0.5f) strokes++;
            strokeBefore = now;
        }

        var anchor = boat.Anchor;
        if (anchor != null)
        {
            float level = theSea.HeightAt(anchor.Stone);
            float stone = anchor.Stone.y;
            if (anchor.Out > 0f && outBefore > 0f && stoneBefore > level && stone <= level)
                Say("Anchor", plunge, DeedRecipes.Plunge, anchor.Stone, AnchorLevel, 1f, 2f, 90f);
            float running = Mathf.Abs(anchor.Out - outBefore) / dt;
            line.source.transform.position = t.TransformPoint(anchor.cleat);
            Fade(line, running > 0.3f ? AnchorLevel * 0.6f * Mathf.Clamp01(running / 3f) : 0f, dt);
            line.source.pitch = 0.8f + Mathf.Clamp01(running / 5f) * 0.4f;
            outBefore = anchor.Out;
            stoneBefore = stone;
            float scrapes = boat.Gear.StoneSays.Scrape;
            drags.source.transform.position = line.source.transform.position;
            Fade(drags, DragLevel * scrapes, dt);
            drags.source.pitch = 0.85f + 0.25f * scrapes;
        }
        else
        {
            Fade(line, 0f, dt);
            Fade(drags, 0f, dt);
        }
    }

    void Logs(float dt)
    {
        var things = LooseThings.Instance;
        var sea = theSea;
        if (things == null || !sea.Here) return;
        gone.Clear();
        foreach (var k in parts.Keys) if (k == null || !k.Part || k.State != LooseState.Free) gone.Add(k);
        foreach (var k in gone) parts.Remove(k);
        float now = GameClock.Time;
        foreach (var x in things.All)
        {
            if (x == null || !x.Part || x.State != LooseState.Free) continue;
            var at = x.transform.position;
            bool wet = sea.HeightAt(at) > at.y - 0.05f;
            if (!parts.TryGetValue(x, out var was))
            {
                parts[x] = (at, Vector3.zero, wet, now);
                continue;
            }
            var speed = (at - was.at) / dt;
            float lost = was.speed.magnitude - speed.magnitude;
            float said = was.said;
            if (now - said > 0.25f)
            {
                if (wet && !was.wet && was.speed.y < -0.8f)
                {
                    Say("Logs", splash, DeedRecipes.Splash, at, LogLevel * Mathf.Clamp01(-was.speed.y / 4f), 1f, 2f, 80f);
                    said = now;
                }
                else if (!wet && lost > 1.2f && was.speed.magnitude > 1.5f)
                {
                    bool onAnother = false;
                    foreach (var y in things.All)
                        if (y != null && y != x && y.Part && (y.transform.position - at).magnitude < 0.8f) onAnother = true;
                    Say("Logs", onAnother ? knock : thud, onAnother ? DeedRecipes.KnockPlayed : DeedRecipes.Thud, at, LogLevel * Mathf.Clamp01(lost / 4f), 0.9f + 0.1f * (x.Id % 3), 2f, 80f);
                    said = now;
                }
            }
            parts[x] = (at, speed, wet, said);
        }
    }

    static void Fade(Voice v, float to, float dt)
    {
        if (v == null) return;
        float k = 1f - Mathf.Exp(-dt / 0.12f);
        v.source.volume = Mathf.Lerp(v.source.volume, Mathf.Clamp01(to) * Truly.Share(v.group), k);
    }
}
