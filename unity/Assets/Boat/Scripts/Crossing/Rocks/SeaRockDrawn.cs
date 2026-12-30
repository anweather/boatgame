using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A thing on the way drawn (-sea-on-the-way): a rock in the fineness its distance asks for, solid by its middle one, with the white water round its foot; or a seal, a mast or a fisher's boat, one piece each (SeaThings). The looks are the two materials kept in Resources, so a build holds their shaders; each thing has its own copy, told every frame how the sea stands at it (Tide).
public sealed class SeaRockDrawn
{
    public const float FoamTo = 900f, ShadowsTo = 160f, TideTo = 700f;
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;

    static readonly VertexAttributeDescriptor[] layout = { new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4) };
    static readonly VertexAttributeDescriptor[] sheet = { new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4) };
    static readonly int OldId = Shader.PropertyToID("_RockOld"), DarkId = Shader.PropertyToID("_RockDark"), PaleId = Shader.PropertyToID("_RockPale"), SoftId = Shader.PropertyToID("_RockSoft"), SeaId = Shader.PropertyToID("_RockSea"), LampId = Shader.PropertyToID("_RockLamp"), PlanId = Shader.PropertyToID("_RockPlan"), LiesId = Shader.PropertyToID("_RockLies"), TideId = Shader.PropertyToID("_RockTide");

    readonly SeaRockMade rock;
    readonly Mesh[] meshes = new Mesh[SeaRockMade.Levels];
    readonly List<Object> own = new();
    readonly Mesh[] sheets = new Mesh[SeaRockFoam.Levels];
    readonly MeshFilter filter, white;
    readonly MeshRenderer body, foam;
    readonly Material foamLook;
    public readonly Material look;
    readonly float turn;
    int level = -1;
    float lately, latelySince;

    public readonly Transform root;

    static Material Copied(string name) => new(Resources.Load<Material>(name)) { hideFlags = HideFlags.DontSave };

    SeaRockDrawn(Transform parent, string name)
    {
        root = new GameObject(name).transform;
        root.SetParent(parent, false);
        filter = root.gameObject.AddComponent<MeshFilter>();
        body = root.gameObject.AddComponent<MeshRenderer>();
        look = Copied("Sea rock");
        own.Add(look);
        body.sharedMaterial = look;
    }

    public SeaRockDrawn(Transform parent, CliffPiece.Part part, string name) : this(parent, name)
    {
        filter.sharedMesh = MeshOf(part, name);
        level = 0;
    }

    public SeaRockDrawn(Transform parent, SeaRockMade rock, (SeaRockFoam.Corner[] corners, int[] tris)[] laid, float turn) : this(parent, $"A rock: {rock.form}")
    {
        (this.rock, this.turn) = (rock, turn);
        var kind = SeaStones.KindOf(rock.stone);
        look.SetVector(OldId, kind.old);
        look.SetVector(DarkId, kind.dark);
        look.SetVector(PaleId, kind.pale);
        look.SetVector(SoftId, kind.softColour);
        root.gameObject.AddComponent<MeshCollider>().sharedMesh = meshes[1] = MeshOf(rock.levels[1], "A rock at sea");
        var plan = new Texture2D(SeaRockFoot.PlanSide, SeaRockFoot.PlanSide, TextureFormat.RG16, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        plan.SetPixelData(rock.foot.plan, 0);
        plan.Apply(false, true);
        own.Add(plan);
        var round = new GameObject("White water").transform;
        round.SetParent(root, false);
        for (int k = 0; k < sheets.Length; k++)
        {
            var mesh = sheets[k] = new Mesh { name = "White water", hideFlags = HideFlags.DontSave };
            mesh.SetVertexBufferParams(laid[k].corners.Length, sheet);
            mesh.SetVertexBufferData(laid[k].corners, 0, 0, laid[k].corners.Length, 0, Quick);
            Triangles(mesh, laid[k].tris, laid[k].corners.Length, new Bounds(Vector3.zero, new Vector3(2f * rock.foot.planHalf + 6f, 12f, 2f * rock.foot.planHalf + 6f)));
            own.Add(mesh);
        }
        white = round.gameObject.AddComponent<MeshFilter>();
        white.sharedMesh = sheets[0];
        foam = round.gameObject.AddComponent<MeshRenderer>();
        foamLook = Copied("Sea rock foam");
        foamLook.SetTexture(PlanId, plan);
        own.Add(foamLook);
        foam.sharedMaterial = foamLook;
        foam.shadowCastingMode = ShadowCastingMode.Off;
    }

    Mesh MeshOf(CliffPiece.Part part, string name)
    {
        Vector3 lo = Vector3.one * float.MaxValue, hi = -lo;
        foreach (var c in part.corners) (lo, hi) = (Vector3.Min(lo, c.at), Vector3.Max(hi, c.at));
        var mesh = MeshOf(part, name, new Bounds((lo + hi) * 0.5f, hi - lo));
        own.Add(mesh);
        return mesh;
    }

    public static Mesh MeshOf(CliffPiece.Part part, string name, Bounds bounds)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertexBufferParams(part.corners.Length, layout);
        mesh.SetVertexBufferData(part.corners, 0, 0, part.corners.Length, 0, Quick);
        Triangles(mesh, part.tris, part.corners.Length, bounds);
        return mesh;
    }

    static void Triangles(Mesh mesh, int[] tris, int corners, Bounds bounds)
    {
        var small = CliffPacked.Short(tris);
        mesh.SetIndexBufferParams(small.Length, IndexFormat.UInt16);
        mesh.SetIndexBufferData(small, 0, 0, small.Length, Quick);
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, small.Length) { vertexCount = corners, bounds = bounds }, Quick);
        mesh.bounds = bounds;
    }

    public void Show(ISea sea, float away, double now)
    {
        if (rock == null)
        {
            body.shadowCastingMode = away < ShadowsTo ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return;
        }
        int wants = SeaRockMade.LevelAt(away, rock.top);
        if (wants != level)
        {
            level = wants;
            meshes[level] ??= MeshOf(rock.levels[level], "A rock at sea");
            filter.sharedMesh = meshes[level];
        }
        body.shadowCastingMode = away < ShadowsTo ? ShadowCastingMode.On : ShadowCastingMode.Off;
        var drawn = sea.InScene;
        foam.enabled = away < FoamTo && drawn != null;
        if (drawn == null || away > FoamTo) return;
        var at = root.position;
        if (away < TideTo)
        {
            float high = sea.HeightAt(at) - sea.Level;
            latelySince += GameClock.Step;
            var tide = SeaRockFoam.Tide(high, high, lately, latelySince, rock.top);
            if (tide.y <= high + 1e-3f) (lately, latelySince) = (high, 0f);
            look.SetVector(SeaId, tide);
        }
        var spread = sheets[SeaRockFoam.LevelAt(away)];
        if (white.sharedMesh != spread) white.sharedMesh = spread;
        var from = drawn.transform.position;
        var toward = sea.Weather.windToward.normalized;
        foamLook.SetVector(LiesId, new Vector4(at.x - from.x, at.z - from.z, rock.foot.planHalf, turn * Mathf.Deg2Rad));
        foamLook.SetVector(TideId, new Vector4(drawn.Waves.SignificantHeight * 0.5f, toward.x, toward.y, rock.form == SeaRockForm.Shelf ? 1f : 0f));
    }

    public void Lamp(Vector3 at, float bright) => look.SetVector(LampId, new Vector4(at.x, at.y, at.z, bright));

    public void Gone()
    {
        foreach (var o in own) Object.Destroy(o);
        if (root != null) Object.Destroy(root.gameObject);
    }
}
