using System.Collections.Generic;
using UnityEngine;

// What this machine's player hears of hands and feet (223, -ears), DeedSound's Unity side of the plain rules: one's own steps by what is under them (StepsGait, StepsHeard), hands by what they take, haul and let go (Touches), breath, cold and cloak (BodyHeard), crew mates' and villagers' steps where they are (WalkersHeard, #1437), oars (RowingHeard) and a hull's touch (HullsHeard, #1415).
public sealed class HandsAndFeetHeard
{
    readonly List<TouchLaid> laid = new();
    readonly StepsGait gait = new();
    readonly BodyHeard body = new();
    readonly WalkersHeard walkers = new();
    readonly List<(int id, Vector3 at)> people = new();
    readonly Handle[] held = new Handle[2];
    readonly Loose[] carried = new Loose[2];
    readonly List<(Loose thing, float until, Vector3 at, float fell)> dropped = new();
    readonly Dictionary<Boat, Struck> struck = new();
    readonly WoodVoices.Heard[] leaves = new WoodVoices.Heard[WoodVoices.Count];

    sealed class Struck
    {
        public float at = -10f, hard, scraped = -10f, told = -100f;
        public HullMeets what;
    }

    ISea sea;
    Vector3 feetWere;
    Boat stoodOn;
    bool known;
    float hauled, hauledAt, ran;
    int count, ropes, blows, oars, wades;

    public void Begin() => HullTouched.Heard += Touched;

    public void End()
    {
        HullTouched.Heard -= Touched;
        Walkers.Heard = false;
    }

    void Play(string group, float volume) => TouchSounds.Play(group, laid, null, volume);

    void PlayAt(string group, Vector3 at, float volume, float near, float far) => TouchSounds.Play(group, laid, at, volume, 1f, near, far);

    public void Step(Sailor s, ISea theSea, Vector3 ear, float dt)
    {
        sea = theSea;
        Others(ear, dt);
        if (s == null || !sea.Here) return;
        var here = s.boat != null ? s.boat.transform.InverseTransformPoint(s.transform.position) : s.transform.position;
        if (!known || s.boat != stoodOn || (here - feetWere).sqrMagnitude > 9f)
        {
            known = true;
            stoodOn = s.boat;
            feetWere = here;
            gait.Rested();
        }
        var moved = here - feetWere;
        feetWere = here;
        float up = moved.y;
        moved.y = 0f;
        bool climbs = s.OnALadder || s.OnATownLadder;
        if (s.InAir) gait.Falls = Mathf.Max(0f, -up / dt);
        else if (s.Swimming) gait.Rested();
        else if (climbs) Climbs(s, up);
        else if (s.HangingOn == null) Walks(s, moved.magnitude, up, dt);
        Body(s, climbs, ear, dt);
        Hands(s, dt);
        Dropped();
    }

    void Climbs(Sailor s, float up)
    {
        if (!gait.Climbs(up)) return;
        laid.Clear();
        StepsHeard.Lay(laid, new Footfall { on = FootOn.Rung, speed = 1f, kilos = Kilos(), count = count });
        if (count % 2 == 0) Touches.TakeHold(laid, TouchStuff.Oak, 2f, 0.5f, count);
        count++;
        Play("Steps", TouchLevels.Steps);
    }

    void Walks(Sailor s, float way, float up, float dt)
    {
        bool lands = gait.Lands(out float drop);
        bool steps = gait.Goes(dt, way, up, s.Yaw, out float speed);
        if (!lands && !steps) return;
        var feet = s.transform.position;
        var under = On(feet, s.Aboard, out float depth);
        var f = new Footfall { on = under, speed = speed, turning = gait.Turning, kilos = Kilos(), drop = lands ? drop : Mathf.Min(gait.Sinking, StepsHeard.LandsFrom), depth = depth, count = count++ };
        var on = s.boat != null ? feetWere : feet;
        if (s.boat != null) f.beam = StepsHeard.OverBeam(on.z);
        f.creak = StepsHeard.CreakOf(s.boat != null ? s.boat.design.name.Length : 0, new Vector2(on.x, on.z));
        laid.Clear();
        StepsHeard.Lay(laid, f);
        if (speed > StepsHeard.Runs * 0.7f) laid.Add(new TouchLaid(TouchSet.ClothRub, TouchMixer.Take(TouchSet.ClothRub, count), 0.08f, TouchLevels.Clothes / TouchLevels.Steps, 1.1f, 2600f, FootPart.Whole, 0.3f));
        Play("Steps", TouchLevels.Steps);
    }

