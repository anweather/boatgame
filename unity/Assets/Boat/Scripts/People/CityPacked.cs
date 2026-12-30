using System.Linq;
using UnityEngine;

// A great city's people packed for the card (#562), plain sums made on a worker: for each outfit its four figures (FolkLevel) as the crowd's meshes, in one small picture of colours for all the city's outfits, a row a look (CityWardrobe.Looks) of each (#607), the frames of all its acts and where the things in its hands go; the nearest figure's face shapes a point (FolkFace); and of the two nearest figures what of them still shows under a cloak, with its hood up and without (Build.shows), the cloak itself being cloth (CloakBake) in a small picture of its own, a row a look and how wet it is.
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
        public Vector4[][] faces;
        public readonly int[][][] under = new int[2][][];
        public int number, many;

        public float RowOf(int look) => (number * CityWardrobe.Looks + look + 0.5f) / (many * CityWardrobe.Looks);

        public float CloakRowOf(int look, float wet) => (number * CityWardrobe.Looks * CityCloaks.WetSteps + CityCloaks.RowOf(look, wet) + 0.5f) / (many * CityWardrobe.Looks * CityCloaks.WetSteps);
    }

    public readonly CityWardrobe wardrobe;
    public readonly Outfit[] outfits;

    public readonly int wide;
    public readonly Color32[] colours, cloakColours;

    public int High => outfits.Length * CityWardrobe.Looks;
    public int Rows => outfits.Max(o => o.bake.rows);

    readonly PersonAct[] acts;

    public CityPacked(CityWardrobe wardrobe, bool towns = false)
    {
        this.wardrobe = wardrobe;
        acts = (towns ? CityActs.All.Concat(CityActs.InTowns) : CityActs.All).ToArray();
        outfits = new Outfit[wardrobe.builds.Count];
        wide = wardrobe.builds.Max(b => b.shapes.Sum(s => s.painted.Count));
        colours = new Color32[wide * High];
        LowWork.For(0, outfits.Length, i => outfits[i] = Pack(wardrobe.builds[i], i));
        cloakColours = Enumerable.Range(0, outfits.Length).SelectMany(wardrobe.cloaks.Picture).ToArray();
    }

    Outfit Pack(CityWardrobe.Build b, int number)
    {
        var acting = new PersonActing(wardrobe.moves);
        var o = new Outfit { build = b, number = number, many = outfits.Length, bake = new CrowdBake(b.frame, acting, acts) };
        o.things = new ThingsBaked(o.bake, acting);
        for (int l = 0, from = 0; l < CityWardrobe.Levels; from += b.shapes[l++].painted.Count)
        {
            var mesh = o.meshes[l] = new CrowdMesh(b.shapes[l]);
            (o.painted[l], o.bones[l], o.seated[l]) = Laid(mesh, from, wide);
            for (int k = 0; k < CityWardrobe.Looks; k++) wardrobe.rows.Squares(b.looks[k], b.shapes[l]).CopyTo(colours, (number * CityWardrobe.Looks + k) * wide + from);
        }
        o.faces = FolkFace.Shapes.Select(face => o.meshes[(int)FolkLevel.Near].Moves(b.shapes[(int)FolkLevel.Near], face)).ToArray();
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
