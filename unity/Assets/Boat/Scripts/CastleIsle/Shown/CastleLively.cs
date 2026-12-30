using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// Who lives on the castle island as it is drawn (#1823): its people at what they do or on their way (CastleFolkGoes), the deer and herons (CastleWild), the koi that come to whoever stands still at the pond (CastleKoi), and the petals that fall under the cherries. All of it from one file (CastleLivedFile) by one material (CastleLively.shader): a person's bones are a row of a small picture for each moment, an animal is drawn between two of its stands.
public sealed class CastleLively
{
    const float FolkTo = 110f, BeastsTo = 220f, KoiTo = 70f, HeadsTo = 140f, BeastGrain = 8000f, KoiUnder = 0.035f, Still = 0.03f, PaceDrawn = 1.25f, LeastPace = 0.6f;
    const int Petals = 700, KoiKinds = 3;
    static readonly int KindId = Shader.PropertyToID("_Kind"), TurnsId = Shader.PropertyToID("_Turns"), RowsId = Shader.PropertyToID("_Rows"), LooksId = Shader.PropertyToID("_Looks"), ShareId = Shader.PropertyToID("_Share"), UnderId = Shader.PropertyToID("_Under"), RootId = Shader.PropertyToID("_Root");

    sealed class Person
    {
        public Mesh mesh;
        public Texture2D turns;
        public MaterialPropertyBlock block;
        public int columns, clips;
        public readonly int[] from = new int[2], many = new int[2];
        public readonly float[] seconds = new float[2];
        public float clock, pace;
    }

    readonly Task<CastleLivedFile> reading;
    readonly List<Object> kept = new();
    readonly List<Person> folk = new();
    readonly Mesh[][] koiMade = new Mesh[KoiKinds][];
    readonly MaterialPropertyBlock block = new();
    readonly CastleKoi koi = new();
    Mesh[] deer, heron;
    Mesh petals;
    float[] deerAt, deerWays;
    CastleFolkGoes goes;
    CastleWild wild;
    Material look;
    float stood, clock;
    Vector3 was;

    CastleLively(byte[] packed) => reading = LowWork.Run(() => new CastleLivedFile(packed));

    public static CastleLively Read() => new(Resources.Load<TextAsset>(CastleLivedFile.Name).bytes);

    bool Ready()
    {
        if (look != null) return true;
        if (!reading.IsCompleted) return false;
        var f = reading.Result;
        look = Kept(new Material(Resources.Load<Material>("Castle lively")) { hideFlags = HideFlags.DontSave });
        look.SetTexture(UnderId, Under());
        float[] heads = f.Floats("folkheads"), told = f.Floats("folktold");
        for (int k = 0, at = 0; k * CastleLivedFile.HeadWide < heads.Length; k++, at += 6 + 3 * (int)told[at]) folk.Add(Made(f, k, heads, told[at + 1]));
        goes = new CastleFolkGoes(told, folk.Count);
        (deer, heron, petals) = (Pairs(f, "deer"), Pairs(f, "heron"), Falling());
        for (int k = 0; k < KoiKinds; k++) koiMade[k] = Pairs(f, "koi" + k);
        (deerAt, deerWays) = (f.Floats("deerat"), f.Floats("deerways"));
        var herons = f.Floats("heronsat");
        wild = new CastleWild(herons, herons.Length / 3, deerAt, deerAt.Length / 3);
        return true;
    }

    T Kept<T>(T made) where T : Object
    {
        kept.Add(made);
        return made;
    }

    Texture2D Under()
    {
        const int wide = CastleIsleRaised.Wide;
        var more = CastleIslesHanded.Whole.cover.more;
        var share = new byte[wide * wide];
        for (int c = 0; c < share.Length; c++) share[c] = more[c * 4];
        var t = Kept(new Texture2D(wide, wide, TextureFormat.R8, false, true) { name = "Under the cherries", hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp });
        t.LoadRawTextureData(share);
        t.Apply(false, true);
        return t;
    }