    public void Slosh(float louder)
    {
        laid.Clear();
        StepsHeard.Lay(laid, new Footfall { on = FootOn.Wade, depth = 1f, speed = 1.6f * louder, count = wades++ });
        Play("Steps", TouchLevels.Steps);
    }

    static FootOn? Said(Vector3 feet) => TownHeard.Under(feet) switch { TownHeard.Footing.Rock => FootOn.Rock, TownHeard.Footing.Boards => FootOn.Floor, TownHeard.Footing.OverNothing => FootOn.Deck, _ => null };

    FootOn On(Vector3 feet, bool aboard, out float depth)
    {
        depth = 0f;
        if (aboard) return FootOn.Deck;
        depth = sea.HeightAt(feet) - feet.y;
        if (depth > 0.05f) return FootOn.Wade;
        var isles = Islands.Instance;
        var flat = new Vector2(feet.x, feet.z);
        if (Said(feet) is { } said) return said;
        if (PlankPlaces.On && PlankWalkStep.Here is { } planks && planks.OnBoards(feet)) return FootOn.Deck;
        float ground = TownWalk.GroundOr(feet, isles != null ? isles.HeightAt(flat) : -100f);
        if (feet.y > ground + 0.2f) return ground < sea.Level ? FootOn.Deck : FootOn.Floor;
        if (TownWalk.At(feet) || isles == null || isles.PlanAt(flat) is not { } plan) return FootOn.Earth;
        var local = flat - plan.centre;
        plan.Shape(flat, out float coral, out float rock, out _);
        if (rock > 0.4f) return FootOn.Rock;
        if (coral > 0.3f) return FootOn.Shingle;
        if (LandLook.SandOn(plan, local, feet.y, 0.95f) > 0.5f) return depth > -0.35f ? FootOn.WetSand : FootOn.Sand;
        if (IslandPlantsStep.WoodNear(isles, flat, out var on) is { } wood)
        {
            wood.At(flat - on.plan.centre, 5f, leaves);
            if (leaves[(int)WoodVoices.Voice.Leaves].loud > LitterFrom) return FootOn.Leaves;
        }
        return FootOn.Grass;
    }

    public const float LitterFrom = 0.25f, RopeOfTheSail = 3f;

    float Kilos()
    {
        float kilos = 0f;
        foreach (var x in carried) if (x != null) kilos += x.Mass;
        return kilos;
    }

    void Body(Sailor s, bool climbs, Vector3 ear, float dt)
    {
        var sky = SkyInScene.Handed.InScene;
        var scene = sea.InScene;
        float wind = scene != null ? (scene.weather.Wind * scene.Gust(ear)).magnitude * (1f - SeaSound.Sheltered) : 0f;
        float rain = sky != null ? Mathf.Max(sky.Here.Rain, sky.Here.rainSheet) * (1f - SeaSound.Sheltered) : 0f;
        body.Step(dt, s.Running && gait.Speed > 1f, climbs && s.Moving.sqrMagnitude > 0.05f, s.Swimming && s.Moving.sqrMagnitude > 0.05f, rain * Mathf.InverseLerp(3f, 15f, wind));
        if (UnderEar.Now.Under) return;
        laid.Clear();
        if (body.Breathes(laid)) Play("Body", TouchLevels.Breath);
        laid.Clear();
        if (body.Shivers(laid)) Play("Body", TouchLevels.Breath);
        laid.Clear();
        if (!s.Swimming && body.Pulled(laid, wind)) Play("Body", TouchLevels.Cloak);
    }

    void Hands(Sailor s, float dt)
    {
        var things = LooseThings.Instance;
        for (int i = 0; i < 2; i++)
        {
            var grip = s.Holding[i];
            if (grip != held[i])
            {
                if (held[i] != null) Leaves(HeldStuffs.Of(held[i].grip).stuff);
                if (grip != null) Takes(grip.grip == Grip.Oar, HeldStuffs.Of(grip.grip));
                held[i] = grip;
            }
            var thing = things != null ? things.InHand(i) : null;
            if (thing == carried[i]) continue;
            if (carried[i] != null && carried[i] != thing) dropped.Add((carried[i], GameClock.Time + 4f, carried[i].transform.position, 0f));
            if (thing != null) Takes(false, HeldStuffs.Of(thing.Kind));
            carried[i] = thing;
        }
        Ropes(s, dt);
    }

