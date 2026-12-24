using System.Collections.Generic;
using UnityEngine;

// A boat's sails shaped as they are drawn (out of BoatRig; the sums SailShape's and SailTrim's): how wide and high a sail of hers hangs and from what, its cloth filled by the wind it carries, its bolt rope and its yard laid to it, a furled one left still; and the cloth's own mesh and panels.
public sealed class BoatSails
{
    readonly Boat boat;
    readonly BoatRig rig;

    public BoatSails(Boat boat, BoatRig rig)
    {
        this.boat = boat;
        this.rig = rig;
    }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    static readonly int MetresId = Shader.PropertyToID("_SailMetres");
    public const float CanvasBolt = 0.6f, MatStrip = 0.35f, YardRound = 0.06f;

    readonly SailTrim.Shape trimShape = new();
    readonly SailShape.Hang hang = new();
    readonly HashSet<Mesh> stillFurled = new();
    static readonly bool Tucks = CommandLine.Has(SailShape.TuckedFlag);
    LineRenderer tuckLine;

    bool TucksItsFoot => Tucks && Design.squareSail && Design.awash && !Design.carved;

    public void ShowTuck(MastDrawn on)
    {
        if (tuckLine == null || on.yard == null) return;
        bool set = !rig.MastBroken && boat.Sail.set > 0.5f;
        if (tuckLine.enabled != set) tuckLine.enabled = set;
        tuckLine.SetPosition(0, on.boom.TransformPoint(on.points[SailShape.Across / 2]));
        tuckLine.SetPosition(1, on.yard.position);
    }