    Person Made(CastleLivedFile f, int k, float[] heads, float pace)
    {
        int h = k * CastleLivedFile.HeadWide, rows = (int)heads[h + 1];
        var p = new Person { columns = (int)heads[h], clock = heads[h + 3], clips = (int)heads[h + 4], pace = Mathf.Max(LeastPace, pace / PaceDrawn), block = new MaterialPropertyBlock() };
        for (int c = 0; c < 2; c++) (p.from[c], p.many[c], p.seconds[c]) = ((int)heads[h + 5 + c * 3], (int)heads[h + 6 + c * 3], heads[h + 7 + c * 3]);
        var from = f.Bytes("folk" + k);
        int corners = from.Length / CastleLivedFile.CornerBytes;
        var at = new Vector3[corners];
        var up = new Vector3[corners];
        var hung = new Vector3[corners];
        var paint = new Color32[corners];
        for (int i = 0, b = 0; i < corners; i++, b += CastleLivedFile.CornerBytes)
        {
            at[i] = new Vector3(CastleLivedFile.Short(from, b), CastleLivedFile.Short(from, b + 2), CastleLivedFile.Short(from, b + 4)) / heads[h + 2];
            up[i] = new Vector3(CastleLivedFile.Side(from, b + 8), CastleLivedFile.Side(from, b + 9), CastleLivedFile.Side(from, b + 10));
            hung[i] = new Vector3(from[b + 12], from[b + 13], from[b + 14] / 255f);
            paint[i] = new Color32(from[b + 16], from[b + 17], from[b + 18], 255);
        }
        p.mesh = Kept(new Mesh { name = "Castle isle, a person", hideFlags = HideFlags.DontSave });
        p.mesh.SetVertices(at);
        p.mesh.SetNormals(up);
        p.mesh.SetUVs(0, hung);
        p.mesh.SetColors(paint);
        p.mesh.SetTriangles(f.Whole($"folk{k}-tris"), 0, false);
        p.mesh.bounds = new Bounds(Vector3.up, Vector3.one * 5f);
        p.turns = Kept(new Texture2D(p.columns, rows, TextureFormat.RGBAHalf, false, true) { name = "Castle isle, a person's turns", hideFlags = HideFlags.DontSave, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
        p.turns.LoadRawTextureData(f.Bytes($"folk{k}-bones"));
        p.turns.Apply(false, true);
        p.block.SetTexture(TurnsId, p.turns);
        p.block.SetFloat(KindId, 0f);
        return p;
    }

    Mesh[] Pairs(CastleLivedFile f, string name)
    {
        byte[] from = f.Bytes(name), paint = f.Bytes($"{name}-paint");
        int corners = paint.Length / 4, frames = from.Length / CastleLivedFile.FrameBytes / corners;
        var tris = f.Whole($"{name}-tris");
        var colours = new Color32[corners];
        for (int k = 0; k < corners; k++) colours[k] = new Color32(paint[k * 4], paint[k * 4 + 1], paint[k * 4 + 2], 255);
        (Vector3[] at, Vector3[] up) Frame(int n)
        {
            var at = new Vector3[corners];
            var up = new Vector3[corners];
            for (int k = 0, b = n * corners * CastleLivedFile.FrameBytes; k < corners; k++, b += CastleLivedFile.FrameBytes)
            {
                at[k] = new Vector3(CastleLivedFile.Short(from, b), CastleLivedFile.Short(from, b + 2), CastleLivedFile.Short(from, b + 4)) / BeastGrain;
                up[k] = new Vector3(CastleLivedFile.Side(from, b + 8), CastleLivedFile.Side(from, b + 9), CastleLivedFile.Side(from, b + 10));
            }
            return (at, up);
        }
        var pairs = new Mesh[frames - 1];
        for (int n = 0; n < pairs.Length; n++)
        {
            var (a, b) = (Frame(n), Frame(n + 1));
            var mesh = pairs[n] = Kept(new Mesh { name = "Castle isle, " + name, hideFlags = HideFlags.DontSave });
            mesh.SetVertices(a.at);
            mesh.SetNormals(a.up);
            mesh.SetUVs(0, b.at);
            mesh.SetUVs(1, b.up);
            mesh.SetColors(colours);
            mesh.SetTriangles(tris, 0, false);
            mesh.bounds = new Bounds(Vector3.up * 0.5f, Vector3.one * 3f);
        }
        return pairs;
    }

    Mesh Falling()
    {
        var root = new Vector3[Petals * 4];
        var corner = new Vector3[Petals * 4];
        var tris = new int[Petals * 6];
        for (int k = 0; k < Petals; k++)
        {
            var at = new Vector3(Seeded.Unit(k, 1, 1823) * 26f, Seeded.Unit(k, 2, 1823) * 7f, Seeded.Unit(k, 3, 1823) * 26f);
            for (int i = 0; i < 4; i++) (root[k * 4 + i], corner[k * 4 + i]) = (at, new Vector3((i & 1) * 2f - 1f, (i >> 1) * 2f - 1f, 0f));
            for (int i = 0; i < 6; i++) tris[k * 6 + i] = k * 4 + (i == 0 ? 0 : i is 1 or 3 ? 1 : i is 2 or 5 ? 2 : 3);
        }
        var mesh = Kept(new Mesh { name = "Castle isle, petals in the air", hideFlags = HideFlags.DontSave });
        mesh.SetVertices(root);
        mesh.SetUVs(0, corner);
        mesh.SetTriangles(tris, 0, false);
        return mesh;
    }

    public void Draw(Transform eye, Vector3 root)
    {
        if (!Ready()) return;
        var at = eye.position - root;
        float seconds = GameClock.StepAtMost(0.1f);
        clock += seconds;
        stood = (new Vector2(at.x, at.z) - new Vector2(was.x, was.z)).magnitude > Still ? 0f : stood + seconds;
        was = at;
        look.SetVector(RootId, root);
        goes.Step(at.x, at.z, seconds);
        wild.Step(at.x, at.z, seconds);
        Folk(at, root, seconds);
        Beasts(at, root);
        if ((at - new Vector3(CastlePond.At.x, CastlePond.Water, CastlePond.At.y)).magnitude < KoiTo) Fish(at, root, seconds);
        block.Clear();
        block.SetFloat(KindId, 2f);
        Graphics.RenderMesh(new RenderParams(look) { matProps = block, worldBounds = new Bounds(eye.position, Vector3.one * 60f), shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true }, petals, 0, Matrix4x4.identity);
    }

    static float Off(Vector3 eye, float x, float y, float z) => new Vector3(eye.x - x, eye.y - y, eye.z - z).magnitude;

    void Folk(Vector3 eye, Vector3 root, float seconds)
    {
        for (int k = 0; k < folk.Count; k++)
        {
            var p = folk[k];
            bool walks = p.clips > 1 && goes.going[k] > 0f;
            p.clock += seconds * (walks ? p.pace : 1f);
            if (Off(eye, goes.x[k], goes.y[k], goes.z[k]) > FolkTo) continue;
            int clip = p.clips > 1 && !walks ? 1 : 0;
            float t = p.clock / p.seconds[clip] * p.many[clip];
            int a = Mathf.FloorToInt(t);
            p.block.SetVector(RowsId, new Vector4(p.from[clip] + a % p.many[clip], p.from[clip] + (a + 1) % p.many[clip], t - a, p.columns));
            p.block.SetFloat(LooksId, goes.head[k]);
            Put(p.mesh, p.block, root + new Vector3(goes.x[k], goes.y[k], goes.z[k]), goes.way[k], HeadsTo);
        }
    }

    void Put(Mesh mesh, MaterialPropertyBlock with, Vector3 at, float way, float shades)
    {
        var turned = Matrix4x4.TRS(at, Quaternion.Euler(0f, way * Mathf.Rad2Deg, 0f), Vector3.one);
        Graphics.RenderMesh(new RenderParams(look) { matProps = with, shadowCastingMode = shades > 0f ? ShadowCastingMode.On : ShadowCastingMode.Off, receiveShadows = true }, mesh, 0, turned);
    }

    void Beast(Mesh mesh, float share, Vector3 at, float way, float shades)
    {
        block.Clear();
        block.SetFloat(KindId, 1f);
        block.SetFloat(ShareId, share);
        Put(mesh, block, at, way, shades);
    }

    static float Soft(float t) => t * t * (3f - 2f * t);

    void Beasts(Vector3 eye, Vector3 root)
    {
        for (int k = 0; k < wild.deer; k++)
        {
            float x = deerAt[k * 3], y = deerAt[k * 3 + 1], z = deerAt[k * 3 + 2], up = wild.lifted[k];
            if (Off(eye, x, y, z) > BeastsTo) continue;
            bool grazes = up < 0.02f;
            Beast(deer[grazes ? 0 : 1], grazes ? 0.5f + 0.5f * Mathf.Sin(clock * 1.3f + k * 2.1f) : Soft(up), root + new Vector3(x, y, z), deerWays[k], 1f);
        }
        for (int k = 0; k < wild.herons; k++)
        {
            if (Off(eye, wild.x[k], wild.y[k], wild.z[k]) > BeastsTo) continue;
            float flies = wild.flying[k];
            int pair = flies <= 0f ? 0 : flies < 0.5f ? 1 : 2;
            float share = pair == 0 ? Soft(Mathf.Clamp01(1.6f * Mathf.Sin(clock * 0.17f + k * 1.9f))) : pair == 1 ? flies * 2f : 0.5f + 0.5f * Mathf.Sin(wild.beat[k]);
            Beast(heron[pair], share, root + new Vector3(wild.x[k], wild.y[k], wild.z[k]), wild.way[k], 1f);
        }
    }

    void Fish(Vector3 eye, Vector3 root, float seconds)
    {
        koi.Step(eye.x, eye.z, stood, seconds);
        for (int k = 0; k < CastleKoi.Many; k++)
        {
            float beat = Mathf.Sin(clock * (2.2f + 5f * koi.pace[k]) + k * 1.3f);
            Beast(koiMade[k % KoiKinds][beat < 0f ? 0 : 1], beat < 0f ? 1f + beat : beat, root + new Vector3(koi.x[k], CastlePond.Water - KoiUnder - 0.03f, koi.z[k]), Mathf.PI * 0.5f - koi.way[k], 0f);
        }
    }

    public void Release()
    {
        foreach (var o in kept) Object.Destroy(o);
        kept.Clear();
    }
}
