using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The ice wall drawn (W03): its strip (IceWall.Strip, seracs between crevasses over a sea-cut notch), the brash ice at its foot (IceWall.Brash) and the surge's foam and spray at its foot (IceWall.Surge, Boat/IceSurge), the face mirrored in calm water (Boat/IceReflect), the mist's curtains before it (IceWall.Mist, thickened every few seconds by IceWall.Thick on the weather's clock), made round the eye's longitude while the eye is within IceWall.SeenFrom of it, made again after IceWall.MoveBy of sailing along it, drawn in Boat/IceWall and Boat/IceMist; the face solid near (its collider while an eye is within NearSolid, the eyes the camera's and each boat's this machine runs, IceSolidNear, #1380), so no boat passes it, and hard (IsIce: a hull striking it or the drifting ice is holed as on rock); a calving's crack and fresh face handed to its shader (Calving); and the sea's cold share handed to the sea's shader as _IceWall every frame. Bitten (W07, IceBreaks): every BiteEvery seconds the bites near (the players' meteors' and the calvings') dent the face's columns that moved, their normals and shelter made again there alone, the fresh blue of each bite and how deep it still is handed to the shaders (_IceBites); the solid is the face within SolidHalf of each eye near it (IceSolidNear.WallRuns), made again as an eye moves SolidMove or a bite moves the face, and baked off the main thread before it is swapped in.
public class IceWallDrawn : MonoBehaviour
{
    public Shader shader;
    public Shader mistShader;
    public Shader reflectShader;
    public Shader surgeShader;

    public const float LowMirroredTo = 8000f, NearSolid = 4000f, MistEvery = 2f, BiteEvery = 2f, BiteMoved = 0.1f, SolidHalf = 1500f, SolidMove = 500f, SolidEvery = 10f;
    public const int BitesShown = 8;

    static readonly int IceWallId = Shader.PropertyToID("_IceWall");
    static readonly int SeaHeightId = Shader.PropertyToID("_IceSeaHeight");
    readonly List<Color> mistColors = new();
    Task<IceWallMake> making;
    readonly List<IceBreaks.Bite> makeActive = new();
    Mesh mesh, brash, mist, surge;
    IceWallMake handing;
    readonly Queue<System.Action> hands = new();
    readonly Dictionary<string, Mesh> spares = new();
    MeshRenderer shown, brashShown, mistShown, reflectShown, surgeShown;
    MeshCollider solid;
    float middle = float.NaN, nextMist;
    int seedMade = int.MinValue;
    Vector3[] placed, normals, sheltered;
    float[] dentOf;
    int dentLo = int.MaxValue, dentHi = -1;
    readonly List<IceBreaks.Bite> active = new();
    readonly float[] outward = new float[IceStrip.Rows], up = new float[IceStrip.Rows], set = new float[IceStrip.Rows];
    float nextBite, nextSolid;
    bool solidAgain = true;
    readonly List<Vector2> eyes = new();
    readonly List<float> wallXs = new(), solidXs = new();
    readonly List<(int lo, int hi)> solidRuns = new();
    readonly List<(int lo, int hi)> visits = new(), runs = new(), spans = new();
    double bitAt;
    bool solidStale;
    readonly Mesh[] solids = new Mesh[2];
    int solidNext;
    Task baking;
    Mesh bakingMesh;
    readonly List<Vector3> solidPoints = new();
    readonly List<int> solidTriangles = new();
    readonly Vector4[] biteLooks = new Vector4[BitesShown];
    static readonly int BitesId = Shader.PropertyToID("_IceBites");
    static readonly int BiteCountId = Shader.PropertyToID("_IceBiteCount");

    public bool Solidified => solid != null && solid.enabled && solid.sharedMesh != null;

    public int Dented => dentHi >= dentLo ? dentHi - dentLo + 1 : 0;

    public static readonly HashSet<Collider> Solid = new();

    static readonly int CalveBoxId = Shader.PropertyToID("_IceCalveBox");
    static readonly int CalveStateId = Shader.PropertyToID("_IceCalveState");

    public static void Calving(float x0, float x1, float low, float top, float open, float fresh)
    {
        Shader.SetGlobalVector(CalveBoxId, new Vector4(x0 - World.By.x, x1 - World.By.x, low, top));
        Shader.SetGlobalVector(CalveStateId, new Vector4(open, fresh, 0f, 0f));
    }

    public static void NoCalving() => Shader.SetGlobalVector(CalveStateId, Vector4.zero);

    public static bool IsIce(Collider c) => c != null && Solid.Contains(c);

    public bool Shown => shown != null && shown.enabled;

    void Update()
    {
        using var cost = Cost.Of("IceWallDrawn.Update");
        Shader.SetGlobalVector(IceWallId, new Vector4(IceWall.Line - World.By.y, IceWall.ColdFrom, IceWall.ColdFull, 0f));
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled || shader == null) return;
        transform.position = World.InScene(Vector3.zero);
        var at = World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z));
        bool near = IceWall.Near(at);
        if (shown != null)
        {
            float eye = cam.transform.position.y;
            bool rises = IceWall.OverHorizon(at, eye);
            shown.enabled = rises;
            brashShown.enabled = rises;
            if (mistShown != null) mistShown.enabled = IceWall.MistOverHorizon(at, eye);
            if (reflectShown != null) reflectShown.enabled = IceWall.Mirrored(at, eye) && (!Settings.LowDetail || IceWall.Line - at.y < LowMirroredTo);
            if (surgeShown != null) surgeShown.enabled = rises;
        }
        if (!near) return;
        if (reflectShown != null) reflectShown.sharedMaterial.SetFloat(SeaHeightId, IceFaces.SeaHeight?.Invoke() ?? 0.6f);
        int seed = FarFaces.Islands.Seed;
        if (making != null && making.IsCompleted) using (Cost.Of("IceWallDrawn.Made")) HandOver(false);
        float wanted = IceStrip.StripMiddle(at.x, float.IsNaN(middle) ? at.x + 2f * IceWall.MoveBy : middle);
        if (wanted != middle || seed != seedMade) Make(seed, wanted);
        if (mist != null && placed != null && GameClock.Reached(nextMist))
        {
            nextMist = GameClock.Time + MistEvery;
            IceMist.MistThick(seed, middle, IceFaces.WeatherNow, mistColors);
            mist.SetColors(mistColors);
        }
        double now = GameClock.World;
        if (GameClock.Reached(nextBite) || System.Math.Abs(now - bitAt) > BiteEvery)
        {
            nextBite = GameClock.Time + BiteEvery;
            bitAt = now;
            using (Cost.Of("IceWallDrawn.Bites")) Bites(seed, now);
        }
        IceSolidNear.Eyes(at, IceFaces.HullsRunHere, eyes);
        wallXs.Clear();
        foreach (var eye in eyes)
            if (IceWall.Off(seed, eye) < NearSolid + IceBreaks.Deepest) wallXs.Add(eye.x);
        bool solidNow = wallXs.Count > 0;
        if (!solidNow && solid.enabled)
        {
            solid.sharedMesh = null;
            solid.enabled = false;
            solidAgain = true;
        }
        if (baking != null && baking.IsCompleted)
        {
            solid.sharedMesh = bakingMesh;
            solid.enabled = true;
            baking = null;
        }
        if (solidNow && baking == null && (solidStale && GameClock.Reached(nextSolid) || solidAgain || IceSolidNear.Moved(solidXs, wallXs, SolidMove)))
            using (Cost.Of("IceWallDrawn.Solid")) MakeSolid();
    }

    void Bites(int seed, double now)
    {
        IceBreaks.Active(seed, middle, IceWall.FineHalf, now, active);
        int shown = 0;
        foreach (var b in active)
        {
            if (shown >= BitesShown) break;
            float deep = IceBreaks.DepthAt(b, now);
            biteLooks[shown++] = new Vector4(b.x - 0.5f * b.width - World.By.x, b.x + 0.5f * b.width - World.By.x, IceBreaks.Fresh(b, now), deep);
        }
        Shader.SetGlobalVectorArray(BitesId, biteLooks);
        Shader.SetGlobalFloat(BiteCountId, shown);
        if (placed == null) return;
        visits.Clear();
        visits.AddRange(spans);
        SpansOf(active);
        visits.AddRange(spans);
        int newLo = int.MaxValue, newHi = -1;
        runs.Clear();
        foreach (var (from, to) in visits)
            for (int c = Mathf.Max(from, 0); c <= Mathf.Min(to, IceStrip.Columns - 1); c++)
            {
                float x = IceStrip.ColumnX(middle, c);
                float d = IceBreaks.Dent(x, now, active);
                if (d > 0f) { newLo = Mathf.Min(newLo, c); newHi = Mathf.Max(newHi, c); }
                if (Mathf.Abs(d - dentOf[c]) < BiteMoved && (d > 0f) == (dentOf[c] > 0f)) continue;
                dentOf[c] = d;
                IceStrip.Placed(seed, x, d, outward, up, set, placed, c * IceStrip.Rows);
                if (runs.Count > 0 && c <= runs[^1].hi + 1 && c >= runs[^1].lo) runs[^1] = (runs[^1].lo, Mathf.Max(runs[^1].hi, c));
                else runs.Add((c, c));
            }
        dentLo = newLo;
        dentHi = newHi;
        if (runs.Count == 0) return;
        int reach = Mathf.CeilToInt(IceStrip.ShelterReach / IceStrip.FineStep) + 1;
        foreach (var (movedLo, movedHi) in runs)
        {
            IceStrip.Normals(placed, IceStrip.Columns, movedLo - 1, movedHi + 1, normals);
            for (int c = Mathf.Max(0, movedLo - reach); c <= Mathf.Min(IceStrip.Columns - 1, movedHi + reach); c++)
                for (int row = 0; row < IceStrip.Rows; row++) sheltered[c * IceStrip.Rows + row] = IceStrip.ShelterAt(placed, IceStrip.Columns, c, row);
            if (IceSolidNear.Overlaps(solidRuns, movedLo, movedHi)) solidStale = true;
        }
        mesh.SetVertices(placed);
        mesh.SetNormals(normals);
        mesh.SetUVs(2, sheltered);
    }

    void SpansOf(List<IceBreaks.Bite> bites)
    {
        spans.Clear();
        foreach (var b in bites) spans.Add((IceStrip.ColumnOf(middle, b.x - 0.5f * b.width) - 1, IceStrip.ColumnOf(middle, b.x + 0.5f * b.width) + 1));
    }

    void MakeSolid()
    {
        if (placed == null) return;
        solidXs.Clear();
        solidXs.AddRange(wallXs);
        solidAgain = false;
        IceSolidNear.WallRuns(middle, wallXs, SolidHalf, solidRuns);
        if (solidRuns.Count == 0)
        {
            solid.sharedMesh = null;
            solid.enabled = false;
            return;
        }
        solidPoints.Clear();
        solidTriangles.Clear();
        int rows = IceStrip.Rows;
        foreach (var (lo, hi) in solidRuns)
        {
            int first = solidPoints.Count;
            for (int c = lo; c <= hi; c++)
            {
                for (int row = 0; row < rows; row++) solidPoints.Add(placed[c * rows + row]);
                if (c == lo) continue;
                int a0 = first + (c - 1 - lo) * rows, b0 = first + (c - lo) * rows;
                for (int row = 0; row + 1 < rows; row++)
                {
                    solidTriangles.Add(a0 + row); solidTriangles.Add(a0 + row + 1); solidTriangles.Add(b0 + row);
                    solidTriangles.Add(b0 + row); solidTriangles.Add(a0 + row + 1); solidTriangles.Add(b0 + row + 1);
                }
            }
        }
        var m = solids[solidNext] ??= new Mesh { name = "Ice wall solid", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        solidNext ^= 1;
        m.Clear();
        m.SetVertices(solidPoints);
        m.SetTriangles(solidTriangles, 0);
        int id = m.GetInstanceID();
        bakingMesh = m;
        baking = Task.Run(() => Physics.BakeMesh(id, false));
        solidStale = false;
        nextSolid = GameClock.Time + SolidEvery;
    }

    MeshRenderer Child(string name, Mesh drawn, Shader with)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = drawn;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = new Material(with);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return r;
    }

    void Make(int seed, float at)
    {
        if (mesh == null)
        {
            mesh = new Mesh { name = "Ice wall", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            shown = Child("Ice wall", mesh, shader);
            solid = shown.gameObject.AddComponent<MeshCollider>();
            solid.enabled = false;
            Solid.Add(solid);
            brash = new Mesh { name = "Brash ice", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            brashShown = Child("Brash ice", brash, shader);
            if (reflectShader != null) reflectShown = Child("Ice wall mirrored", mesh, reflectShader);
            if (surgeShader != null)
            {
                surge = new Mesh { name = "Ice surge", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                surgeShown = Child("Ice surge", surge, surgeShader);
            }
            if (mistShader != null)
            {
                mist = new Mesh { name = "Ice mist", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                mist.MarkDynamic();
                mistShown = Child("Ice mist", mist, mistShader);
            }
        }
        if (making != null) return;
        double now = GameClock.World;
        IceBreaks.Active(seed, at, IceWall.FineHalf, now, makeActive);
        var make = new IceWallMake(seed, at, now, IceFaces.WeatherNow, makeActive, surge != null, mist != null);
        making = Task.Run(make.Make);
        if (placed == null ? GameClock.Scripted : seed != seedMade) HandOver(true);
    }

    void HandOver(bool atOnce)
    {
        if (handing == null)
        {
            var task = making;
            if (task.IsFaulted) making = null;
            handing = task.Result;
            Hands(handing);
            if (!atOnce) return;
        }
        do hands.Dequeue()();
        while (atOnce && hands.Count > 0);
        if (hands.Count > 0) return;
        (making, handing) = (null, null);
    }

    Mesh Spare(string of)
    {
        if (!spares.TryGetValue(of, out var m) || m == null)
        {
            m = new Mesh { name = of, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            if (of == "Ice mist") m.MarkDynamic();
        }
        spares.Remove(of);
        m.Clear();
        return m;
    }

    static void Swap(ref Mesh now, Mesh next, Dictionary<string, Mesh> spares, params MeshRenderer[] shown)
    {
        spares[now.name] = now;
        now = next;
        foreach (var r in shown)
            if (r != null) r.GetComponent<MeshFilter>().sharedMesh = next;
    }

    void Hands(IceWallMake make)
    {
        var bounds = new Bounds(new Vector3(make.middle, 0f, IceWall.Line), new Vector3(2f * IceStrip.Span, 1400f, 4000f));
        Mesh wall = null, foot = null, foam = null, veil = null;
        hands.Enqueue(() => (wall = Spare(mesh.name)).SetVertices(make.wallPoints));
        hands.Enqueue(() => wall.SetNormals(make.wallNormals));
        hands.Enqueue(() =>
        {
            wall.SetUVs(0, make.wallUv);
            wall.SetUVs(1, make.wallLook);
        });
        hands.Enqueue(() => wall.SetUVs(2, make.wallShelter));
        hands.Enqueue(() =>
        {
            wall.SetTriangles(make.wallTriangles, 0, false);
            wall.bounds = bounds;
        });
        hands.Enqueue(() => (foot = Spare(brash.name)).SetVertices(make.brashPoints));
        hands.Enqueue(() =>
        {
            foot.SetNormals(make.brashNormals);
            foot.SetUVs(0, make.brashUv);
        });
        hands.Enqueue(() =>
        {
            foot.SetUVs(1, make.brashLook);
            foot.SetUVs(2, make.brashShelter);
        });
        hands.Enqueue(() =>
        {
            foot.SetTriangles(make.brashTriangles, 0, false);
            foot.bounds = bounds;
        });
        if (surge != null)
            hands.Enqueue(() =>
            {
                foam = Spare(surge.name);
                foam.SetVertices(make.surgePoints);
                foam.SetUVs(0, make.surgeUv);
                foam.SetTriangles(make.surgeTriangles, 0, false);
                foam.bounds = bounds;
            });
        if (mist != null)
            hands.Enqueue(() =>
            {
                veil = Spare(mist.name);
                veil.SetVertices(make.mistPoints);
                veil.SetUVs(0, make.mistUv);
                veil.SetColors(make.mistColors);
                veil.SetTriangles(make.mistTriangles, 0, false);
                veil.bounds = bounds;
            });
        hands.Enqueue(() =>
        {
            Swap(ref mesh, wall, spares, shown, reflectShown);
            Swap(ref brash, foot, spares, brashShown);
            if (surge != null) Swap(ref surge, foam, spares, surgeShown);
            if (mist != null) Swap(ref mist, veil, spares, mistShown);
            Taken(make);
        });
    }

    void Taken(IceWallMake make)
    {
        placed = make.placed;
        sheltered = make.sheltered;
        normals = make.wallNormals;
        dentOf = make.dentOf;
        dentLo = make.dentLo;
        dentHi = make.dentHi;
        nextBite = nextMist = 0f;
        middle = make.middle;
        active.Clear();
        active.AddRange(make.active);
        SpansOf(active);
        seedMade = make.seed;
        solidAgain = true;
    }

    void OnDestroy()
    {
        if (solid != null) Solid.Remove(solid);
    }
}
