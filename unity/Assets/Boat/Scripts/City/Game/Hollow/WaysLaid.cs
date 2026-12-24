using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The kept ways to the city in the cave (WaysKept) laid in the played world a little each frame, the nearest first (-hollow-ways, WaysInWorld): what a body and a hull meet, cooked off the main thread; their rock by its own shader, near and far, of which only what can be seen from the eye's place is drawn (WaysSeen); their water; what lies in them; and black behind it all. The hall's own place is this transform's.
public sealed class WaysLaid : MonoBehaviour
{
    const string RockLook = "Cave rock", MirroredLook = "Cave rock mirrored", WaterLook = "Black water";
    const float LooksAgain = 0.4f;

    static readonly VertexAttributeDescriptor[] RockCorner =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4),
    };

    static readonly VertexAttributeDescriptor[] WaterLayout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
    };

    static readonly int MiddleId = Shader.PropertyToID("_CaveMiddle"), ClockId = Shader.PropertyToID("_CaveClock"), BedsId = Shader.PropertyToID("_CaveBeds"), MirrorId = Shader.PropertyToID("_CaveMirror");
    static readonly int[] SheetIds = { Shader.PropertyToID("_CaveHollows"), Shader.PropertyToID("_CaveBroken"), Shader.PropertyToID("_CaveGrit") };

    readonly TownDrawn shapes = new();
    readonly List<(Mesh mesh, Transform on, Task cooked)> cooking = new();
    readonly List<Object> own = new();
    readonly List<(Renderer drawn, Vector3 at, float to)> others = new();
    MeshRenderer[] near, far, under;
    bool[] shown;
    WaysKept ways;
    MeshRenderer beyond, behind;
    Vector3 looked = Vector3.one * 1e6f;

    public bool Done { get; private set; }
    public int Solids { get; private set; }
    public bool CitySeen { get; private set; } = true;
    public int Drawn { get; private set; }

    public IEnumerable<int> Laying(WaysKept kept, Color32[][][] sheets, Vector4[] beds, Vector3 eye)
    {
        ways = kept;
        eye = transform.InverseTransformPoint(eye);
        (near, far, under, shown) = (new MeshRenderer[kept.rock.Count], new MeshRenderer[kept.rock.Count], new MeshRenderer[kept.rock.Count], new bool[kept.rock.Count]);
        for (int i = 0; i < sheets.Length; i++)
        {
            var t = Sheet(i);
            for (int mip = 0; mip < sheets[i].Length; mip++)
            {
                t.SetPixelData(sheets[i][mip], mip);
                yield return 0;
            }
            t.Apply(false, true);
            yield return 0;
        }
        Beds(beds);
        Shader.SetGlobalVector(MiddleId, transform.position);
        behind = Behind(WaysPlace.Behind);
        beyond = Behind(WaysPlace.Beyond);
        yield return 0;
        shapes.Palette(kept.looks, KitGrain.ColourOf);
        Material rock = Resources.Load<Material>(RockLook), mirrored = Resources.Load<Material>(MirroredLook), water = Resources.Load<Material>(WaterLook);
        var order = Enumerable.Range(0, kept.rock.Count).OrderBy(i => (kept.rock[i].foot - eye).sqrMagnitude).ToArray();
        foreach (int i in order)
        {
            var p = kept.rock[i];
            var (at, tris) = p.stood;
            var solid = new Mesh { name = "The ways, solid", indexFormat = at.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16, hideFlags = HideFlags.DontUnloadUnusedAsset };
            solid.SetVertices(at);
            solid.SetTriangles(tris, 0);
            own.Add(solid);
            var id = solid.GetEntityId();
            cooking.Add((solid, At("Solid stone", p.foot), LowWork.Run(() => Physics.BakeMesh(id, false))));
            yield return 1;
            near[i] = Rock(p, p.near, p.nearCorners, rock);
            yield return 2;
            far[i] = Rock(p, p.far, p.farCorners, rock);
            under[i] = Mirrored(p, far[i] != null ? far[i] : near[i], mirrored);
            p.Handed();
            yield return 2;
        }
        foreach (var w in kept.water)
        {
            others.Add((Water(w, water), w.foot, WaysPlace.WaterTo + (w.corners.Length < 5 ? 2000f : 0f)));
            yield return 3;
        }
        foreach (var c in kept.cells)
        {
            var at = At("Things", c.town.foot);
            foreach (var (lot, light) in c.Near.Concat(c.Rooms))
            {
                others.Add((shapes.Lot(at, lot, false, light), c.town.foot, WaysPlace.ThingsTo));
                yield return 4;
            }
        }
        kept.cells.Clear();
        kept.water.Clear();
        while (cooking.Count > 0) yield return 6;
        looked = Vector3.one * 1e6f;
        Done = true;
    }

    Transform At(string name, Vector3 foot)
    {
        var at = new GameObject(name).transform;
        at.SetParent(transform, false);
        at.localPosition = foot;
        return at;
    }

    Texture2D Sheet(int which)
    {
        var t = new Texture2D(CavePatterns.Size, CavePatterns.Size, TextureFormat.RGBA32, true, true) { name = $"Cave {(CavePatterns.Sheet)which}", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4, hideFlags = HideFlags.DontSave };
        own.Add(t);
        Shader.SetGlobalTexture(SheetIds[which], t);
        return t;
    }

    void Beds(Vector4[] beds)
    {
        var t = new Texture2D(beds.Length, 1, TextureFormat.RGBAFloat, false, true) { name = "Cave beds", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave };
        t.SetPixelData(beds, 0);
        t.Apply(false, true);
        own.Add(t);
        Shader.SetGlobalTexture(BedsId, t);
    }

    MeshRenderer Shown(string name, Vector3 foot, Mesh mesh, Material look)
    {
        var at = At(name, foot).gameObject;
        at.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = at.AddComponent<MeshRenderer>();
        r.sharedMaterial = look;
        r.lightProbeUsage = LightProbeUsage.Off;
        r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        return r;
    }

    MeshRenderer Rock(WaysPiece p, WaysPart part, WaysCorner[] corners, Material look)
    {
        if (part.Empty) return null;
        var mesh = TownDrawn.Lit("The ways' rock", RockCorner, corners, part.tris, part.light);
        own.Add(mesh);
        var r = Shown("Rock", p.foot, mesh, look);
        r.shadowCastingMode = ShadowCastingMode.TwoSided;
        r.enabled = false;
        return r;
    }

    MeshRenderer Mirrored(WaysPiece p, MeshRenderer of, Material look)
    {
        if (of == null || WaysPlace.Mirror(p.foot, p.size) is not { } level) return null;
        var mesh = of.GetComponent<MeshFilter>().sharedMesh;
        var r = Shown("Rock upside down in the water", p.foot, mesh, look);
        var block = new MaterialPropertyBlock();
        block.SetFloat(MirrorId, transform.position.y + level);
        r.SetPropertyBlock(block);
        var bounds = mesh.bounds;
        r.localBounds = new Bounds(new Vector3(bounds.center.x, 2f * (level - p.foot.y) - bounds.center.y, bounds.center.z), bounds.size);
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.enabled = false;
        return r;
    }

    MeshRenderer Behind((Vector3[] at, int[] tris) black)
    {
        var (at, tris) = black;
        var dark = LaidCorner.Of(new Laid { way = Vector3.up });
        var mesh = TownDrawn.Lit("Behind the ways", RockCorner, at.Select(p => new WaysCorner { at = p, way = new Color32(127, 255, 127, 255) }).ToArray(), tris, at.Select(_ => dark).ToArray());
        own.Add(mesh);
        var r = Shown("Behind", Vector3.zero, mesh, Resources.Load<Material>(RockLook));
        r.shadowCastingMode = ShadowCastingMode.Off;
        return r;
    }

    MeshRenderer Water(WaysWater w, Material look)
    {
        var mesh = new Mesh { name = "The ways' water", hideFlags = HideFlags.DontSave };
        mesh.SetVertexBufferParams(w.corners.Length, WaterLayout);
        mesh.SetVertexBufferData(w.corners, 0, 0, w.corners.Length);
        mesh.SetTriangles(w.tris, 0);
        mesh.RecalculateBounds();
        own.Add(mesh);
        var r = Shown("Water", w.foot, mesh, look);
        r.shadowCastingMode = ShadowCastingMode.Off;
        return r;
    }

    public void Cooked()
    {
        for (int i = 0; i < cooking.Count; i++)
        {
            var (mesh, on, cooked) = cooking[i];
            if (!cooked.IsCompleted) continue;
            cooking.RemoveAt(i);
            on.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            Solids++;
            return;
        }
    }

    public void Look(Vector3 world, float clock)
    {
        Shader.SetGlobalFloat(ClockId, clock);
        var eye = transform.InverseTransformPoint(world);
        On(behind, ShutIn.Now || !HillInWorld.Stands);
        if ((eye - looked).sqrMagnitude < LooksAgain * LooksAgain || ways == null) return;
        looked = Done ? eye : looked;
        CitySeen = ways.seen.From(eye, shown);
        On(beyond, !CitySeen && (ShutIn.Now || !HillInWorld.Stands));
        Drawn = 0;
        for (int i = 0; i < shown.Length; i++)
        {
            bool close = (ways.rock[i].foot - eye).magnitude < WaysPlace.NearTo + ways.rock[i].size;
            On(near[i], shown[i] && (close || far[i] == null));
            On(far[i], shown[i] && !close);
            On(under[i], shown[i]);
            if (shown[i]) Drawn++;
        }
        foreach (var (drawn, at, to) in others) On(drawn, (at - eye).sqrMagnitude < to * to);
    }

    static void On(Renderer r, bool on)
    {
        if (r != null && r.enabled != on) r.enabled = on;
    }

    void OnDestroy()
    {
        foreach (var (_, _, cooked) in cooking) cooked.Wait();
        foreach (var o in own) Destroy(o);
        shapes.Drop();
    }
}
