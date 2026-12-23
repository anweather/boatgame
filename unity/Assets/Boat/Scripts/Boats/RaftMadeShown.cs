using System.Collections.Generic;
using UnityEngine;

// The raft made a home, drawn over the game's own raft in play (#1656) behind -raft-made: the steps the crew has come by (Earned, a bit a step, handed in by the crew's one book, CrewBookInPlay), or those a script asks for (Redraw), to be looked at. Follow makes her ahead on a worker when they have changed and then lays every raft of theirs again.
public static class RaftMadeShown
{
    const float DaysShown = 14f;
    const int SunOverAWave = 1;
    const string Name = "Raft made";

    static int scripted = -1;

    public static System.Func<int> Earned;

    static RaftDressed Dressed
    {
        get
        {
            int steps = scripted >= 0 ? scripted : Earned?.Invoke() ?? 0;
            var d = RaftDressed.After(0, DaysShown);
            for (int k = 0; k < RaftSteps.All.Length; k++)
                if ((steps & 1 << k) != 0) d.steps.Add((RaftStep)k);
            if (d.Has(RaftStep.SmallThings))
                foreach (var g in RaftSteps.Gifts) d.gifts.Add(g.gift);
            d.mark = SunOverAWave;
            return d;
        }
    }

    static int KeyOf(RaftDressed d)
    {
        int key = 0;
        foreach (var step in d.steps) key |= 1 << (int)step;
        return key;
    }

    static readonly int CullId = Shader.PropertyToID("_Cull");
    static readonly Dictionary<string, Material> thin = new();

    public static bool Dresses(BoatDesign design) => RaftSteps.On && design.awash && !design.carved && design.rowers > 0;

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
    static int laidAs = -1, aheadAs = -1;
    static System.Threading.Tasks.Task<RaftSkins> ahead;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Ahead()
    {
        if (!RaftSteps.On) return;
        MakeAhead(Dressed);
    }

    static void MakeAhead(RaftDressed dressed)
    {
        aheadAs = KeyOf(dressed);
        ahead = LowWork.Run(() => Dressing(dressed));
    }

    public static void Follow()
    {
        if (!RaftSteps.On || laidAs < 0) return;
        var dressed = Dressed;
        int asked = KeyOf(dressed);
        if (asked == laidAs) return;
        if (asked != aheadAs) MakeAhead(dressed);
        else if (ahead.IsCompleted)
            foreach (var b in Every<Boat>.All)
                if (b != null && Dresses(b.design)) DrawAgain(b);
    }

    static RaftSkins Dressing(RaftDressed dressed)
    {
        var skins = RaftMade.Logs(dressed);
        skins.Take(RaftMade.Over(dressed));
        return skins;
    }

    static List<(string id, Mesh mesh)> Laid(RaftDressed dressed)
    {
        int asked = KeyOf(dressed);
        if (laidAs == asked && laid.Count > 0 && laid[0].mesh != null) return laid;
        laid = new List<(string id, Mesh mesh)>();
        laidAs = asked;
        var skins = ahead != null && aheadAs == asked ? ahead.Result : Dressing(dressed);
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
        scripted = (1 << steps) - 1;
        DrawAgain(boat);
    }

    static void DrawAgain(Boat boat)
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
