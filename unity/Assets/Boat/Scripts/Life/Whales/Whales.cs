using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The whales in play (#1502; -whales, off): the groups near the view on their roads (WhaleRoads, looked for on a worker), each whale posed from the seed and the world's clock alone (WhalePose), drawn whole near and plain far, with her breath, her tail's water and what keeps with her; her water handed to the sea's shader and the hulls (WhaleWater, WhaleWave); her sounds asked for as late as they would come. The machine that keeps the world (Shared.Keeper) decides which boat she turns aside to and tells every other the sightings she steers by (WhaleVisit), and hears a harpoon strike her: it is shaken off, she sounds, and she and her group do not come near a boat again. WHALE lines in the log.
public class Whales : MonoBehaviour, IRemembersTime
{
    public const float Within = 2600f, DrawnTo = 1500f, WholeTo = 130f, DrawnDown = 24f, LooksEvery = 2f, KnowsAhead = 300f, KeepsWith = 160f, FishTo = 45f, HearsLogs = 4.5f, StrikeReach = 1.5f;

    public Shader whale, spout;
    public int seed = 1;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    sealed class Seen
    {
        public readonly WhalePose pose = new();
        public WhaleGroup group;
        public int member;
        public float away, level;
        public double heard = double.NegativeInfinity, drew = double.NegativeInfinity, dripped = double.NegativeInfinity;
    }

    static readonly Dictionary<long, WhaleVisit> visits = new();
    static readonly WhalesStruck struck = new();

    WhaleRoads roads;
    double daySeconds;
    readonly WhaleWater water = new();
    WhaleWave wave;
    readonly List<Seen> seen = new(), near = new();
    List<WhaleGroup> found = new(), looked = new();
    Task<WhaleRoads> looking;
    readonly WhalePose then = new();
    Mesh whole, plain, breath, tail, bird, fish;
    Material skin, drops, birds, fishes;
    MaterialPropertyBlock block, more;
    readonly Vector4[] tailWas = new Vector4[WhaleDrops.TailWas * 2], at = new Vector4[WhalePose.Joints], along = new Vector4[WhalePose.Joints], up = new Vector4[WhalePose.Joints], wings = new Vector4[WhaleFollowers.Birds], swims = new Vector4[WhaleFollowers.Fish];
    readonly Matrix4x4[] flying = new Matrix4x4[WhaleFollowers.Birds], swimming = new Matrix4x4[WhaleFollowers.Fish];
    float nextLook, nextSighting;
    long sungLast = -1;

    static readonly int AtId = Shader.PropertyToID("_WhaleAt"), AlongId = Shader.PropertyToID("_WhaleAlong"), UpId = Shader.PropertyToID("_WhaleUp"), BodyId = Shader.PropertyToID("_WhaleBody"), MoreId = Shader.PropertyToID("_WhaleMore"), SeesId = Shader.PropertyToID("_WhaleSees");
    static readonly int SpoutAtId = Shader.PropertyToID("_SpoutAt"), SpoutWayId = Shader.PropertyToID("_SpoutWay"), SpoutWindId = Shader.PropertyToID("_SpoutWind"), SpoutKindId = Shader.PropertyToID("_SpoutKind"), TailWasId = Shader.PropertyToID("_TailWas");
    static readonly int WingsId = Shader.PropertyToID("_BirdWings"), SwimId = Shader.PropertyToID("_FishSwim"), TopId = Shader.PropertyToID("_Top"), UnderId = Shader.PropertyToID("_Under"), BackId = Shader.PropertyToID("_Back"), BellyId = Shader.PropertyToID("_Belly");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget()
    {
        visits.Clear();
        struck.Forget();
        GreatBacks.Struck = null;
        Shared.WhaleTurnedTold = Told;
        Shared.WhaleStruckTold = ToldStruck;
    }

    void OnEnable()
    {
        if (!WhalesSwitch.On || whale == null || spout == null)
        {
            enabled = false;
            return;
        }
        WentBack.Tells(this);
        skin = new Material(whale) { hideFlags = HideFlags.DontSave };
        drops = new Material(spout) { hideFlags = HideFlags.DontSave };
        block = new MaterialPropertyBlock();
        more = new MaterialPropertyBlock();
        whole = Body(true);
        plain = Body(false);
        breath = Cards("Whale's breath", WhaleDrops.Breath, WhaleDrops.BreathHeavy);
        tail = Cards("Whale's tail water", WhaleDrops.Tail, WhaleDrops.TailHeavy);
        wave = new WhaleWave(water);
        SeaHeightSources.Add(wave);
        SeaBodies.Ready();
        GreatBacks.Struck = StruckHere;
        Debug.Log("WHALES on: their roads are the seed's");
    }

    void OnDisable()
    {
        if (wave == null) return;
        SeaHeightSources.Remove(wave);
        wave = null;
        GreatBacks.Struck = null;
        SeaBodies.None();
        foreach (var thing in new Object[] { skin, drops, birds, fishes, whole, plain, breath, tail, bird, fish })
            if (thing != null) Destroy(thing);
        seen.Clear();
        near.Clear();
    }

    static Mesh Body(bool near)
    {
        var shape = WhaleShape.Build(near);
        var mesh = new Mesh { name = near ? "Whale" : "Whale far", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(shape.points);
        mesh.SetNormals(shape.normals);
        mesh.SetUVs(0, shape.parts);
        mesh.SetTriangles(shape.tris, 0);
        return mesh;
    }

    static Mesh Cards(string name, int count, float heavy)
    {
        var (own, own2, corner, tris) = WhaleDrops.Cards(count, heavy);
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(own);
        mesh.SetNormals(own2);
        mesh.SetUVs(0, corner);
        mesh.SetTriangles(tris, 0);
        return mesh;
    }

    void Update()
    {
        using var cost = Cost.Of("Whales.Update");
        var cam = Camera.main;
        if (cam == null || !theSea.Here) return;
        var eye = cam.transform.position;
        double world = GameClock.World;
        Look(World.Of(new Vector2(eye.x, eye.z)), world);
        if (struck.Joins(Shared.Keeper)) visits.Clear();
        if (Shared.Keeper && Shared.Together && struck.ToTellAgain(GameClock.RealSeconds))
            foreach (var (group, at) in struck.All) Shared.Send.WhaleStruck(group, at);
        if (Shared.Keeper) Turn(world);
        Pose(eye, world);
        Wet(eye, world);
        Draw(cam, eye, world);
        Sound(eye, world);
    }

    void Look(Vector2 place, double world)
    {
        double day = Pace.Settings.DaySeconds;
        if (roads == null || roads.Seed != seed || day != daySeconds) roads = new WhaleRoads(seed, daySeconds = day);
        if (looking != null && (looking.IsCompleted || GameClock.Scripted))
        {
            looking.Wait();
            (found, looked) = (looked, found);
            if (looking.IsCompletedSuccessfully && looking.Result.Like(roads)) roads = looking.Result;
            looking = null;
            Gather();
        }
        if (looking != null || !GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        var (was, into) = (roads, looked);
        looking = Task.Run(() =>
        {
            var from = was.AsTheLandIs;
            from.Near(place, Within, world, into);
            from.Ahead(into, world, KnowsAhead);
            return from;
        });
    }

    void Gather()
    {
        foreach (var g in found)
            if (visits.TryGetValue(g.Key, out _) == false && !seen.Exists(s => s.group.Key == g.Key)) Debug.Log($"WHALE {g.Key} near: {g.company}");
        seen.RemoveAll(s => !visits.ContainsKey(s.group.Key) && !found.Exists(g => g.Key == s.group.Key));
        foreach (var s in seen) s.group = found.Find(g => g.Key == s.group.Key) ?? s.group;
        foreach (var g in found)
            for (int m = 0; m < g.Count; m++)
                if (!seen.Exists(s => s.group.Key == g.Key && s.member == m)) seen.Add(new Seen { group = g, member = m });
    }

    public void ClockWentBack(double was, double now)
    {
        visits.Clear();
        with.Clear();
        boats.Clear();
        gone.Clear();
        struck.WentBack(now);
        foreach (var s in seen) s.heard = s.drew = s.dripped = double.NegativeInfinity;
        sungLast = -1;
    }

    static WhaleVisit VisitOf(long group) => visits.TryGetValue(group, out var v) ? v : null;

    public static void Unstruck() => struck.Forget();

    static double StruckAt(long group) => struck.At(group);

    readonly Dictionary<ISeaHull, (Vector3 at, double when, Vector2 going)> boats = new();
    readonly List<ISeaHull> gone = new();

    void Boats(double world)
    {
        foreach (var hull in SeaFaces.HullsHere)
        {
            if (!hull.IsBoat || SeaFaces.Gone(hull) || !hull.isActiveAndEnabled) continue;
            var now = hull.transform.position;
            var going = Vector2.zero;
            if (boats.TryGetValue(hull, out var was) && world - was.when > 0.05 && world - was.when < 3.0 * WhaleVisit.Every) going = new Vector2(now.x - was.at.x, now.z - was.at.z) / (float)(world - was.when);
            boats[hull] = (now, world, Vector2.ClampMagnitude(going, 2f * WhaleVisit.MostSpeed));
        }
        gone.Clear();
        foreach (var hull in boats.Keys)
            if (SeaFaces.Gone(hull) || !hull.isActiveAndEnabled) gone.Add(hull);
        foreach (var hull in gone) boats.Remove(hull);
    }

    readonly Dictionary<long, ISeaHull> with = new();
    readonly List<IslandPlan> islands = new();

    void Turn(double world)
    {
        if (!GameClock.Reached(nextSighting)) return;
        nextSighting = GameClock.Next(WhaleVisit.Every);
        Boats(world);
        foreach (var g in found)
        {
            if (visits.TryGetValue(g.Key, out var visit) && world < visit.Ends)
            {
                if (!with.TryGetValue(g.Key, out var hull) || !boats.TryGetValue(hull, out var b) || world > visit.meets + WhaleVisit.LastSighting) continue;
                var s = new WhaleSighting(world, World.Of(new Vector2(b.at.x, b.at.z)), b.going);
                visit.Seen(s);
                Tell(visit, s);
                continue;
            }
            if (struck.Has(g.Key)) continue;
            foreach (var (hull, b) in boats)
            {
                var place = World.Of(new Vector2(b.at.x, b.at.z));
                g.RoundOf(world, out float into);
                if (into > WhaleVisit.Every * 1.5f || World.Distance(place, g.LeaderAt(world)) > Within) continue;
                var asked = WhaleVisit.Would(g, world, place, b.going, Draught(hull), Open(place));
                if (asked == null) continue;
                visits[g.Key] = asked;
                with[g.Key] = hull;
                Tell(asked, asked.Sightings[0]);
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WHALE {0} ({1}) turns aside to a boat at {2:0}, {3:0}: beside it in {4:0} s", g.Key, g.company, place.x, place.y, asked.meets + WhaleVisit.LooksFrom - world));
                break;
            }
        }
    }

    static float Draught(ISeaHull hull) => hull.Shape == null ? 0.3f : Mathf.Clamp(hull.Shape.bounds.size.z / 8f, 0.2f, 4f);

    float Open(Vector2 place)
    {
        IslandPlan.NearInWorld(seed, place, WhaleVisit.OpenWater, islands);
        return islands.Count > 0 ? 0f : WhaleVisit.OpenWater;
    }

    static void Tell(WhaleVisit v, WhaleSighting s)
    {
        if (Shared.Together && Shared.Joined) Shared.Send.WhaleTurned(v.group, v.begins, new Vector3(v.way.x, v.way.y, v.side), v.draught, s.world, s.at, s.going);
    }

    static void Told(long group, double begins, Vector3 wayAndSide, float draught, (double world, Vector2 at, Vector2 going) seen)
    {
        var s = new WhaleSighting(seen.world, seen.at, seen.going);
        if (visits.TryGetValue(group, out var v) && v.begins == begins) v.Seen(s);
        else visits[group] = new WhaleVisit(group, begins, new Vector2(wayAndSide.x, wayAndSide.y), wayAndSide.z, draught, s);
    }

    static void ToldStruck(long group, double at) => struck.Strikes(group, at);

    bool StruckHere(Vector3 from, Vector3 to)
    {
        foreach (var s in near)
        {
            if (struck.Has(s.group.Key) || !s.pose.Hit(Placed(from, s.level), Placed(to, s.level), StrikeReach)) continue;
            double world = GameClock.World;
            struck.Strikes(s.group.Key, world);
            if (Shared.Together && Shared.Joined) Shared.Send.WhaleStruck(s.group.Key, world);
            Debug.Log($"WHALE {s.group.Key} struck: the point is shaken off and she sounds");
            return true;
        }
        return false;
    }

    static Vector3 Placed(Vector3 scene, float level)
    {
        var p = World.Of(scene);
        return new Vector3(p.x, p.y - level, p.z);
    }

    void Pose(Vector3 eye, double world)
    {
        near.Clear();
        var place = World.Of(new Vector2(eye.x, eye.z));
        foreach (var s in seen)
        {
            s.pose.Set(s.group, s.member, VisitOf(s.group.Key), world, StruckAt(s.group.Key));
            s.away = World.Distance(s.pose.middle, place);
            if (s.away > Within) continue;
            var scene = InScene(s.pose.at[5], 0f, eye);
            var ahead = new Vector3(s.pose.heading.x, 0f, s.pose.heading.y) * 4f;
            s.level = s.away > DrawnTo ? theSea.Level : Mathf.Lerp(theSea.Level, Waves(scene, ahead), Mathf.Clamp01(1.2f + s.pose.at[5].y / 8f));
            near.Add(s);
        }
        near.Sort((a, b) => a.away.CompareTo(b.away));
    }

    readonly Vector3[] wavesAt = new Vector3[3], wavesFlow = new Vector3[3];
    readonly float[] waves = new float[3];

    float Waves(Vector3 scene, Vector3 ahead)
    {
        if (!theSea.Here) return -water.HeightAt(new Vector2(scene.x, scene.z));
        (wavesAt[0], wavesAt[1], wavesAt[2]) = (scene, scene + ahead, scene - ahead);
        theSea.SampleMany(wavesAt, 3, waves, wavesFlow);
        float sum = 0f;
        for (int k = 0; k < 3; k++) sum += waves[k] - water.HeightAt(new Vector2(wavesAt[k].x, wavesAt[k].z));
        return sum / 3f;
    }

    static Vector3 InScene(Vector3 world, float level, Vector3 eye)
    {
        var p = World.InScene(world);
        p.x = World.Near(p.x, eye.x);
        p.y += level;
        return p;
    }

    void Wet(Vector3 eye, double world)
    {
        water.Begin(World.By);
        int most = Mathf.Min(near.Count, WhaleWater.MostWhales);
        for (int i = 0; i < most; i++)
            if (near[i].away < DrawnTo) water.Add(near[i].pose, World.Near(near[i].pose.middle.x - World.By.x, eye.x) - near[i].pose.middle.x + World.By.x);
        for (int i = 0; i < most; i++)
            if (near[i].away < DrawnTo) water.Prints(near[i].group, near[i].member, VisitOf(near[i].group.Key), world, StruckAt(near[i].group.Key), eye.x);
        SeaBodies.Show(water.bones, water.rounds, water.bows, water.prints, water.whales, water.printed);
    }

    static Vector4 Four(Vector3 v, float w) => new Vector4(v.x, v.y, v.z, w);

    static void Put(Mesh mesh, Material material, MaterialPropertyBlock with, Vector3 middle, float size) =>
        Graphics.RenderMesh(new RenderParams(material) { matProps = with, worldBounds = new Bounds(middle, Vector3.one * size), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = true }, mesh, 0, Matrix4x4.identity);

    void Draw(Camera cam, Vector3 eye, double world)
    {
        foreach (var s in near)
        {
            var p = s.pose;
            var middle = InScene(p.at[5], s.level, eye);
            var wind = theSea.WindAt(middle);
            float pixel = WhaleDrops.PixelShare(cam.fieldOfView, PictureDrawn.Rows(cam));
            if (p.sinceBreath < WhaleDrops.SpoutLasts)
            {
                then.Set(s.group, s.member, VisitOf(s.group.Key), world - p.sinceBreath, StruckAt(s.group.Key));
                Spout(InScene(then.Blowhole, s.level, eye), p.sinceBreath, then.along[2], p.scale, wind, pixel);
            }
            if (s.away > DrawnTo || p.Highest < -DrawnDown) continue;
            for (int i = 0; i < WhalePose.Joints; i++)
            {
                at[i] = Four(InScene(p.at[i], s.level, eye), 1f);
                along[i] = Four(p.along[i], 0f);
                up[i] = Four(p.up[i], 0f);
            }
            var toEye = eye - InScene(p.at[3], s.level, eye);
            block.SetVectorArray(AtId, at);
            block.SetVectorArray(AlongId, along);
            block.SetVectorArray(UpId, up);
            block.SetVector(BodyId, new Vector4(p.scale, p.breath, p.flipperLeft, p.flipperRight));
            block.SetVector(MoreId, new Vector4(p.fluke, Seeded.Unit(s.group.SeedOf(s.member), 11) * 97f, 0f, s.level));
            block.SetVector(SeesId, Four(toEye.normalized, Mathf.Clamp01(2f - toEye.magnitude / 25f)));
            Put(s.away < WholeTo ? whole : plain, skin, block, middle, 24f);
            if (WhaleDrops.TailSheds(p.into) && s.away < KeepsWith * 2f && StruckAt(s.group.Key) > world)
            {
                WhaleDrops.TailEdge(s.group, s.member, VisitOf(s.group.Key), world, s.level, tailWas);
                for (int i = 0; i < WhaleDrops.TailWas; i++) tailWas[i * 2] = Four(InScene(new Vector3(tailWas[i * 2].x, tailWas[i * 2].y, tailWas[i * 2].z), 0f, eye), tailWas[i * 2].w);
                more.SetVectorArray(TailWasId, tailWas);
                more.SetVector(SpoutAtId, new Vector4(0f, s.level, 0f, 0f));
                more.SetVector(SpoutWayId, new Vector4(0f, 0f, 0f, p.scale));
                more.SetVector(SpoutWindId, Four(wind, 0f));
                more.SetVector(SpoutKindId, new Vector4(1f, pixel, 0f, 0f));
                Put(tail, drops, more, middle, 30f);
            }
            if (s.member == 0 && s.away < KeepsWith) Followers(s, eye, world);
        }
    }

    void Spout(Vector3 hole, float since, Vector3 way, float scale, Vector3 wind, float pixel)
    {
        more.SetVectorArray(TailWasId, tailWas);
        more.SetVector(SpoutAtId, Four(hole, since));
        more.SetVector(SpoutWayId, new Vector4(way.x, 0f, way.z, scale));
        more.SetVector(SpoutWindId, Four(wind, 0f));
        more.SetVector(SpoutKindId, new Vector4(0f, pixel, 0f, 0f));
        Put(breath, drops, more, hole + wind * (since * 0.5f) + Vector3.up * 8f, 60f + wind.magnitude * since);
    }

    void Followers(Seen s, Vector3 eye, double world)
    {
        if (Birds.Instance != null && Birds.Instance.material != null)
        {
            if (birds == null)
            {
                bird = BirdShape.Build(BirdKind.Tern);
                birds = new Material(Birds.Instance.material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
                birds.SetColor(TopId, BirdKind.Tern.top);
                birds.SetColor(UnderId, BirdKind.Tern.under);
            }
            for (int i = 0; i < WhaleFollowers.Birds; i++)
            {
                var (place, going) = WhaleFollowers.Bird(s.pose, i, world);
                flying[i] = Matrix4x4.TRS(InScene(place, theSea.Level, eye), Quaternion.LookRotation(going), Vector3.one * (BirdKind.Tern.span * Birds.Instance.Scale));
                wings[i] = new Vector4((float)(world * 2.6 % 1.0) * Mathf.PI * 2f + i * 1.7f, 0.7f, 0f, 0f);
            }
            more.SetVectorArray(WingsId, wings);
            Graphics.DrawMeshInstanced(bird, 0, birds, flying, WhaleFollowers.Birds, more, UnityEngine.Rendering.ShadowCastingMode.Off, false);
        }
        if (s.away > FishTo || Fish.Instance == null || Fish.Instance.material == null) return;
        if (fishes == null)
        {
            fish = FishShape.Build(FishKind.Jack);
            fishes = new Material(Fish.Instance.material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
            fishes.SetColor(BackId, FishKind.Jack.back);
            fishes.SetColor(BellyId, FishKind.Jack.belly);
        }
        for (int i = 0; i < WhaleFollowers.Fish; i++)
        {
            var (place, going) = WhaleFollowers.Swimmer(s.pose, i, world);
            swimming[i] = Matrix4x4.TRS(InScene(place, s.level, eye), Quaternion.LookRotation(going), Vector3.one * (FishKind.Jack.length * Fish.Instance.larger));
            swims[i] = new Vector4((float)(world * 1.9 % 1.0) * Mathf.PI * 2f + i * 2.3f, 0.6f, 0f, 0f);
        }
        more.SetVectorArray(SwimId, swims);
        Graphics.DrawMeshInstanced(fish, 0, fishes, swimming, WhaleFollowers.Fish, more, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }

    void Sound(Vector3 eye, double world)
    {
        foreach (var s in near)
        {
            var p = s.pose;
            var head = InScene(p.Blowhole, s.level, eye);
            float late = (head - eye).magnitude / WhaleHeard.SoundSpeed, since = p.sinceBreath;
            double breathed = world - since;
            if (since >= late && since < late + 1f && breathed - s.heard > 5.0)
            {
                s.heard = breathed;
                Sounds.Once(WhaleHeard.BlowName, head, WhaleHeard.BlowLoud * Mathf.Lerp(0.6f, 1f, p.scale), 1.5f - 0.5f * p.scale, WhaleHeard.BlowNear, WhaleHeard.BlowFar);
            }
            if (since >= late + WhaleRound.Blows && since < late + WhaleRound.Blows + 1f && breathed - s.drew > 5.0)
            {
                s.drew = breathed;
                Sounds.Once(WhaleHeard.DrawName, head, WhaleHeard.DrawLoud, 1.5f - 0.5f * p.scale, WhaleHeard.DrawNear, WhaleHeard.DrawFar);
            }
            if (p.into > WhaleDrops.TailFrom + 2f && p.into < WhaleDrops.TailFrom + 3f && world - s.dripped > 10.0 && StruckAt(s.group.Key) > world)
            {
                s.dripped = world;
                Sounds.Once(WhaleHeard.DripName, InScene(p.Notch, s.level, eye), WhaleHeard.DripLoud, 1f, WhaleHeard.DripNear, WhaleHeard.DripFar);
            }
        }
        Song(eye, world);
    }

    void Song(Vector3 eye, double world)
    {
        long phrase = (long)System.Math.Floor(world / WhaleHeard.PhraseEvery);
        if (phrase == sungLast) return;
        sungLast = phrase;
        var singer = near.Find(s => s.group.Sings && s.pose.at[0].y < -3f && StruckAt(s.group.Key) > world);
        if (singer == null) return;
        var from = InScene(singer.pose.at[0], singer.level, eye);
        var swimmer = SeaFaces.Mine;
        if (!SeaFaces.Gone(swimmer) && swimmer.Under > 0.25f)
        {
            Sounds.Once(WhaleHeard.SongName, from, WhaleHeard.SongLoud, 1f, WhaleHeard.SongNear, WhaleHeard.SongFar);
            return;
        }
        float hour = theSky.Here ? theSky.Hour : 12f;
        if (hour > 5.5f && hour < 19f) return;
        foreach (var hull in SeaFaces.HullsHere)
        {
            if (!hull.IsBoat || SeaFaces.Gone(hull) || (hull.transform.position - eye).magnitude > HearsLogs) continue;
            Sounds.Once(WhaleHeard.HumName, hull.transform.position, WhaleHeard.HumLoud * WhaleHeard.Fall((from - eye).magnitude, WhaleHeard.SongNear, WhaleHeard.SongFar), 1f, 3f, 14f);
            return;
        }
    }

    public string Said()
    {
        if (near.Count == 0) return "no whale within sight";
        var s = near[0];
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} whales, the nearest {1:0} m off, {2:0} s into her round{3}", near.Count, s.away, s.pose.into, VisitOf(s.group.Key) != null ? ", turned aside" : "");
    }
}