    public void BuildTuck(Transform look, Material rope)
    {
        tuckLine = null;
        if (!TucksItsFoot) return;
        var tuck = new GameObject("Tuck line");
        tuck.transform.SetParent(look, false);
        tuckLine = tuck.AddComponent<LineRenderer>();
        tuckLine.sharedMaterial = rope;
        tuckLine.widthMultiplier = 0.02f;
        tuckLine.positionCount = 2;
        tuckLine.useWorldSpace = true;
        tuckLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    public float Posed { get; set; } = float.NaN;

    static readonly bool Tucks = CommandLine.Has(SailShape.TuckedFlag);

    public bool TucksItsFoot => Tucks && Design.squareSail && Design.awash && !Design.carved;

    public float Luff => Design.squareSail ? 0f : MastWidth * 0.5f + SailShape.ClothGap;
    public float MastWidth => 0.08f * Mathf.Max(1f, Design.beam * 0.4f);
    public int Masts => Mathf.Max(1, Design.masts);
    public float Height => Mathf.Sqrt(Design.sailArea / Masts) * (Design.squareSail ? 1f : 1.25f);
    public float Width => rig.ClothArea / Masts / Mathf.Max(Height, 0.01f);
    public float Foot => Mathf.Max(0.4f, Design.sailHeight - Height * 0.5f);
    public Vector3 BoomEnd => new Vector3(0f, Foot, -Luff - Width);

    public void Shape(int mast, Sail sail, MastDrawn on, float dt)
    {
        if (on.mesh == null || sail == null) return;
        float set = Mathf.Max(sail.set, 0.02f), tall = Height * set;
        float across = Vector3.Dot(sail.Force, on.boom.right);
        float want = SailShape.Wanted(across, rig.ClothArea / Masts, set, rig.MastBroken || sail.Split || sail.set < 0.01f);
        on.fill = SailShape.Eased(on.fill, want, dt, 0.22f);
        on.shiver = SailShape.Eased(on.shiver, sail.Luffing ? 1f : 0f, dt, 0.3f);
        if (!float.IsNaN(Posed))
        {
            on.fill = Posed;
            on.shiver = 0f;
        }
        float full = Mathf.Abs(on.fill), side = on.fill >= 0f ? 1f : -1f;
        if (sail.set < Mathf.Min(rig.furledDrawn, 0.01f) && full < 0.001f && on.shiver < 0.001f)
        {
            if (!stillFurled.Add(on.mesh)) return;
        }
        else stillFurled.Remove(on.mesh);
        float time = (float)(GameClock.Now % 1000.0);
        float wind = Mathf.Clamp01(sail.ApparentWind.magnitude / 12f);
        bool square = Design.squareSail;
        float toBow = Vector3.Dot(on.boom.right, Here.forward);
        if (Mathf.Abs(toBow) > 0.2f) on.ahead = toBow > 0f ? 1f : -1f;
        float ahead = on.ahead;
        bool aback = square && side * ahead < 0f;
        var hung = Hung(mast, set, tall, ahead, out float yardRound, out var yardAt);
        SailShape.Shape(on.points, square, on.fill, on.shiver, wind, time, hung, aback, square ? CanvasBolt : MatStrip);
        on.mesh.vertices = on.points;
        on.mesh.RecalculateNormals();
        on.mesh.RecalculateBounds();
        if (on.trim != null) ShapeTrim(on, hung.Widest, square, yardAt, yardRound);
        if (on.yard != null) on.yard.localPosition = yardAt;
    }

    void ShapeTrim(MastDrawn on, float widest, bool square, Vector3 yardAt, float yardRound)
    {
        SailTrim.Build(trimShape, on.points, SailShape.Across, SailShape.Up, widest, square, square, yardAt, yardRound);
        on.trim.Clear();
        on.trim.SetVertices(trimShape.verts);
        on.trim.SetNormals(trimShape.normals);
        on.trim.SetUVs(0, trimShape.uvs);
        on.trim.SetTriangles(trimShape.tris, 0);
        on.trim.RecalculateBounds();
    }

    SailShape.Hang Hung(int mast, float set, float tall, float ahead, out float yardRound, out Vector3 yardAt)
    {
        bool square = Design.squareSail;
        float r = MastWidth * 0.5f;
        if (rig.onShipYards && square && mast < ShipPlan.Masts.Length)
        {
            var m = ShipPlan.Masts[mast];
            yardRound = m.diameter * 0.45f;
            SailShape.ShipHang(hang, m, set, yardRound);
            r = m.diameter * 0.5f;
        }
        else
        {
            yardRound = YardRound;
            hang.Even(Width, tall, Foot, square ? r + YardRound + SailShape.ClothGap : 0f, square ? 0f : Luff, square ? SailShape.ClothGap * 0.5f + YardRound * 0.5f : float.PositiveInfinity);
        }
        hang.tuck = TucksItsFoot ? SailShape.TuckedUp * set : 0f;
        if (square)
        {
            for (int j = 0; j <= SailShape.Up; j++) hang.clear[j] *= ahead;
            hang.clear[SailShape.Up] = ahead * (r + yardRound);
        }
        yardAt = new Vector3(square ? ahead * (r + yardRound * 0.5f) : 0f, hang.y[SailShape.Up], square ? 0f : -Luff - Width * 0.5f);
        return hang;
    }

    public float HeldOff(int mast) => rig.onShipYards && mast < ShipPlan.Masts.Length ? ShipPlan.Masts[mast].bracedShort : SailShape.SquareHeldOff;

    public void Look(Renderer cloth, int mast)
    {
        if (cloth == null) return;
        var block = new MaterialPropertyBlock();
        cloth.GetPropertyBlock(block);
        float wide = Width, tall = Height;
        if (rig.onShipYards && Design.squareSail && mast < ShipPlan.Masts.Length)
        {
            var m = ShipPlan.Masts[mast];
            wide = m.yards[0].length * 0.96f;
            tall = m.yards[1].high - SailShape.ShipFoot(m);
        }
        block.SetVector(MetresId, new Vector4(wide, tall, Design.squareSail ? 0f : 1f, Design.squareSail ? CanvasBolt : MatStrip));
        cloth.SetPropertyBlock(block);
    }

    public static Mesh Cloth(Vector3[] points)
    {
        const int across = SailShape.Across, up = SailShape.Up;
        var uv = new Vector2[points.Length];
        var tris = new int[across * up * 6];
        for (int j = 0, t = 0; j <= up; j++)
            for (int i = 0; i <= across; i++)
            {
                uv[j * (across + 1) + i] = new Vector2(i / (float)across, j / (float)up);
                if (i == across || j == up) continue;
                int a = j * (across + 1) + i, b = a + 1, c = a + across + 1, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        var cloth = new Mesh { name = "Sail cloth", hideFlags = HideFlags.DontSave };
        cloth.MarkDynamic();
        cloth.vertices = points;
        cloth.uv = uv;
        cloth.triangles = tris;
        return cloth;
    }
}
