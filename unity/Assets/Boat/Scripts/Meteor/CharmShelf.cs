using System.Collections.Generic;
using UnityEngine;

// A charm board (X22, CharmShelfPlan): a board of planks on two legs with a peg for each kind of charm and its symbol above it in painted shapes, laid at runtime by CharmHands, one at home by the village's dock's foot and one in the ship's cabin, riding her. A peg whose charm can be made holds one, which never leaves it: a hand that takes it gets a copy (CharmHands); the other pegs stand ready, empty. On a stowed boat it is not drawn.
public class CharmShelf : MonoBehaviour
{
    public const float LegThick = 0.06f, LegSunk = 0.1f, PlankRows = 3;

    public static readonly List<CharmShelf> All = new List<CharmShelf>();

    static readonly Dictionary<CharmShelfPlan.Paint, Material> paints = new Dictionary<CharmShelfPlan.Paint, Material>();

    public Boat On { get; private set; }

    readonly List<Renderer> drawn = new List<Renderer>();
    bool shown = true;

    public static CharmShelf Make(string name, Transform parent, Vector3 foot, Vector3 front, Boat on, int seed)
    {
        var go = new GameObject(name);
        var t = go.transform;
        t.SetParent(parent, false);
        t.SetLocalPositionAndRotation(foot, Quaternion.LookRotation(-front, Vector3.up));
        var shelf = go.AddComponent<CharmShelf>();
        shelf.On = on;
        float half = CharmShelfPlan.Long * 0.5f, back = CharmShelfPlan.Board + LegThick * 0.5f;
        for (int end = -1; end <= 1; end += 2)
        {
            var leg = t.TransformPoint(new Vector3(end * (half + LegThick * 0.5f), 0f, back));
            BuildingKit.Beam(t, leg - t.up * LegSunk, leg + t.up * (CharmShelfPlan.BoardHigh + 0.06f), LegThick, name: "Board leg");
        }
        float row = (CharmShelfPlan.BoardHigh - CharmShelfPlan.BoardLow) / PlankRows;
        var upright = t.rotation * Quaternion.Euler(-90f, 0f, 0f);
        for (int r = 0; r < PlankRows; r++)
            BuildingKit.Plank(t, t.TransformPoint(new Vector3(0f, CharmShelfPlan.BoardLow + row * (r + 0.5f), CharmShelfPlan.Board * 0.5f)), upright, CharmShelfPlan.Long, row - 0.01f, CharmShelfPlan.Board, DockDeck.StripOf(seed, 907 + r));
        for (int i = 0; i < CharmShelfPlan.Kinds.Length; i++)
        {
            string kind = CharmShelfPlan.Kinds[i];
            var peg = CharmShelfPlan.Peg(i);
            BuildingKit.Beam(t, t.TransformPoint(new Vector3(peg.x, peg.y, 0.01f)), t.TransformPoint(peg), CharmShelfPlan.PegThick, name: "Peg, " + kind);
            Symbol(t, kind, CharmShelfPlan.SymbolAt(i));
            if (!CharmHands.Gives(kind)) continue;
            var stone = CharmHands.Stone(kind, "Charm, " + kind);
            stone.transform.SetParent(t, false);
            stone.transform.localPosition = CharmShelfPlan.Slot(i);
        }
        if (on == null)
        {
            var solid = go.AddComponent<BoxCollider>();
            solid.center = new Vector3(0f, CharmShelfPlan.BoardHigh * 0.5f, CharmShelfPlan.Deep * 0.5f);
            solid.size = new Vector3(CharmShelfPlan.Long + LegThick * 2f, CharmShelfPlan.BoardHigh, CharmShelfPlan.Deep);
        }
        shelf.drawn.AddRange(go.GetComponentsInChildren<Renderer>(true));
        return shelf;
    }

    static void Symbol(Transform board, string kind, Vector3 at)
    {
        var symbol = new GameObject("Symbol, " + kind).transform;
        symbol.SetParent(board, false);
        symbol.localPosition = at;
        float size = CharmShelfPlan.SymbolSize;
        int layer = 0;
        foreach (var m in CharmShelfPlan.Symbol(kind))
        {
            var piece = GameObject.CreatePrimitive(m.round ? PrimitiveType.Sphere : PrimitiveType.Cube);
            Destroy(piece.GetComponent<Collider>());
            var p = piece.transform;
            p.SetParent(symbol, false);
            var middle = (m.from + m.to) * 0.5f * size;
            var along = (m.to - m.from) * size;
            p.localPosition = new Vector3(middle.x, middle.y, -CharmShelfPlan.SymbolDeep * 0.5f - layer++ * 0.002f);
            if (m.round) p.localScale = new Vector3(m.thick * size, m.thick * size, CharmShelfPlan.SymbolDeep);
            else
            {
                p.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg);
                p.localScale = new Vector3(along.magnitude + m.thick * size, m.thick * size, CharmShelfPlan.SymbolDeep);
            }
            var r = piece.GetComponent<MeshRenderer>();
            r.sharedMaterial = PaintFor(m.paint);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    static Material PaintFor(CharmShelfPlan.Paint paint)
    {
        if (paints.TryGetValue(paint, out var m) && m != null) return m;
        var kit = BuildingKit.Of(KitLook.Sealed);
        m = kit != null ? new Material(kit) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.name = "Charm symbol, " + paint;
        m.hideFlags = HideFlags.DontSave;
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", null);
        if (m.HasProperty("_BumpMap")) m.SetTexture("_BumpMap", null);
        var c = CharmShelfPlan.PaintOf(paint);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        paints[paint] = m;
        return m;
    }

    public Vector3 SlotAt(int i) => transform.TransformPoint(CharmShelfPlan.Slot(i));

    public bool Shown => shown;

    void OnEnable() => All.Add(this);

    void OnDisable() => All.Remove(this);

    void LateUpdate()
    {
        using var cost = Cost.Of("CharmShelf.LateUpdate");
        bool show = On == null || !On.Stowed;
        if (show == shown) return;
        shown = show;
        foreach (var r in drawn)
            if (r != null) r.enabled = show;
    }
}