    void Takes(bool oar, (TouchStuff stuff, float kilos) what)
    {
        laid.Clear();
        if (oar) Touches.OarTaken(laid, count++);
        else Touches.TakeHold(laid, what.stuff, what.kilos, 0.9f, count++);
        Play("Hands", TouchLevels.Hands);
    }

    void Leaves(TouchStuff stuff)
    {
        laid.Clear();
        Touches.LetGo(laid, stuff, count++);
        Play("Hands", TouchLevels.Hands);
    }

    void Ropes(Sailor s, float dt)
    {
        float worked = float.NaN;
        foreach (var h in s.Holding)
        {
            if (h == null || h.Boat == null) continue;
            var sail = h.grip is Grip.Halyard or Grip.Sheet ? h.Boat.SailOf(h.side) : null;
            if (h.grip == Grip.Halyard && sail != null) worked = sail.set * RopeOfTheSail;
            else if (h.grip == Grip.Sheet && sail != null) worked = sail.sheet * 0.04f;
            else if (h.grip == Grip.Anchor && h.Boat.Anchor != null) worked = -h.Boat.Anchor.Out;
        }
        float by = float.IsNaN(worked) || float.IsNaN(hauled) ? 0f : (worked - hauled) / dt;
        hauled = worked;
        ran = Mathf.Lerp(ran, by, 1f - Mathf.Exp(-dt / 0.1f));
        if (Mathf.Abs(ran) < 0.05f || GameClock.Time < hauledAt) return;
        laid.Clear();
        bool runs = ran < -1.2f;
        if (runs) Touches.RopeRuns(laid, Mathf.Clamp(-0.6f * ran, 0.4f, 2f), 0.6f, ropes);
        else Touches.Hauled(laid, Mathf.Clamp01(Mathf.Abs(ran)), ropes);
        hauledAt = GameClock.Time + (runs ? 0.5f : Touches.HaulEach * (1f + 0.1f * TouchMixer.Jig(ropes, 701)));
        ropes++;
        Play("Hands", TouchLevels.Hands);
    }

    void Dropped()
    {
        for (int i = dropped.Count - 1; i >= 0; i--)
        {
            var (thing, until, was, fall) = dropped[i];
            if (thing == null || thing.State == LooseState.Held || thing.Part || GameClock.Time > until)
            {
                dropped.RemoveAt(i);
                continue;
            }
            var at = thing.transform.position;
            float now = (at - was).magnitude / Mathf.Max(GameClock.Step, 1e-3f);
            bool rests = thing.State != LooseState.Free || fall > 0.4f && now < 0.5f * fall;
            if (!rests)
            {
                dropped[i] = (thing, until, at, Mathf.Max(now, 0.8f * fall));
                continue;
            }
            dropped.RemoveAt(i);
            var (stuff, _) = HeldStuffs.Of(thing.Kind);
            var on = thing.State == LooseState.Free ? On(at, false, out _) : FootOn.Deck;
            if (on == FootOn.Wade) continue;
            laid.Clear();
            Touches.SetDown(laid, stuff, Mathf.Max(thing.Mass, 0.2f), HandStuffs.Under(on), Mathf.Clamp(fall, 0.5f, 5f), count++);
            PlayAt("Hands", at, TouchLevels.Hands, 1.5f, 30f);
        }
    }

