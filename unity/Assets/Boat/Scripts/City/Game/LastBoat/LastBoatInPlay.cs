using System.Collections.Generic;
using UnityEngine;

// The last boat in play (-last-boat, off), beside home's people (VillagePeople), and the night that waits for whoever is at the evening's doings (NightWaits), the hens' too: hands LastBoat every light one can carry that burns (a torch, a lidded lamp, the camp's lamp) and the old woman's; the machine that keeps the world decides and tells what changed, and again every few seconds for whoever comes late. Draws his canoe, his small light and the lamp on its stake, seats him in it with his paddle and lets it answer him, has him drawn from as far as he lies, and lets him be heard. For a friend at home while whoever keeps the world is aboard or far off it goes on undrawn (Watches). One day's people follow another at midnight, so how it stands is kept between them (LastBoatKept).
public sealed class LastBoatInPlay
{
    public const float TellsAgainEvery = 3f, HensWithin = 60f, LampGlows = 0.05f, SmallestSeen = 0.0024f, HisReach = 9f, HisBright = 1.4f, StakeThick = 0.035f, StrokeLoud = 0.35f, StrokeNear = 9f, StrokeFar = 150f, KnockLoud = 0.5f;

    readonly Transform root;
    readonly Material glass, wood;
    static NightWaits night => NightWaits.Kept;
    readonly List<BoatLamp> lamps = new();
    readonly List<Vector2> feet = new(), feetWere = new();
    readonly MaterialPropertyBlock tint = new();
    readonly System.Action<string> hears;
    LastBoatHome home;
    Transform canoe, stake, pole, hisLamp, herLamp;
    Light hisLight, herLight;
    ParticleSystem hisGlow, herGlow;
    HumMouth mouth;
    string told;
    float nextTell;
    double last = double.NaN, tick = double.NaN, heardTo = double.NaN;
    int calls;
    PaddleStroke.Answer shown;
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor"), BaseId = Shader.PropertyToID("_BaseColor");

    public bool Again { get; private set; }

    public LastBoatInPlay(Transform under)
    {
        root = new GameObject("The last boat").transform;
        root.SetParent(under, false);
        glass = KitDrawn.Material(CityLooks.LampGlass);
        wood = KitDrawn.Material(CityLooks.DarkWood);
        Shared.LateBoat.told = hears = text => told = text;
        if (SkyInScene.Handed.InScene is { } sky) night.Read(NightWaits.Written(sky.NightWaits));
    }

    public void Dispose()
    {
        if (Shared.LateBoat.told == hears) Shared.LateBoat.told = null;
        if (root != null) Object.Destroy(root.gameObject);
    }

    public static bool Wanted => LastBoatSwitch.On || FirstEvening.On;

    public static LastBoatSaid Standing => LastBoatSaid.Read(LastBoatKept.Now.Saved) ?? new LastBoatSaid();

    public void Lives(LastBoatHome with)
    {
        home = with?.Follows(home);
        Again = false;
        if (home == null) return;
        home.rule.said = LastBoatKept.Now.said;
        mouth = null;
    }

    public void Step(double world, float t, VillageBeasts beasts)
    {
        Watches(world, t, beasts);
        if (home == null) return;
        Shown(world, t);
        Heard(world);
    }

