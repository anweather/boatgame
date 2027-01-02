using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// An island's plants handed over in one call a look instead of one a kind, a shape and a level (PlantsTogether has the rule, PlantsTogether.hlsl the card's half): the shapes lie in one mesh, the places in one buffer, and each kind's own numbers in a row beside its order. Only what throws no shade goes this way: a draw that does keeps its own box, by which the sun's shadow leaves it out.
public sealed class PlantsTogetherShown
{
    public const string Word = "PLANTS_TOGETHER", OffFlag = "-plants-apart";

    public static readonly bool On = !CommandLine.Has(OffFlag) && SystemInfo.supportsIndirectArgumentsBuffer;

    static readonly int TreesId = Shader.PropertyToID("_Trees"), KindsId = Shader.PropertyToID("_PlantKinds");

    static readonly Dictionary<Material, Material> together = new();
    static readonly List<Material> gone = new();

    public readonly PlantsTogether rule = new();
    public readonly MaterialPropertyBlock block = new();
    readonly List<Material> looks = new();
    GraphicsBuffer places, kinds, orders;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins() => together.Clear();

    static Material Together(Material look)
    {
        if (together.TryGetValue(look, out var made) && made != null) return made;
        foreach (var (from, to) in together)
            if (from == null || to == null) gone.Add(from);
        foreach (var from in gone)
        {
            if (together.Remove(from, out var old) && old != null) Object.Destroy(old);
        }
        gone.Clear();
        made = new Material(look) { name = look.name + ", many kinds together", hideFlags = HideFlags.DontSave };
        made.DisableKeyword(CutLeavesDrawn.StoodWord);
        made.EnableKeyword(Word);
        return together[look] = made;
    }

    public void Begin()
    {
        rule.Begin();
        looks.Clear();
    }

    public void Lay()
    {
        if (!rule.Lay()) return;
        places?.Release();
        places = new GraphicsBuffer(GraphicsBuffer.Target.Structured, rule.Places, 64);
    }

    public void Sent(PlantsTogether.Row row, StoodPlaces stood, bool changed, bool fades) => stood.SentInto(places, row.From, changed || row.moved, fades);

    public void Add(Material look, bool fades, PlantsShapes.Lies lies, PlantsTogether.Row row, in PlantsTogether.Numbers numbers)
    {
        var worn = StandInFades.Of(Together(look), fades);
        int at = looks.IndexOf(worn);
        if (at < 0)
        {
            at = looks.Count;
            looks.Add(worn);
        }
        rule.Add(new PlantsTogether.Part { look = at, indices = lies.indices, start = lies.start, corner = lies.corner, row = row, numbers = numbers });
    }

    public void Draw(string kind, Bounds extent)
    {
        bool changed = rule.Close(looks.Count);
        if (rule.Count == 0) return;
        if (orders == null || orders.count < rule.Count)
        {
            orders?.Release();
            kinds?.Release();
            orders = new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, rule.Orders.Length, PlantsTogether.Order.Bytes);
            kinds = new GraphicsBuffer(GraphicsBuffer.Target.Structured, rule.Orders.Length, PlantsTogether.Numbers.Bytes);
            changed = true;
        }
        if (changed)
        {
            orders.SetData(rule.Orders, 0, 0, rule.Count);
            kinds.SetData(rule.Kinds, 0, 0, rule.Count);
        }
        block.SetBuffer(TreesId, places);
        block.SetBuffer(KindsId, kinds);
        var mesh = PlantsShapes.Mesh;
        foreach (var call in rule.Calls)
        {
            var rp = new RenderParams(looks[call.look]) { shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, worldBounds = extent, matProps = block };
            DrawsByKind.Tell(kind, extent.min, extent.max, true, false, call.triangles, DrawsTold.Passes(rp.material));
            Graphics.RenderMeshIndirect(rp, mesh, orders, call.count, call.from);
        }
    }

    public void Release()
    {
        places?.Release();
        kinds?.Release();
        orders?.Release();
        (places, kinds, orders) = (null, null, null);
    }
}
