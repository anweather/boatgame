using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The raft made a home, drawn over the game's own raft in play (#1656) behind -raft-made: every step at once, or those a script asks for (Redraw), to be looked at; with -trade only those the crew has earned (Earn, a bit a step, RaftEarned), every raft of theirs alike. Its shade is thrown by all its looks as two meshes, what is thin from both sides and the rest (#1647), for a shadow has no colour, and from RaftMadeAfar.From metres off all but her woven mats, whose weave is seen from there, is one mesh in the looks' own mean colours. Never compiled in Unity by its maker.
public static class RaftMadeShown
{
    const float DaysShown = 14f;
    const int SunOverAWave = 1;
    const string Name = "Raft made";
    public const string Afar = "Raft made, afar";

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
            d.lampApart = DarkNights.Switched;
            d.poleWaits = FirstLamp.On;
            return d;
        }
    }

    static readonly int CullId = Shader.PropertyToID("_Cull");
    static readonly Dictionary<string, Material> thin = new();

    public static bool Dresses(BoatDesign design) => RaftSteps.On && design.awash && !design.carved && design.rowers > 0;

    public static bool HasMat(Boat boat) => Dresses(boat.design) && (stepsShown & 1 << (int)RaftStep.MatAndBox) != 0;

    public static bool Carries(Boat boat, RaftStep step) => Dresses(boat.design) && (stepsShown & 1 << (int)step) != 0;

    public static bool WaitsForALamp(Boat boat) => Dresses(boat.design) && (stepsShown & 1 << (int)RaftStep.Lamp) == 0;

    public static bool IsDressed(Boat boat) => Dresses(boat.design);

    public static void Draw(Transform look, Boat boat)
    {
        if (!Dresses(boat.design)) return;
        var root = KitDrawn.Root(look, Name);
        var dressed = Dressed;
        var anchorsPost = look.Find("Anchor/Post");
        if (anchorsPost != null) anchorsPost.gameObject.SetActive(!dressed.Has(RaftStep.CarvedPost));
        if (dressed.Has(RaftStep.Lamp)) RaftLamp.Hang(root, boat);
        var drawnNear = new List<MeshRenderer>();
        foreach (var (id, mesh) in Laid(dressed))
        {
            var go = new GameObject(id);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var drawn = go.AddComponent<MeshRenderer>();
            drawn.sharedMaterial = Painted(id);
            drawn.shadowCastingMode = ShadowCastingMode.Off;
            if (!Woven(id)) drawnNear.Add(drawn);
            if (id == CityLooks.RoofHem) RaftHemSway.On(go, mesh, boat);
        }
        OwnMeshes.Wear(root, laid.worn);
        Shade(root);
        RaftMadeAfar.Hang(root, drawnNear, One(root));
    }

    static Material oneLook;

    static bool Woven(string look) => KitMesh.PaintOf(look) == nameof(KitLook.Mat);

    static MeshRenderer One(Transform root)
    {
        if (KitDrawn.Paletted() is not { } palette) return null;
        if (afar == null || afarSteps != laidSteps)
        {
            if (afar != null) Object.Destroy(afar);
            afarSteps = laidSteps;
            afar = new Mesh { name = Afar, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
            var plain = laid.meshes.FindAll(p => !Woven(p.id));
            afar.CombineMeshes(plain.ConvertAll(p => new CombineInstance { mesh = p.mesh, transform = Matrix4x4.identity }).ToArray(), true, true);
            var uvs = new List<Vector2>(afar.vertexCount);
            foreach (var (id, mesh) in plain)
            {
                var at = new Vector2(KitDrawn.PaletteU(id), KitDrawn.PaletteV);
                for (int k = 0; k < mesh.vertexCount; k++) uvs.Add(at);
            }
            afar.SetUVs(0, uvs);
        }
        if (oneLook == null)
        {
            oneLook = new Material(palette) { name = palette.name + " from both sides", hideFlags = HideFlags.DontSave };
            oneLook.SetFloat(CullId, 0f);
        }
        var drawn = new GameObject(Afar).AddComponent<MeshRenderer>();
        drawn.transform.SetParent(root, false);
        drawn.gameObject.AddComponent<MeshFilter>().sharedMesh = afar;
        drawn.sharedMaterial = oneLook;
        drawn.shadowCastingMode = ShadowCastingMode.Off;
        drawn.forceRenderingOff = true;
        return drawn;
    }

    static Mesh afar;
    static int afarSteps = -1;

    static readonly Mesh[] shades = new Mesh[2];
    static int shadedSteps = -1;

    static List<(string id, Mesh mesh)> Side(int side) => laid.meshes.FindAll(p => RaftSkins.SeenFromBothSides.Contains(p.id) == (side == 1));

    static void Shaded()
    {
        shadedSteps = laidSteps;
        for (int side = 0; side < shades.Length; side++)
        {
            if (shades[side] != null) Object.Destroy(shades[side]);
            var parts = Side(side).ConvertAll(p => new CombineInstance { mesh = p.mesh, transform = Matrix4x4.identity });
            shades[side] = new Mesh { name = "Raft's shade", indexFormat = IndexFormat.UInt32 };
            if (parts.Count > 0) shades[side].CombineMeshes(parts.ToArray(), true, true);
        }
    }

    static void Shade(Transform root)
    {
        if (shadedSteps != laidSteps || shades[0] == null) Shaded();
        for (int side = 0; side < shades.Length; side++)
        {
            if (shades[side].vertexCount == 0) continue;
            var go = new GameObject(side == 0 ? "Raft's shade" : "Raft's shade, what is thin");
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = shades[side];
            var drawn = go.AddComponent<MeshRenderer>();
            drawn.sharedMaterial = Painted(Side(side)[0].id);
            drawn.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
    }

    static (List<(string id, Mesh mesh)> meshes, OwnMeshes.Set worn) laid = (new(), null);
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
        KitPaintings.Ahead(System.Linq.Enumerable.Where(skins.skins.Keys, look => !PaintingKept.Has(look)));
        return skins;
    }

    static List<(string id, Mesh mesh)> Laid(RaftDressed dressed)
    {
        if (laidSteps == stepsShown && laid.meshes.Count > 0 && laid.meshes[0].mesh != null) return laid.meshes;
        laidSteps = stepsShown;
        var worn = new OwnMeshes.Set();
        laid = (Meshes(ahead != null && stepsShown == aheadSteps ? ahead.Result : Dressing(dressed), worn), worn);
        return laid.meshes;
    }

    public static void HangLamp(Transform under, Vector3 off)
    {
        var own = new OwnMeshes.Set();
        foreach (var (id, mesh) in Meshes(RaftMadeLamp.Hung(Dressed), own))
        {
            var go = new GameObject(id);
            go.transform.SetParent(under, false);
            go.transform.localPosition = off;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var drawn = go.AddComponent<MeshRenderer>();
            drawn.sharedMaterial = Painted(id);
            drawn.shadowCastingMode = ShadowCastingMode.Off;
        }
        OwnMeshes.Wear(under, own);
    }

    static List<(string id, Mesh mesh)> Meshes(RaftSkins skins, OwnMeshes.Set own)
    {
        var made = new List<(string id, Mesh mesh)>();
        foreach (var (id, piece) in skins.skins)
        {
            if (piece.triangles.Count == 0) continue;
            var mesh = new Mesh { name = id };
            mesh.SetVertices(piece.vertices);
            mesh.SetNormals(piece.normals);
            mesh.SetUVs(0, piece.uvs);
            mesh.SetTriangles(piece.triangles, 0);
            mesh.RecalculateBounds();
            made.Add((id, mesh));
            own.Add(mesh);
        }
        return made;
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
            boat.Gear.RailPeg.DrawAgain();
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