    public void Watches(double world, float t, VillageBeasts beasts)
    {
        Hears();
        float seconds = double.IsNaN(last) || world < last ? 0f : (float)(world - last);
        last = world;
        Crew();
        if (home != null) Boat(world, t);
        if (Shared.Keeper) Night(seconds, beasts);
        if (home == null) return;
        var said = home.rule.said;
        if (!Shared.Keeper || !Shared.Joined || !Shared.Together || said.evening == LastEvening.Not || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(TellsAgainEvery);
        Shared.Send.LastBoatText(said.Text);
    }

    void Hears()
    {
        if (LastBoatKept.Now.Becomes(Shared.Me, Shared.Keeper)) Again = LastBoatSwitch.On;
        if (LastBoatKept.Now.loaded != null)
        {
            LastBoatKept.Now.said = Standing;
            LastBoatKept.Now.loaded = null;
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
            if ((feet[i] - feetWere[i]).magnitude > moved && (home == null || home.Near(feet[i]))) night.Stirred();
    }

    bool Any(System.Func<Vector2, bool> near) => feet.Exists(f => near(f));

    void Boat(double world, float t)
    {
        double now = System.Math.Floor(world / LastBoat.Tick);
        if (now != tick && Shared.Keeper)
        {
            tick = now;
            Lit(world, t);
            float hour = home.alive.HourAt(t);
            bool fair = home.MayBeLate(t) && !home.alive.WetAt(hour) && !HensKept.Now.said.Shown && WhoseEvening.May(EveningOf.Boat, home.alive.day, hour, world);
            if (home.rule.Step(world, home.alive.day, hour, fair, home.Dawn(world, t), Any(home.Near), lamps)) nextTell = 0f;
        }
        LastBoatKept.Now.said = home.rule.said;
        home.NotTonight(world, t, WhoseEvening.OthersSince(home.alive.day, home.alive.HourAt(t), world));
        home.Step(world, t);
    }

    void Lit(double world, float t)
    {
        lamps.Clear();
        home.Lamps(world, t, lamps);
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
        night.Follows(sky.NightWaits);
        bool hens = beasts?.HensOut is { Going: true } out_ && Any(f => (f - out_.foot).magnitude < HensWithin), boat = home != null && home.rule.said.Out && Any(home.Near), going = hens || boat;
        if (boat && home.rule.UnderWayByThem) night.Stirred();
        float hour = sky.HourAt(GameClock.World);
        float held = night.Step(seconds, hour, going, Pace.Settings.DaySeconds, seconds > GameClock.Step * NightWaits.HurriedFrom);
        if (held != 0f)
        {
            beasts?.EveningWaits(held);
            if (home != null && home.rule.said.Out) home.rule.Waits(held);
        }
        sky.NightWaits = night.Behind;
    }

    static float Eased(float from, float to, float most) => Mathf.MoveTowards(from, to, most * GameClock.Step);

    LastBoatHome.Riding Afloat(double world)
    {
        float level = SkyFaces.SeaLevel;
        var at = home.rule.said.At(world);
        return home.Rides(world, SeaInScene.Handed.Here ? SeaInScene.Handed.HeightAt(new Vector3(at.x, level, at.y)) : level, level, shown);
    }

    void Answers(double world)
    {
        var a = LastBoatSigns.Answers(home.rule.said, world);
        shown = new PaddleStroke.Answer { ahead = Eased(shown.ahead, a.ahead, 1.2f), roll = Eased(shown.roll, a.roll, 24f), yaw = Eased(shown.yaw, a.yaw, 24f), pitch = Eased(shown.pitch, a.pitch, 12f) };
    }

    public float Metres(int person, float far) => person == HomeCast.Neth && home != null && home.rule.said.Out ? Mathf.Min(far, VillagePeople.ThingsTo - 1f) : far;

    public LiveNow Seated(int person, LiveNow n)
    {
        if (home == null || !home.rule.said.Out) return n;
        if (person == HomeCast.Zer) return home.Zers(GameClock.World, n);
        return person == HomeCast.Neth ? home.Seated(GameClock.World, Afloat(GameClock.World)) : n;
    }

    void Shown(double world, float t)
    {
        var said = home.rule.said;
        bool there = said.evening is LastEvening.Out or LastEvening.In || said.evening == LastEvening.Over && said.day + 1 >= home.alive.day && said.does == BoatDoes.Ashore, lit = said.Out, stands = home.LampStands(world, t);
        if (there && canoe == null) Makes();
        if (canoe != null && canoe.gameObject.activeSelf != there) canoe.gameObject.SetActive(there);
        if (there)
        {
            Answers(world);
            var rides = Afloat(world);
            canoe.SetPositionAndRotation(rides.at, rides.turn);
            var held = home.HisLamp(world, rides);
            Pole(home.PolesFoot(world, rides), held, lit);
            Lamp(ref hisLamp, ref hisLight, "His light", held, lit, LastBoatSigns.Bright(said, world));
            Glows(ref hisGlow, held, lit, LastBoatSigns.Bright(said, world));
        }
        else if (hisLamp != null)
        {
            Lamp(ref hisLamp, ref hisLight, "His light", hisLamp.position, false, 0f);
            Glows(ref hisGlow, hisLamp.position, false, 0f);
        }
        if (!stands && herLamp == null) return;
        var lamp = home.LampAt + Vector3.up * SkyFaces.SeaLevel;
        Lamp(ref herLamp, ref herLight, "The lamp on its stake", lamp, stands, 1f);
        Glows(ref herGlow, lamp, stands, 1f);
        if (stake == null) stake = KitDrawn.Post(root, lamp - Vector3.up * (LastBoatHome.StakeHigh + 0.3f), lamp - Vector3.up * 0.08f, StakeThick, wood);
        if (stake.gameObject.activeSelf != stands) stake.gameObject.SetActive(stands);
    }

    void Pole(Vector3 foot, Vector3 top, bool lit)
    {
        if (pole == null) pole = KitDrawn.Post(root, foot, top, LastBoatHome.PoleThick, wood);
        if (pole.gameObject.activeSelf != lit) pole.gameObject.SetActive(lit);
        if (!lit) return;
        var way = top - foot;
        pole.SetPositionAndRotation((foot + top) * 0.5f, Quaternion.FromToRotation(Vector3.up, way.normalized));
        pole.localScale = new Vector3(LastBoatHome.PoleThick, way.magnitude * 0.5f, LastBoatHome.PoleThick);
    }

    void Makes()
    {
        var mesh = new KitMesh();
        mesh.Add(home.Canoe(), Vector3.zero, Quaternion.identity);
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

    void Glows(ref ParticleSystem glow, Vector3 at, bool lit, float bright)
    {
        if (glow == null)
        {
            if (!lit || FireLooks.Flame == null) return;
            glow = LampGlow.Made(root, "Its glow", RaftLamp.Glowing, 1);
            var main = glow.main;
            main.startSize = RaftLamp.GlowWide;
            main.startColor = RaftLamp.GlowColour;
            glow.Emit(1);
        }
        var drawn = glow.GetComponent<ParticleSystemRenderer>();
        drawn.enabled = lit;
        if (!lit || Camera.main is not { } cam || SkyInScene.Handed.InScene is not { } sky) return;
        glow.transform.position = at;
        LampGlow.Afar(glow, drawn, cam.transform.position, at, sky, bright);
    }

    void Heard(double world)
    {
        double was = heardTo;
        heardTo = world;
        var said = home.rule.said;
        if (double.IsNaN(was) || world <= was || world - was > 2.0 || Camera.main is not { } cam) return;
        var ear = cam.transform.position;
        if (LastBoatSigns.Strokes(said, was, world)) Sounds.Once("Oar: dip", Afloat(world).at, StrokeLoud, 0.95f, StrokeNear, StrokeFar);
        if (said.does == BoatDoes.Ashore && was < said.doing) HeardHere.Play(new HeardThing { name = HeardHere.Canoe, at = Afloat(world).at, loud = KnockLoud, pitch = 0.9f }, ear);
        var call = LastBoatSigns.Calls(said, was, world);
        if (call == BoatCall.None) return;
        mouth ??= TalkHum.MouthOf(home.alive.Folk.people[HomeCast.Neth], home.alive.life.people[HomeCast.Neth].row);
        Hums.Said(new HumLine { notes = LastBoatVoice.Notes(call), mouth = mouth, moment = ++calls, carries = LastBoatVoice.Carries }, () => Afloat(GameClock.World).at + Vector3.up);
    }
}
