using System.Collections.Generic;
using UnityEngine;

// The last boat in play (-last-boat, off), beside home's people (VillagePeople), and the night that waits for whoever is at the evening's doings (NightWaits), the hens' too: hands LastBoat every light one can carry that burns (a torch, a lidded lamp, the camp's lamp) and the old woman's; the machine that keeps the world decides and tells what changed, and again every few seconds for whoever comes late. Draws his canoe, his small light and the lamp on its stake, seats him in it, and lets him be heard. One day's people follow another at midnight, so how it stands is kept between them (LastBoatKept).
public sealed class LastBoatInPlay
{
    public const float TellsAgainEvery = 3f, HensWithin = 60f, Draught = 0.13f, Long = 4.6f, LampGlows = 0.05f, SmallestSeen = 0.0024f, HisReach = 9f, HisBright = 1.4f, StakeThick = 0.035f, StrokeLoud = 0.35f, StrokeNear = 9f, StrokeFar = 150f, KnockLoud = 0.5f;

    readonly Transform root;
    readonly Material glass, wood;
    readonly NightWaits night = new();
    readonly List<BoatLamp> lamps = new();
    readonly List<Vector2> feet = new(), feetWere = new();
    readonly MaterialPropertyBlock tint = new();
    readonly System.Action<string> hears;
    LastBoatHome home;
    Transform canoe, stake, hisLamp, herLamp;
    Light hisLight, herLight;
    HumMouth mouth;
    string told;
    float nextTell;
    double last = double.NaN, tick = double.NaN, heardTo = double.NaN;
    int calls;
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor"), BaseId = Shader.PropertyToID("_BaseColor");

    public bool Again { get; private set; }

    public LastBoatInPlay(Transform under)
    {
        root = new GameObject("The last boat").transform;
        root.SetParent(under, false);
        glass = KitDrawn.Material(CityLooks.LampGlass);
        wood = KitDrawn.Material(CityLooks.DarkWood);
        Shared.LateBoat.told = hears = text => told = text;
    }

    public void Dispose()
    {
        if (Shared.LateBoat.told == hears) Shared.LateBoat.told = null;
        LaysTheNight();
        if (root != null) Object.Destroy(root.gameObject);
    }

    public static bool Wanted => LastBoatSwitch.On || FirstEvening.On;

    public static LastBoatSaid Standing => LastBoatSaid.Read(LastBoatKept.Now.Saved) ?? new LastBoatSaid();

    public void Lives(LastBoatHome with)
    {
        home = with;
        Again = false;
        if (home == null) return;
        home.rule.said = LastBoatKept.Now.said;
        mouth = null;
    }

