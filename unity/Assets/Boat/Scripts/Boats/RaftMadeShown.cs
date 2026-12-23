using System.Collections.Generic;
using UnityEngine;

// The raft made a home, drawn over the game's own raft in play (#1656) behind -raft-made: every step at once, or as many as a script asks (Redraw), to be looked at. The cargo rack and the shelter are there only once the crew has bought them (Bought, filled from the crew's one book, CrewBookInPlay), and Follow lays her again when they have; the other steps are not kept yet and are all shown.
public static class RaftMadeShown
{
    const float DaysShown = 14f;
    const int SunOverAWave = 1;
    const string Name = "Raft made";

    static int stepsShown = RaftSteps.All.Length;
    static bool scripted;

    public static System.Func<RaftStep, bool> Bought;

    public static readonly RaftStep[] FromTheStall = { RaftStep.CargoRack, RaftStep.Shelter };

    static RaftDressed Dressed
    {
        get
        {
            var d = RaftDressed.After(stepsShown, DaysShown);
            d.mark = SunOverAWave;
            if (!scripted) d.steps.ExceptWith(NotBought());
            return d;
        }
    }

    static List<RaftStep> NotBought()
    {
        var not = new List<RaftStep>();
        foreach (var step in FromTheStall)
            if (Bought == null || !Bought(step)) not.Add(step);
        return not;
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
        stepsShown = steps;
        scripted = true;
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
