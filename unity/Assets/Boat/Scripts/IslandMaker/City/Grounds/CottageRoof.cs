using UnityEngine;

// A cottage's thatch as it is laid (C146, the user on the villages' flat orange slabs): a gabled roof, its ridge along the cottage's length, each slope laid in coats of straw a hand's depth thick, each coat proud of the one above so the slope shows its layers, a thick rounded eave, a run of rolls each a little fuller or more sagged than the next, a ridge roll over the top, the gables built up in the wall's own stuff; a lived-in cottage's roof seen from below on its rafters, a ridge pole and tie beams across, all smoke-blackened, its gables lined as its walls are.
public static class CottageRoof
{
    public const float Eave = 0.45f, Verge = 0.3f, Coat = 0.32f, CoatLong = 0.85f, CoatProud = 0.035f, EaveThick = 0.5f, EaveNotch = 0.08f, EaveRun = 0.7f, EaveDeep = 0.62f, RidgeRoll = 0.34f, RafterEvery = 0.62f, UnderShingle = 0.14f, Rafter = 0.11f, TieEvery = 1.9f, Tie = 0.15f, SootThick = 0.012f;

    static float U(int i, int j, int salt) => 0.5f + 0.5f * TestGround.Hash(i, j, salt);

    public static float Pitch(float deep, float rise) => Mathf.Atan2(rise, deep * 0.5f);

    public static float Underside(float z, float deep, float eaves, float rise)
    {
        float half = deep * 0.5f;
        return eaves + (half - Mathf.Abs(z - half)) * rise / half;
    }

    public static void Thatched(KitRecipe r, string look, string gable, string lining, float wide, float deep, float eaves, float rise, float t, int seed, bool open)
    {
        float a = Pitch(deep, rise), half = deep * 0.5f;
        float slope = (half + Eave) / Mathf.Cos(a);
        float length = wide + 2f * Verge;
        r.Begin(KitPart.Wall, gable);
        foreach (float x in new[] { t * 0.5f, wide - t * 0.5f })
            r.Add(SolidShape.Prism, gable, new Vector3(x, eaves + rise * 0.5f - 0.01f, half), new Vector3(deep, rise + 0.02f, t), Quaternion.Euler(0f, 90f, 0f));
        float plate = t * Mathf.Tan(a);
        r.Box(gable, new Vector3(0f, eaves - 0.01f, t * 0.4f), new Vector3(wide, eaves + plate, t));
        r.Box(gable, new Vector3(0f, eaves - 0.01f, deep - t), new Vector3(wide, eaves + plate, deep - t * 0.4f));
        r.Begin(KitPart.Pitch, look);
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1f : 1f;
            var down = new Vector3(0f, -Mathf.Sin(a), sign * Mathf.Cos(a));
            var outward = new Vector3(0f, Mathf.Cos(a), sign * Mathf.Sin(a));
            var turn = Quaternion.LookRotation(down, outward);
            var ridge = new Vector3(wide * 0.5f, eaves + rise, half);
            int coats = Mathf.Max(2, Mathf.CeilToInt((slope - EaveThick) / CoatLong));
            float each = (slope - 0.4f) / coats;
            for (int c = 0; c < coats; c++)
            {
                float from = -0.15f + c * each, to = from + each + 0.2f;
                float proud = Coat * 0.5f + CoatProud * c;
                var mid = ridge + down * ((from + to) * 0.5f) + outward * proud;
                r.Add(SolidShape.Box, look, mid, new Vector3(length + 0.04f * c, Coat + CoatProud * c * 2f, to - from), turn);
            }
            float roll = EaveThick + 2f * CoatProud * (coats - 1);
            int k = 0;
            for (float x = -Verge; x < wide + Verge - 0.1f; k++)
            {
                int salt = seed + side * 31;
                float piece = Mathf.Min(wide + Verge - x, EaveRun * (0.7f + 0.6f * U(k, salt, 1301)));
                float sag = EaveNotch * (U(k, salt, 1303) - 0.5f);
                float thick = roll * (0.9f + 0.18f * U(k, salt, 1305));
                var mid = ridge + down * (slope - EaveDeep * 0.5f + sag) + outward * (thick * 0.5f);
                mid.x = x + piece * 0.5f;
                float tilt = 1.5f * TestGround.Hash(k, salt, 1307);
                r.Add(SolidShape.Round, look, mid, new Vector3(thick, piece + 0.12f, EaveDeep), turn * Quaternion.Euler(tilt, 0f, 90f));
                x += piece;
            }
        }
        r.Add(SolidShape.Round, look, new Vector3(wide * 0.5f, eaves + rise + Coat * 0.9f, half), new Vector3(RidgeRoll * 1.4f, length - 0.1f, RidgeRoll), Quaternion.Euler(0f, 0f, 90f));
        if (open) Underneath(r, lining, wide, deep, eaves, rise, t, a);
    }

    public static void Underneath(KitRecipe r, string lining, float wide, float deep, float eaves, float rise, float t, float a)
    {
        float half = deep * 0.5f, l = QuarterPieces.LiningThick;
        float inner = half - t;
        r.Begin(KitPart.Wall, lining);
        foreach (float x in new[] { t + l * 0.5f, wide - t - l * 0.5f })
            r.Add(SolidShape.Prism, lining, new Vector3(x, eaves + inner * Mathf.Tan(a) * 0.5f - 0.02f, half), new Vector3(deep - 2f * t, inner * Mathf.Tan(a), l), Quaternion.Euler(0f, 90f, 0f));
        string soot = CityLooks.Soot + KitMesh.Sheltered, timber = CityLooks.OldLog + KitMesh.Sooted;
        float slope = (half - t) / Mathf.Cos(a);
        r.Begin(KitPart.Pitch, soot);
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1f : 1f;
            var down = new Vector3(0f, -Mathf.Sin(a), sign * Mathf.Cos(a));
            var outward = new Vector3(0f, Mathf.Cos(a), sign * Mathf.Sin(a));
            var turn = Quaternion.LookRotation(down, outward);
            var ridge = new Vector3(wide * 0.5f, eaves + rise, half);
            r.Add(SolidShape.Box, soot, ridge + down * (slope * 0.5f) - outward * (SootThick * 0.5f), new Vector3(wide - 2f * t, SootThick, slope), turn);
            r.Begin(KitPart.Beam, timber);
            for (float x = t + 0.15f; x < wide - t - 0.1f; x += RafterEvery)
                r.Add(SolidShape.Round, timber, ridge + down * (slope * 0.5f) - outward * (SootThick + Rafter * 0.5f) + Vector3.right * (x - wide * 0.5f), new Vector3(Rafter, slope, Rafter * 1.2f), turn * Quaternion.Euler(90f, 0f, 0f));
            r.Begin(KitPart.Pitch, soot);
        }
        r.Begin(KitPart.Beam, timber);
        r.Add(SolidShape.Round, timber, new Vector3(wide * 0.5f, eaves + rise - 0.12f, half), new Vector3(0.16f, wide - 2f * t, 0.16f), Quaternion.Euler(0f, 0f, 90f));
        int ties = Mathf.Max(1, Mathf.RoundToInt((wide - 2f * t) / TieEvery));
        for (int i = 0; i < ties; i++)
        {
            float x = t + (wide - 2f * t) * (i + 0.5f) / ties;
            r.Add(SolidShape.Box, timber, new Vector3(x, eaves - Tie * 0.5f, half), new Vector3(Tie, Tie * 1.1f, deep - 2f * t + 0.1f), Quaternion.identity);
        }
    }
}