    void Others(Vector3 ear, float dt)
    {
        Walkers.Heard = true;
        Walkers.Taken(people);
        walkers.Begin();
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && !c.IsOwner && !c.InWater && c is IMate mate)
            {
                bool aboard = mate.OnBoat != null;
                var feet = aboard ? mate.Place : c.Feet;
                var place = aboard ? mate.OnBoat.transform.TransformPoint(feet) : feet;
                walkers.Is(-1 - c.Who, feet, place, aboard ? FootOn.Deck : UnderOther(place), ear, dt);
            }
        foreach (var (id, at) in people) walkers.Is(id, at, at, UnderOther(at), ear, dt);
        bool shuffles = walkers.End(dt);
        foreach (var w in walkers.All)
        {
            if (!w.due || !w.clear) continue;
            laid.Clear();
            StepsHeard.Lay(laid, new Footfall { on = w.on, speed = w.speed, count = w.steps + 37 * (w.id & 63) });
            PlayAt("Others", w.place, TouchLevels.Others, TouchLevels.OthersNear, TouchLevels.OthersFar);
        }
        if (!shuffles) return;
        laid.Clear();
        walkers.Shuffle(laid);
        PlayAt("Others", walkers.RestAt, TouchLevels.Shuffle, TouchLevels.OthersNear, TouchLevels.OthersFar);
    }

    FootOn UnderOther(Vector3 at)
    {
        if (sea == null || !sea.Here) return FootOn.Earth;
        var isles = Islands.Instance;
        var flat = new Vector2(at.x, at.z);
        if (Said(at) is { } said) return said;
        float ground = TownWalk.GroundOr(at, isles != null ? isles.HeightAt(flat) : -100f);
        if (at.y > ground + 0.2f) return ground < sea.Level ? FootOn.Deck : FootOn.Floor;
        if (TownWalk.At(at) || isles == null || isles.PlanAt(flat) is not { } plan) return FootOn.Earth;
        return LandLook.SandOn(plan, flat - plan.centre, at.y, 0.95f) > 0.5f ? FootOn.Sand : FootOn.Earth;
    }

    public void Rowed(Boat boat, int stroke, float period, int side, Vector3 at, float effort)
    {
        int rowing = 0;
        foreach (var c in boat.Crew) if (Mathf.Abs(c.OarPort) > 0.01f || Mathf.Abs(c.OarStarboard) > 0.01f) rowing++;
        float apart = rowing > 1 ? RowingHeard.Apart(stroke, side) : side * RowingHeard.ApartAtLast;
        laid.Clear();
        RowingHeard.Stroke(laid, oars++, period, effort, boat.design.carved, apart);
        PlayAt("Oars", at, TouchLevels.Strokes, TouchLevels.OarsNear, TouchLevels.OarsFar);
    }

    void Touched(Boat boat, Collision hit)
    {
        if (hit.contactCount == 0 || sea == null) return;
        var other = hit.rigidbody != null ? hit.rigidbody.GetComponent<Boat>() : null;
        if (hit.rigidbody != null && other == null && !hit.rigidbody.isKinematic) return;
        if (other != null && struck.TryGetValue(other, out var theirs) && GameClock.Time - theirs.at < 0.1f) return;
        if (!struck.TryGetValue(boat, out var last)) struck[boat] = last = new Struck();
        var contact = hit.GetContact(0);
        float closing = Mathf.Abs(Vector3.Dot(hit.relativeVelocity, contact.normal)), slides = Vector3.ProjectOnPlane(hit.relativeVelocity, contact.normal).magnitude;
        float now = GameClock.Time, since = now - last.at, tonnes = boat.Body != null ? boat.Body.mass / 1000f : 1f;
        bool blow = HullsHeard.Strikes(closing, since, last.hard, tonnes), scrape = !blow && slides > HullsHeard.ScrapesFrom && now - last.scraped > HullsHeard.ScrapeEach && since > 0.2f;
        if (!blow && !scrape) return;
        last.what = What(hit, other, contact.point);
        laid.Clear();
        if (blow)
        {
            last.at = now;
            last.hard = HullsHeard.Hard(closing, tonnes);
            HullsHeard.Struck(laid, last.what, closing, tonnes, blows++);
        }
        else HullsHeard.Slid(laid, last.what, slides, tonnes, blows++);
        last.scraped = now;
        PlayAt("Hulls", contact.point, TouchLevels.Hulls, TouchLevels.HullsNear, HullsHeard.Reach(blow ? last.hard : 0.3f));
    }

    static HullMeets What(Collision hit, Boat other, Vector3 at)
    {
        if (other != null) return HullMeets.Hull;
        var isles = Islands.Instance;
        if (HullTouched.OnIce(hit)) return HullMeets.Rock;
        if (isles == null || !isles.IsGround(hit.collider)) return HullMeets.Dock;
        var flat = new Vector2(at.x, at.z);
        if (isles.PlanAt(flat) is not { } plan) return HullMeets.Rock;
        plan.Shape(flat, out float coral, out float rock, out _);
        return Mathf.Max(coral, rock) > 0.4f ? HullMeets.Rock : HullMeets.Sand;
    }

    public void Told(Boat boat)
    {
        if (boat == null || !boat.remote) return;
        if (!struck.TryGetValue(boat, out var last)) struck[boat] = last = new Struck { told = boat.Afloat.StruckAt };
        if (boat.Afloat.StruckAt <= last.told) return;
        last.told = boat.Afloat.StruckAt;
        laid.Clear();
        HullsHeard.Struck(laid, HullMeets.Sand, boat.Afloat.StruckBy, 1f, blows++);
        PlayAt("Hulls", boat.transform.position, TouchLevels.Hulls, TouchLevels.HullsNear, HullsHeard.Reach(HullsHeard.Hard(boat.Afloat.StruckBy, 1f)));
    }
}
