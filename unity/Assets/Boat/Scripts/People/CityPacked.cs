using System.Linq;
using UnityEngine;

// A great city's people packed for the card (#562), plain sums made on a worker: for each outfit its four figures (FolkLevel) as the crowd's meshes, one small picture of colours for all four, a row a look (CityWardrobe.Looks), the frames of all its acts and where the things in its hands go; the nearest figure's face shapes a point (FolkFace); and of the two nearest figures what of them still shows under a cloak, with its hood up and without (Build.shows), the cloak itself being cloth (CloakBake) in a small picture of its own, a row a look and how wet it is.
public sealed class CityPacked
{
    public sealed class Outfit
    {
        public CityWardrobe.Build build;
        public readonly CrowdMesh[] meshes = new CrowdMesh[CityWardrobe.Levels];
        public readonly Vector2[][] painted = new Vector2[CityWardrobe.Levels][];
        public readonly Vector4[][] bones = new Vector4[CityWardrobe.Levels][], seated = new Vector4[CityWardrobe.Levels][];
        public CrowdBake bake;
        public ThingsBaked things;
        public int wide;
        public Color32[] colours, cloakColours;
        public Vector4[][] faces;
        public readonly int[][][] under = new int[2][][];
        public int number;
    }

    public readonly CityWardrobe wardrobe;
    public readonly Outfit[] outfits;

    public static float RowOf(int look) => (look + 0.5f) / CityWardrobe.Looks;

    readonly PersonAct[] acts;

    public CityPacked(CityWardrobe wardrobe, bool towns = false)
    {
        this.wardrobe = wardrobe;
        acts = (towns ? CityActs.All.Concat(CityActs.InTowns) : CityActs.All).ToArray();
        outfits = new Outfit[wardrobe.builds.Count];
        LowWork.For(0, outfits.Length, i => outfits[i] = Pack(wardrobe.builds[i]));
    }

    Outfit Pack(CityWardrobe.Build b)
    {
        var acting = new PersonActing(wardrobe.moves);
        var o = new Outfit { build = b, bake = new CrowdBake(b.frame, acting, acts) };
        o.things = new ThingsBaked(o.bake, acting);
        foreach (var s in b.shapes) o.wide += s.painted.Count;
        o.colours = new Color32[o.wide * CityWardrobe.Looks];
        for (int l = 0, from = 0; l < CityWardrobe.Levels; from += b.shapes[l++].painted.Count)
        {
            var mesh = o.meshes[l] = new CrowdMesh(b.shapes[l]);
            (o.painted[l], o.bones[l], o.seated[l]) = Laid(mesh, from, o.wide);
            for (int k = 0; k < CityWardrobe.Looks; k++) wardrobe.rows.Squares(b.looks[k], b.shapes[l]).CopyTo(o.colours, k * o.wide + from);
        }
        o.faces = FolkFace.Shapes.Select(face => o.meshes[(int)FolkLevel.Near].Moves(b.shapes[(int)FolkLevel.Near], face)).ToArray();
        o.number = wardrobe.builds.IndexOf(b);
        o.cloakColours = wardrobe.cloaks.Picture(o.number);
        for (int l = 0; l < o.under.Length; l++) o.under[l] = new[] { Under(o.meshes[l], b.Shows(l, true)), Under(o.meshes[l], b.Shows(l, false)) };
        return o;
    }

    static int[] Under(CrowdMesh mesh, int[] faces) => faces.SelectMany(f => new[] { mesh.triangles[f * 3], mesh.triangles[f * 3 + 1], mesh.triangles[f * 3 + 2] }).ToArray();

    static (Vector2[] painted, Vector4[] bones, Vector4[] seated) Laid(CrowdMesh mesh, int from, int wide)
    {
        var uv = new Vector2[mesh.Vertices];
        var bones = new Vector4[mesh.Vertices];
        var seated = new Vector4[mesh.Vertices];
        for (int v = 0; v < uv.Length; v++)
        {
            uv[v] = new Vector2((from + mesh.squares[v] + 0.5f) / wide, mesh.parts[v] is PersonPiece.Hat or PersonPiece.Band ? 1f : 0f);
            bones[v] = new Vector4(mesh.first[v], mesh.second[v], mesh.share[v], 0f);
            seated[v] = new Vector4(mesh.seated[v].x, mesh.seated[v].y, mesh.seated[v].z, 0f);
        }
        return (uv, bones, seated);
    }
}