    public void Step(double world, float t, VillageBeasts beasts)
    {
        Hears();
        float seconds = double.IsNaN(last) || world < last ? 0f : (float)(world - last);
        last = world;
        Crew();
        if (home != null) Boat(world, t);
        if (Shared.Keeper) Night(seconds, beasts);
        if (home == null) return;
        Shown(world, t);
        Heard(world);
        var said = home.rule.said;
        if (!Shared.Keeper || !Shared.Joined || !Shared.Together || said.evening == LastEvening.Not || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(TellsAgainEvery);
        Shared.Send.LastBoatText(said.Text);
    }

    void Hears()
    {
        if (LastBoatKept.Now.loaded != null)
        {
            LastBoatKept.Now.said = Standing;
            LastBoatKept.Now.loaded = null;
            night.Laid();
            Again = LastBoatSwitch.On;
        }
        if (told != null && !Shared.Keeper && LastBoatSaid.Read(told) is { } said)
        {
            Again |= said.evening == LastEvening.Out && LastBoatKept.Now.said.evening != LastEvening.Out && home != null && said.day != home.alive.day;
            LastBoatKept.Now.said = said;
        }
        told = null;
        if (home != null) home.rule.said = LastBoatKept.Now.said;
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    void Crew()
    {
        feetWere.Clear();
        feetWere.AddRange(feet);
        feet.Clear();
        foreach (var mate in Crews.Shared)
            if (Crews.Alive(mate) && mate.IsSpawned) feet.Add(Flat(mate.Feet));
        if (feet.Count == 0 && Crews.Here is { } here) feet.Add(Flat(here.transform.position));
        if (feet.Count != feetWere.Count) return;
        float moved = GameClock.Step * NightWaits.Moves;
        for (int i = 0; i < feet.Count; i++)
            if ((feet[i] - feetWere[i]).magnitude > moved) night.Stirred();
    }

    bool Any(System.Func<Vector2, bool> near) => feet.Exists(f => near(f));

    void Boat(double world, float t)
    {
        double now = System.Math.Floor(world / LastBoat.Tick);
        if (now != tick && Shared.Keeper)
        {
            tick = now;
            Lit(t);
            float hour = home.alive.HourAt(t);
            bool fair = !home.alive.WetAt(hour) && !HensKept.Now.said.Shown;
            if (home.rule.Step(world, home.alive.day, hour, fair, home.Dawn(world, t), Any(home.Near), lamps)) nextTell = 0f;
        }
        LastBoatKept.Now.said = home.rule.said;
        home.Step(world, t);
    }

    void Lit(float t)
    {
        lamps.Clear();
        home.Lamps(t, lamps);
        float level = SkyFaces.SeaLevel;
        void Burns(Vector3 at) => lamps.Add(new BoatLamp { at = Flat(at), high = at.y - level });
        foreach (var torch in Torch.All)
            if (torch != null && torch.Burning) Burns(torch.Head);
        foreach (var lamp in LidLamp.All)
            if (lamp != null && lamp.Shows) Burns(lamp.FlameAt);
        if (LooseThings.Instance is { } things && things.Find(FirstLamp.Id) is { } camps && camps.State != LooseState.Used) Burns(camps.transform.position);
    }

    void Night(float seconds, VillageBeasts beasts)
    {
        var sky = SkyInScene.Handed.InScene;
        if (sky == null || !sky.dayByClock) return;
        bool hens = beasts?.HensOut is { Going: true } out_ && Any(f => (f - out_.foot).magnitude < HensWithin), boat = home != null && home.rule.said.Out && Any(home.Near), going = hens || boat;
        float hour = sky.HourAt(GameClock.World);
        float held = night.Step(seconds, hour, going, Pace.Settings.DaySeconds);
        if (held > 0f)
        {
            beasts?.EveningWaits(held);
            if (home != null && home.rule.said.Out) home.rule.Waits(held);
        }
        sky.NightWaits = night.Behind;
        if (night.Done(hour, going)) LaysTheNight();
    }

    void LaysTheNight()
    {
        var sky = SkyInScene.Handed.InScene;
        if (sky == null || night.Behind == 0f) return;
        sky.NightWaits = 0f;
        sky.HourShift += night.Laid();
    }

    Vector3 Afloat(double world, out float facing)
    {
        var said = home.rule.said;
        var at = said.At(world);
        facing = said.Facing(world) * Mathf.Rad2Deg;
        float ground = home.water.height(at), level = SkyFaces.SeaLevel;
        var on = new Vector3(at.x, level, at.y);
        on.y = Mathf.Max(SeaInScene.Handed.Here ? SeaInScene.Handed.HeightAt(on) : level, level + ground + Draught) - Draught;
        return on;
    }

    public LiveNow Seated(int person, LiveNow n)
    {
        if (person != HomeCast.Neth || home == null || !home.rule.said.Out) return n;
        double world = GameClock.World;
        var said = home.rule.said;
        var at = Afloat(world, out float facing);
        bool paddles = LastBoatSigns.StrokeEvery(said, world) > 0f;
        var post = new LivePost { at = at + Vector3.up * 0.1f, posture = paddles ? Posture.Squat : Posture.Floor, place = "his canoe", acts = new[] { paddles ? "digging" : "holding it out" }, speaks = false };
        var act = VillageLife.ActFor(post.acts[0], post.posture);
        return new LiveNow { seen = act != null, at = post.at, turn = facing, act = act, actTime = (float)(world % 600.0), share = 1f, stay = new LiveStay { from = 0f, to = float.PositiveInfinity, post = post } };
    }

    void Shown(double world, float t)
    {
        var said = home.rule.said;
        bool there = said.evening is LastEvening.Out or LastEvening.In || said.evening == LastEvening.Over && said.day + 1 >= home.alive.day && said.does == BoatDoes.Ashore, lit = said.Out, stands = home.LampStands(t);
        if (there && canoe == null) Makes();
        if (canoe != null && canoe.gameObject.activeSelf != there) canoe.gameObject.SetActive(there);
        if (there)
        {
            var at = Afloat(world, out float facing);
            var turn = Quaternion.Euler(0f, facing, 0f);
            canoe.SetPositionAndRotation(at, turn);
            var held = at + turn * new Vector3(LastBoatSigns.Swing(said, world), LastBoatSigns.Lifted(said, world), 0.5f);
            Lamp(ref hisLamp, ref hisLight, "His light", held, lit, LastBoatSigns.Bright(said, world));
        }
        else if (hisLamp != null) Lamp(ref hisLamp, ref hisLight, "His light", hisLamp.position, false, 0f);
        if (!stands && herLamp == null) return;
        var lamp = home.LampAt + Vector3.up * SkyFaces.SeaLevel;
        Lamp(ref herLamp, ref herLight, "The lamp on its stake", lamp, stands, 1f);
        if (stake == null) stake = KitDrawn.Post(root, lamp - Vector3.up * (LastBoatHome.StakeHigh + 0.3f), lamp - Vector3.up * 0.08f, StakeThick, wood);
        if (stake.gameObject.activeSelf != stands) stake.gameObject.SetActive(stands);
    }

    void Makes()
    {
        var r = KitRecipe.Made("plain", "the last boat", Long, 1f);
        HomeParts.Canoe(r, Vector3.zero, 0f, Long, home.alive.plan.site.seed, null);
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        canoe = KitDrawn.Draw(root, "His canoe", mesh, false);
    }

    void Lamp(ref Transform lamp, ref Light light, string name, Vector3 at, bool lit, float bright)
    {
        if (lamp == null)
        {
            if (!lit) return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            lamp = go.transform;
            lamp.SetParent(root, false);
            var drawn = go.GetComponent<MeshRenderer>();
            drawn.sharedMaterial = glass;
            drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            light = new GameObject("Its light").AddComponent<Light>();
            light.transform.SetParent(root, false);
            light.type = LightType.Point;
            light.color = LidLamp.Light;
            light.range = HisReach;
            light.shadows = LightShadows.None;
        }
        if (lamp.gameObject.activeSelf != lit) lamp.gameObject.SetActive(lit);
        if (light.enabled != lit) light.enabled = lit;
        if (!lit) return;
        var cam = Camera.main;
        float metres = cam != null ? (at - cam.transform.position).magnitude : 0f;
        lamp.position = light.transform.position = at;
        lamp.localScale = Vector3.one * Mathf.Max(LampGlows * 2f, metres * SmallestSeen);
        light.intensity = HisBright * bright;
        tint.SetColor(BaseId, LidLamp.Light);
        tint.SetColor(EmissionId, LidLamp.Light * (LidLamp.PaneGlows * bright));
        lamp.GetComponent<MeshRenderer>().SetPropertyBlock(tint);
    }

    void Heard(double world)
    {
        double was = heardTo;
        heardTo = world;
        var said = home.rule.said;
        if (double.IsNaN(was) || world <= was || world - was > 2.0 || Camera.main is not { } cam) return;
        var ear = cam.transform.position;
        if (LastBoatSigns.Strokes(said, was, world)) Sounds.Once("Oar: dip", Afloat(world, out _), StrokeLoud, 0.95f, StrokeNear, StrokeFar);
        if (said.does == BoatDoes.Ashore && was < said.doing) HeardHere.Play(new HeardThing { name = HeardHere.Canoe, at = Afloat(world, out _), loud = KnockLoud, pitch = 0.9f }, ear);
        var call = LastBoatSigns.Calls(said, was, world);
        if (call == BoatCall.None) return;
        mouth ??= TalkHum.MouthOf(home.alive.Folk.people[HomeCast.Neth], home.alive.life.people[HomeCast.Neth].row);
        Hums.Said(new HumLine { notes = LastBoatVoice.Notes(call), mouth = mouth, moment = ++calls, carries = LastBoatVoice.Carries }, () => Afloat(GameClock.World, out _) + Vector3.up);
    }
}
