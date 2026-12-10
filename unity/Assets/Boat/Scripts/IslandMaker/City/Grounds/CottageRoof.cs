using UnityEngine;

// A cottage's thatch as it is laid (C146, the user on the villages' flat orange slabs, and on the starting village's huts): a gabled roof, its ridge along the cottage's length, each slope a solid body of straw a hand's depth thick in the kit's look with its courses, frayed lower edges and hanging strands laid over it as the huts' are (GabledThatch, drawn by the test ground), a ridge roll over the top, the gables built up in the wall's own stuff; a lived-in cottage's roof seen from below on its rafters, a ridge pole and tie beams across, all smoke-blackened, its gables lined as its walls are.
public static class CottageRoof
{
    public const float Eave = 0.45f, Verge = 0.3f, BodyShort = 0.06f, RidgeUp = 0.06f, RidgeRoll = 0.34f, RafterEvery = 0.55f, UnderShingle = 0.14f, Rafter = 0.13f, Purlin = 0.14f, TieEvery = 1.9f, Tie = 0.15f, SootThick = 0.012f;

    static readonly float[] Purlins = { 0.36f, 0.7f };

    static float U(int i, int j, int salt) => 0.5f + 0.5f * TestGround.Hash(i, j, salt);

    public static float Pitch(float deep, float rise) => Mathf.Atan2(rise, deep * 0.5f);

    public static float Underside(float z, float deep, float eaves, float rise)
    {
        float half = deep * 0.5f;
        return eaves + (half - Mathf.Abs(z - half)) * rise / half;
    }

    public static void Thatched(KitRecipe r, string look, string gable, string lining, float wide, float deep, float eaves, float rise, float t, int seed, bool open, float vergeLo = Verge, float vergeHi = Verge, bool gables = true)
    {
        float a = Pitch(deep, rise), half = deep * 0.5f;
        float slope = (half + Eave) / Mathf.Cos(a);
        float length = wide + vergeLo + vergeHi, middle = (wide + vergeHi - vergeLo) * 0.5f;
        r.Begin(KitPart.Wall, gable);
        if (gables)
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
            var ridge = new Vector3(middle, eaves + rise, half);
            float from = -0.1f, to = slope - BodyShort;
            r.Add(SolidShape.Box, look, ridge + down * ((from + to) * 0.5f) + outward * (GabledThatch.Body * 0.5f), new Vector3(length - BodyShort, GabledThatch.Body, to - from), turn);
        }
        bool turf = look == CityLooks.Turf;
        r.thatches.Add(new GabledThatch.Laid(wide, deep, eaves, rise, Eave, vergeLo, seed, look == CityLooks.OldThatch, turf, vergeHi));
        if (turf) TurfLogs(r, wide, deep, eaves, rise, seed, vergeLo, vergeHi);
        r.Add(SolidShape.Smooth, look, new Vector3(middle, eaves + rise + GabledThatch.Body + RidgeUp, half), new Vector3(RidgeRoll * 1.4f, length - 0.1f, RidgeRoll), Quaternion.Euler(0f, 0f, 90f));
        if (open) Underneath(r, lining, wide, deep, eaves, rise, t, a);
    }

    public static void TurfLogs(KitRecipe r, float wide, float deep, float eaves, float rise, int seed, float vergeLo = Verge, float vergeHi = Verge)
    {
        float a = Pitch(deep, rise), half = deep * 0.5f;
        float slope = (half + Eave) / Mathf.Cos(a);
        string log = CityLooks.OldLog;
        r.Begin(KitPart.Beam, log);
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1f : 1f;
            var down = new Vector3(0f, -Mathf.Sin(a), sign * Mathf.Cos(a));
            var outward = new Vector3(0f, Mathf.Cos(a), sign * Mathf.Sin(a));
            var ridge = new Vector3((wide + vergeHi - vergeLo) * 0.5f, eaves + rise, half);
            float thick = 2f * GabledThatch.TurfLog * (0.9f + 0.2f * U(seed, side, 1601));
            r.Add(SolidShape.Smooth, log, ridge + down * (slope - 0.03f) + outward * (thick * 0.5f - 0.01f), new Vector3(thick, wide + vergeLo + vergeHi - 0.05f, thick), Quaternion.Euler(0f, 0f, 90f));
        }
    }

    public static void Underneath(KitRecipe r, string lining, float wide, float deep, float eaves, float rise, float t, float a)
    {
        float half = deep * 0.5f, l = QuarterPieces.LiningThick;
        float inner = half - t;
        r.Begin(KitPart.Wall, lining);
        foreach (float x in new[] { t + l * 0.5f, wide - t - l * 0.5f })
            r.Add(SolidShape.Prism, lining, new Vector3(x, eaves + inner * Mathf.Tan(a) * 0.5f - 0.02f, half), new Vector3(deep - 2f * t, inner * Mathf.Tan(a), l), Quaternion.Euler(0f, 90f, 0f));
        string soot = CityLooks.OldThatch + KitMesh.Sooted, timber = CityLooks.OldLog + KitMesh.Sooted;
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
            foreach (float at in Purlins)
                r.Add(SolidShape.Round, timber, ridge + down * (slope * at) - outward * (SootThick + Rafter * 1.2f + Purlin * 0.5f), new Vector3(Purlin, wide - 2f * t, Purlin), turn * Quaternion.Euler(0f, 0f, 90f));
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
