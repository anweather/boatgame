using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The village's shadows (#1647): what the merged village casts laid again on a worker as ShadeCells, one mesh a square of it whatever its looks, so each of the sun's shadow squares is handed only the squares it holds, whole about the eye and light farther off, the light shapes joined with their neighbours' (JoinedDrawn). By day only what the sun meets first is thrown, a fifth of it (602, SunStretches), its lists written again a few squares a frame as the sun goes from one hour of its path to the next; whole under the moon, and while a fire or lamp with a shade of its own reaches the village. Until they are all made the village casts its own shadows as before, and with the stand-ins switched off it does again.
public sealed class VillageShade : MonoBehaviour
{
    public const double SliceMs = 1.5;
    public const float LooksPast = 0.5f;
    const string Indoors = " indoors)";

    public const int TurnedAFrame = 6;
    public const string AllFlag = "-shade-all-day";
    public static bool All { get; set; } = CommandLine.Has(AllFlag);

    sealed class Stood
    {
        public ShadeCells.Cell cell;
        public int level, stretch = -1;
        public int[] tris, sheets;
        public bool looked;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Corner
    {
        public Vector3 position, normal;
    }

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
    };

    readonly JoinedDrawn<Corner>[] tris = Levels(), sheets = Levels();

    static JoinedDrawn<Corner>[] Levels()
    {
        var levels = new JoinedDrawn<Corner>[ShadeCells.From.Length + 1];
        var far = new JoinedDrawn<Corner>(ShadeCells.JoinedSquare, Layout);
        for (int l = 0; l < levels.Length; l++) levels[l] = l < ShadeCells.OwnShapes ? new JoinedDrawn<Corner>(ShadeCells.Square, Layout) : far;
        return levels;
    }

    readonly List<Stood> stood = new();
    List<Renderer> casting;
    Material[] materials;
    Transform root;
    bool off;
    Vector3 looked = Vector3.one * float.MaxValue;
    SunStretches stretches;
    Bounds all;
    int turned;

    public bool Ready { get; private set; }
    public bool HasRead { get; private set; }

    public static VillageShade Make(GameObject village, IReadOnlyList<Renderer> whole)
    {
        var casting = new List<Renderer>();
        foreach (var r in whole)
            if (r.shadowCastingMode == ShadowCastingMode.On) casting.Add(r);
        if (casting.Count == 0) return null;
        var shade = village.AddComponent<VillageShade>();
        shade.casting = casting;
        shade.StartCoroutine(shade.Laid());
        return shade;
    }

