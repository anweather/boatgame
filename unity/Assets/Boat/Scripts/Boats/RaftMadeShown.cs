using System.Collections.Generic;
using UnityEngine;

// The raft made a home, drawn over the game's own raft in play (#1656) behind -raft-made: every step at once, or those a script asks for (Redraw), to be looked at; with -trade only those the crew has earned (Earn, a bit a step, RaftEarned), every raft of theirs alike. Never compiled in Unity by its maker.
public static class RaftMadeShown
{
    const float DaysShown = 14f;
    const int SunOverAWave = 1;
    const string Name = "Raft made";

    static readonly int Whole = (1 << RaftSteps.All.Length) - 1;

    static int stepsShown = Whole;

    static RaftDressed Dressed
    {
        get
        {
            var d = RaftDressed.After(0, DaysShown);
            for (int k = 0; k < RaftSteps.All.Length; k++)
                if ((stepsShown & 1 << k) != 0) d.steps.Add((RaftStep)k);
            if (d.Has(RaftStep.SmallThings))
                foreach (var g in RaftSteps.Gifts) d.gifts.Add(g.gift);
            d.mark = SunOverAWave;
            return d;
        }
    }

    static readonly int CullId = Shader.PropertyToID("_Cull");
    static readonly Dictionary<string, Material> thin = new();

    public static bool Dresses(BoatDesign design) => RaftSteps.On && design.awash && !design.carved && design.rowers > 0;

    public static bool HasMat(Boat boat) => Dresses(boat.design) && (stepsShown & 1 << (int)RaftStep.MatAndBox) != 0;

    public static bool IsDressed(Boat boat) => Dresses(boat.design);

    public static void Draw(Transform look, Boat boat)
    {
        if (!Dresses(boat.design)) return;
        var root = KitDrawn.Root(look, Name);
        var dressed = Dressed;
        var anchorsPost = look.Find("Anchor/Post");
        if (anchorsPost != null) anchorsPost.gameObject.SetActive(!dressed.Has(RaftStep.CarvedPost));
        if (dressed.Has(RaftStep.Lamp)) RaftLamp.Hang(root, boat);
        foreach (var (id, mesh) in Laid(dressed))
        {
            var go = new GameObject(id);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = Painted(id);
        }
    }

    static List<(string id, Mesh mesh)> laid = new();
    static int laidSteps = -1;
    static System.Threading.Tasks.Task<RaftSkins> ahead;
    static int aheadSteps = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Ahead()
    {
        if (!RaftSteps.On) return;
        var dressed = Dressed;
        aheadSteps = stepsShown;
        ahead = LowWork.Run(() => Dressing(dressed));
    }

    static RaftSkins Dressing(RaftDressed dressed)
    {
        var skins = RaftMade.Logs(dressed);
        skins.Take(RaftMade.Over(dressed));
        KitPaintings.Ahead(skins.skins.Keys);
        return skins;
    }

    static List<(string id, Mesh mesh)> Laid(RaftDressed dressed)
    {
        if (laidSteps == stepsShown && laid.Count > 0 && laid[0].mesh != null) return laid;
        laid = new List<(string id, Mesh mesh)>();
        laidSteps = stepsShown;
        var skins = ahead != null && stepsShown == aheadSteps ? ahead.Result : Dressing(dressed);
        foreach (var (id, piece) in skins.skins)
        {
            if (piece.triangles.Count == 0) continue;
            var mesh = new Mesh { name = id };
            mesh.SetVertices(piece.vertices);
            mesh.SetNormals(piece.normals);
            mesh.SetUVs(0, piece.uvs);
            mesh.SetTriangles(piece.triangles, 0);
            mesh.RecalculateBounds();
            laid.Add((id, mesh));
        }
        return laid;
    }

    public static void Redraw(Boat boat, int steps)
    {
        stepsShown = (1 << steps) - 1;
        Again(boat);
    }

    public static void EarnFrom(int steps) => stepsShown = steps;

    public static void Earn(int steps)
    {
        if (steps == stepsShown) return;
        stepsShown = steps;
        foreach (var boat in Every<Boat>.All)
            if (boat != null && Dresses(boat.design)) Again(boat);
    }

    static void Again(Boat boat)
    {
        foreach (var t in boat.GetComponentsInChildren<Transform>(true))
        {
            if (t.name != Name) continue;
            var look = t.parent;
            t.name = "Raft made before";
            Object.Destroy(t.gameObject);
            Draw(look, boat);
            Rigged(look, boat);
            return;
        }
    }

    public static void Rigged(Transform look, Boat boat)
    {
        if (!Dresses(boat.design)) return;
        var sail = look.Find("Rig/Boom/Sail");
        var dressed = Dressed;
        if (sail != null) RaftMark.Show(sail.GetComponent<Renderer>(), dressed.mark, dressed.Has(RaftStep.PaintedSail));
    }

    static Material Painted(string id)
    {
        var own = KitDrawn.Material(id);
        if (own == null || !RaftSkins.SeenFromBothSides.Contains(id)) return own;
        if (thin.TryGetValue(id, out var made) && made != null) return made;
        made = new Material(own) { name = own.name + " from both sides" };
        made.SetFloat(CullId, 0f);
        return thin[id] = made;
    }
}