    IEnumerator Laid()
    {
        var skins = new List<ShadeCells.Skin>();
        foreach (var r in casting)
        {
            var mesh = r.GetComponent<MeshFilter>().sharedMesh;
            skins.Add(new ShadeCells.Skin(mesh.vertices, mesh.triangles, r.sharedMaterial.name.EndsWith(Indoors), r.sharedMaterial.HasProperty("_Cull") && r.sharedMaterial.GetFloat("_Cull") == (float)CullMode.Off));
            yield return null;
        }
        HasRead = true;
        var making = LowWork.Run(() => new ShadeCells(skins));
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted)
        {
            Debug.LogException(making.Exception);
            yield break;
        }
        root = new GameObject("What throws the village's shade").transform;
        root.SetParent(transform, false);
        root.gameObject.SetActive(false);
        materials = new[] { CullMode.Off, CullMode.Back }.Select(cull =>
        {
            var made = new Material(casting[0].sharedMaterial) { name = "The village's shade", hideFlags = HideFlags.DontSave };
            made.SetFloat("_Cull", (float)cull);
            return made;
        }).ToArray();
        double from = GameClock.WorkerSeconds;
        var cells = making.Result.cells;
        if (!All)
        {
            float latitude = Warmth.Latitude(World.Of(new Vector2(transform.position.x, transform.position.z)).y);
            var way = Quaternion.Inverse(transform.rotation);
            stretches = new SunStretches(cells, hour => way * Sky.SunDirection(hour, latitude));
        }
        foreach (var cell in cells)
        {
            var one = new Stood { cell = cell, tris = new int[cell.shapes.Length], sheets = new int[cell.shapes.Length] };
            for (int l = 0; l < cell.shapes.Length; l++)
            {
                var shape = cell.shapes[l];
                one.tris[l] = Joined(tris[l], cell, shape, shape.tris);
                one.sheets[l] = Joined(sheets[l], cell, shape, shape.sheets);
            }
            if (stood.Count == 0) all.SetMinMax(cell.lo, cell.hi);
            all.Encapsulate(cell.lo);
            all.Encapsulate(cell.hi);
            stood.Add(one);
            System.Array.Clear(cell.shapes, 0, cell.shapes.Length);
            if ((GameClock.WorkerSeconds - from) * 1000.0 < SliceMs) continue;
            yield return null;
            from = GameClock.WorkerSeconds;
        }
        for (int k = 0; k < materials.Length; k++)
            foreach (var drawn in (k == 0 ? tris : sheets).Distinct())
                foreach (var part in drawn.Raise(root, "Shade, joined", materials[k]))
                {
                    if (part != null) part.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                    yield return null;
                }
        Ready = true;
        Hand();
        if (stretches == null) yield break;
        for (int next = stretches.Next(ToSun()); next >= 0; next = stretches.Next(ToSun()))
        {
            int one = next;
            var looking = LowWork.Run(() => stretches.Make(one));
            while (!looking.IsCompleted) yield return null;
            if (!looking.IsFaulted) continue;
            Debug.LogException(looking.Exception);
            stretches = null;
            yield break;
        }
        stretches.Made();
        Debug.Log("SHADE of the village: what the sun meets first is known for its whole path");
    }

    Vector3 ToSun() => RenderSettings.sun is { } sun && sun != null ? transform.InverseTransformDirection(-sun.transform.forward) : Vector3.up;

    int StretchNow() => stretches == null || FireShadow.Reaches(new Bounds(transform.TransformPoint(all.center), all.size)) ? -1 : stretches.Of(ToSun());

    void Turn()
    {
        int now = StretchNow();
        for (int k = 0, few = 0; k < stood.Count && few < TurnedAFrame; k++)
        {
            turned = (turned + 1) % stood.Count;
            var one = stood[turned];
            if (one.stretch == now) continue;
            few++;
            one.stretch = now;
            for (int l = 0; l < one.tris.Length; l++)
            {
                Keep(tris[l], one.tris[l], l, false);
                Keep(sheets[l], one.sheets[l], l, true);
            }
        }

        void Keep(JoinedDrawn<Corner> of, int piece, int level, bool sheet)
        {
            if (piece < 0) return;
            var (only, triangles) = now < 0 ? default : stretches.Kept(now, stood.Count, level, turned, sheet);
            of.Keep(piece, only, triangles);
        }
    }

    static int Joined(JoinedDrawn<Corner> into, ShadeCells.Cell cell, ShadeCells.Shape of, int[] faces)
    {
        if (faces.Length == 0) return -1;
        var own = LandLevels.Own(faces, of.at.Length);
        return into.Add(cell.lo, cell.hi, System.Array.ConvertAll(own.corners, k => new Corner { position = of.at[k], normal = of.ways[k] }), own.tris);
    }

    void Hand()
    {
        bool ours = Ready && !off;
        root.gameObject.SetActive(ours);
        foreach (var r in casting)
            if (r != null) r.shadowCastingMode = ours ? ShadowCastingMode.Off : ShadowCastingMode.On;
    }

    public void Switch(bool off)
    {
        this.off = off;
        if (Ready) Hand();
    }

    public void LetGo()
    {
        StopAllCoroutines();
        Drop();
        if (root != null) DestroyImmediate(root.gameObject);
        DestroyImmediate(this);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("VillageShade.LateUpdate");
        var cam = Camera.main;
        if (!Ready || off || cam == null) return;
        Turn();
        var eye = transform.InverseTransformPoint(cam.transform.position);
        if ((eye - looked).sqrMagnitude >= LooksPast * LooksPast)
        {
            looked = eye;
            bool low = Settings.LowDetail;
            foreach (var one in stood)
            {
                int level = ShadeCells.LevelAt(StandIns.Seen(one.cell.Away(eye), low), one.level);
                if (level == one.level && one.looked) continue;
                for (int l = 0; l < one.tris.Length; l++)
                {
                    if (one.tris[l] >= 0) tris[l].Show(one.tris[l], level == l);
                    if (one.sheets[l] >= 0) sheets[l].Show(one.sheets[l], level == l);
                }
                one.level = level;
                one.looked = true;
            }
        }
        foreach (var drawn in tris) drawn.Hand();
        foreach (var drawn in sheets) drawn.Hand();
    }

    void OnDestroy() => Drop();

    void Drop()
    {
        stood.Clear();
        foreach (var drawn in tris) drawn.Drop();
        foreach (var drawn in sheets) drawn.Drop();
        if (materials != null)
            foreach (var m in materials) RaisedIsland.Destroy(m);
        materials = null;
    }
}
