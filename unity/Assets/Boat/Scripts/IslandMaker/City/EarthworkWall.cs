using System.Collections.Generic;
using UnityEngine;

// A stretch of a retaining wall holding a levelled square, a terrace or a street in its hill, as a kit recipe (#1783, brief 491): the city's own stone (EarthworkLooks) in courses that lie at one height all over the city, so they run level from one stretch into the next and a climbing street cuts across them, toothed where stretches meet; leaning into the hill by WallLean, footed on big stones, laced with a dark band every BandEvery courses, under a coping, with a parapet over it where one could fall. Kept ones are pale and whole, old ones grey, forsaken ones have lost stones. Its x runs along the stretch, z into the hill from the outer edge of its top, y up from its top's left end; ground is that end's own height. EarthworksLaid (City/Look) stands them.
public static class EarthworkWall
{
    public const string Name = "retaining wall";
    public const float WallThick = 0.8f, WallLean = 0.12f, CopingHigh = 0.13f, CopingOver = 0.05f, ParapetHigh = 0.6f, ParapetThick = 0.36f, Under = 0.45f, Joint = 0.018f, FootHigh = 0.5f;
    public const int BandEvery = 5;

    static float U(int seed, int k) => Seeded.Unit(seed, 49100 + k);

    public const float CourseEvery = 0.36f, ToothBy = 0.2f, Overlap = 0.05f;

    static float Toothed(int course) => (course & 1) == 0 ? -ToothBy : ToothBy * 0.5f;

    public static float CourseFoot(int k) => k * CourseEvery + 0.1f * Seeded.Unit(491, k) - (k % BandEvery == 1 ? 0.1f : 0f);

    public static float At(IReadOnlyList<float> along, float x, float length)
    {
        float t = Mathf.Clamp(x / Mathf.Max(length, 1e-3f), 0f, 1f) * (along.Count - 1);
        int k = Mathf.Min(Mathf.FloorToInt(t), along.Count - 2);
        return Mathf.Lerp(along[k], along[k + 1], t - k);
    }

    public const float PostEvery = 1.5f, PostThick = 0.24f, BoardHigh = 0.27f, BoardThick = 0.07f, PostOver = 0.22f, RailHigh = 0.95f;

    static KitRecipe Boarded(string kit, EarthworkLooks looks, float length, IReadOnlyList<float> drops, float climbs, bool parapet, EarthworkWear wear, int seed)
    {
        var r = new KitRecipe(kit, Name, BuildingRole.Street, true, length, WallThick, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Wall, looks.stone);
        var climbing = Quaternion.Euler(0f, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg);
        float deepest = Under, slant = length * Mathf.Sqrt(1f + climbs * climbs);
        foreach (float d in drops) deepest = Mathf.Max(deepest, d + Under);
        r.block.Add(new KitSolid(SolidShape.Box, looks.old, -1, new Vector3(length * 0.5f, climbs * length * 0.5f - deepest * 0.5f, 0.2f), new Vector3(slant, deepest, 0.2f), climbing, 0, 0f, BoneForm.Plain));
        r.Plain(SolidShape.Box, looks.stone, new Vector3(length * 0.5f, climbs * length * 0.5f - deepest * 0.5f, 0.16f), new Vector3(slant, deepest, 0.12f), climbing);
        r.Plain(SolidShape.Box, looks.coping, new Vector3(length * 0.5f, climbs * length * 0.5f + 0.03f, 0.16f), new Vector3(slant, 0.08f, 0.36f), climbing);
        r.Fine();
        for (int c = 0; c * BoardHigh < deepest; c++)
        {
            float y = -(c + 0.5f) * BoardHigh, split = length * Mathf.Lerp(0.3f, 0.7f, U(seed, 300 + c));
            foreach (var (from, to) in new[] { (0f, split), (split, length) })
            {
                float mid = (from + to) * 0.5f;
                int salt = 400 + c * 7 + (from > 0f ? 3 : 0);
                if (-y - BoardHigh * 0.5f > At(drops, mid, length) + Under) continue;
                string look = U(seed, salt) < wear.Green * 0.4f ? looks.mossed : U(seed, salt + 1) < 0.25f + 0.4f * wear.age ? looks.old : looks.stone;
                r.Add(SolidShape.Box, look, new Vector3(mid, climbs * mid + y, 0.16f + 0.02f * U(seed, salt + 2)), new Vector3((to - from) * slant / length - 0.012f, BoardHigh - 0.014f, BoardThick), climbing);
            }
        }
        int posts = Mathf.Max(1, Mathf.RoundToInt(length / PostEvery));
        for (int k = 0; k < posts; k++)
        {
            float x = length * (k + 0.5f) / posts, over = parapet ? RailHigh : PostOver * (0.5f + U(seed, 500 + k)), drop = At(drops, x, length) + Under;
            r.Add(SolidShape.Round, looks.boarded, new Vector3(x, climbs * x + (over - drop) * 0.5f, 0f), new Vector3(PostThick, drop + over, PostThick), Quaternion.Euler(2.5f * (U(seed, 520 + k) - 0.2f), 0f, 3f * (U(seed, 540 + k) - 0.5f)));
        }
        r.Add(SolidShape.Box, looks.coping, new Vector3(length * 0.5f, climbs * length * 0.5f + 0.02f, 0.2f), new Vector3(slant, 0.06f, 0.24f), climbing);
        if (parapet) r.Add(SolidShape.Round, looks.boarded, new Vector3(length * 0.5f, climbs * length * 0.5f + RailHigh - 0.08f, 0f), new Vector3(0.1f, slant + 0.1f, 0.1f), climbing * Quaternion.Euler(0f, 0f, 90f));
        r.FineTo();
        r.Shut("posts and boards holding the ground behind them: walked along, not entered");
        return r;
    }

    public const float BedHigh = 2.6f, DarkBeds = 0.1f, BedLeans = 26f;
    public const int MostBeds = 5;

    const float HidesBehind = 0.45f, BackedFrom = 1.2f;

    static KitRecipe Faced(string kit, EarthworkLooks looks, float length, IReadOnlyList<float> drops, float climbs, bool parapet, EarthworkWear wear, int seed, Vector2 ends)
    {
        var r = new KitRecipe(kit, Name, BuildingRole.Street, true, length, WallThick, seed) { Bones = BoneForm.Plain, dressed = true };
        if (looks.living) parapet = false;
        r.Begin(KitPart.Wall, looks.face);
        float deepest = Under, thick = parapet ? ParapetThick : WallThick, over = parapet ? ParapetHigh : 0f, slope = Mathf.Sqrt(1f + climbs * climbs), top = climbs * length * 0.5f;
        foreach (float d in drops) deepest = Mathf.Max(deepest, d + Under);
        float left = Mathf.Min(0f, -WallThick * ends.x), right = Mathf.Max(0f, -WallThick * ends.y), mid = (length + left + right) * 0.5f, slant = (length + right - left) * slope;
        var climbing = Quaternion.Euler(0f, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg);
        var leans = Quaternion.Euler(Mathf.Atan(WallLean) * Mathf.Rad2Deg, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg);
        void Both(string look, Vector3 at, Vector3 size, Quaternion turn, bool near = true)
        {
            if (near) r.Add(SolidShape.Box, look, at, size, turn);
            r.Plain(SolidShape.Box, look, at, size, turn);
        }
        Both(looks.face, new Vector3(mid, top - deepest * 0.5f, 0.35f - WallLean * deepest * 0.5f), new Vector3(slant, deepest, 0.7f), leans);
        if (WallLean * deepest > HidesBehind) Both(looks.face, new Vector3(mid, top - (deepest + BackedFrom) * 0.5f, 0.5f), new Vector3(slant, deepest - BackedFrom, 0.4f), climbing);
        if (parapet) Both(looks.face, new Vector3(mid, top + over * 0.5f - 0.02f, thick * 0.5f + 0.01f), new Vector3(slant, over + 0.04f, thick - 0.02f), climbing);
        float least = Mathf.Min(0f, climbs * length), most = Mathf.Max(0f, climbs * length) + over;
        int beds = looks.living ? Mathf.Clamp(Mathf.RoundToInt((most - least + deepest) / BedHigh), 1, MostBeds) : 1;
        float bed = (most - least + deepest) / beds;
        for (int k = 0; k < beds; k++)
            r.block.Add(new KitSolid(SolidShape.Box, looks.living && beds > 1 && (k == 0 || U(seed, 1200 + k) < DarkBeds) ? looks.face + KitMesh.Worn : looks.face, -1, new Vector3(length * 0.5f, least - deepest + bed * (k + 0.5f), 0.35f), new Vector3(length, bed, 0.7f), looks.living ? Quaternion.Euler(BedLeans, 0f, 0f) : Quaternion.identity, 0, 0f, BoneForm.Plain));
        if (looks.living)
        {
            r.Shut("the living rock left when a ledge was cut: walked along, not entered");
            return r;
        }
        Both(looks.step ?? looks.face, new Vector3(mid, top + over + CopingHigh * 0.5f, (thick - CopingOver) * 0.5f), new Vector3(slant, CopingHigh, thick + CopingOver), climbing, false);
        r.Fine();
        Coping(r, looks, length, climbs, parapet ? -0.03f : 0f, thick + (parapet ? 0.05f : 0f), over, wear, seed, left, right);
        r.FineTo();
        r.Shut("a wall holding the ground behind it: walked along, not entered");
        return r;
    }

    public static KitRecipe Make(string kit, EarthworkLooks looks, float length, IReadOnlyList<float> drops, float climbs, float ground, bool parapet, EarthworkWear wear, int seed, Vector2 ends = default)
    {
        if (looks.boarded != null) return Boarded(kit, looks, length, drops, climbs, parapet, wear, seed);
        if (looks.face != null) return Faced(kit, looks, length, drops, climbs, parapet, wear, seed, ends);
        var r = new KitRecipe(kit, Name, BuildingRole.Street, true, length, WallThick, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Wall, looks.stone);
        float lowest = 0f, highest = Mathf.Max(0f, climbs * length);
        for (int k = 0; k < drops.Count; k++) lowest = Mathf.Min(lowest, climbs * length * k / (drops.Count - 1) - drops[k] - Under);
        var joint = new GrownSkin(looks.joint, GrownShown.Whole, false);
        r.grown.Add(joint);
        float Top(float x) => climbs * x;
        for (int k = 0; k + 1 < drops.Count; k++)
        {
            float x0 = length * k / (drops.Count - 1), x1 = length * (k + 1) / (drops.Count - 1);
            Vector3 P(float x, float under) => new(x, Top(x) - under, 0.05f - WallLean * under);
            EarthworkFace.Quad(joint, P(x0, drops[k] + Under), P(x0, 0f), P(x1, 0f), P(x1, drops[k + 1] + Under));
        }
        float deepest = Under;
        foreach (float d in drops) deepest = Mathf.Max(deepest, d + Under);
        float left = Mathf.Min(0f, -WallThick * ends.x), right = Mathf.Max(0f, -WallThick * ends.y);
        Painted(r, looks, length, drops, climbs, ground, parapet, lowest, highest, left, right);
        r.block.Add(new KitSolid(SolidShape.Box, looks.old, -1, new Vector3(length * 0.5f, (lowest + highest) * 0.5f, 0.3f), new Vector3(length, highest - lowest, 0.7f), Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Fine();
        for (int c = Mathf.FloorToInt((ground + lowest) / CourseEvery) - 1; CourseFoot(c) - ground < highest; c++)
        {
            float bottom = CourseFoot(c) - ground, top = CourseFoot(c + 1) - ground, x = Toothed(c) + left, end = length + Toothed(c) + right;
            bool band = looks.band != null && c % BandEvery == 0;
            int salt = (c & 1023) * 211;
            while (x < end - 0.05f)
            {
                salt += 7;
                float drop = At(drops, x + 0.3f, length), foot = Top(x + 0.3f) - drop;
                bool low = bottom < foot + FootHigh * 0.5f;
                float wide = band ? Mathf.Lerp(0.22f, 0.42f, U(seed, salt)) : low ? Mathf.Lerp(0.7f, 1.2f, U(seed, salt)) : Mathf.Lerp(0.42f, 0.95f, U(seed, salt));
                if (end - x - wide < 0.3f) wide = end - x;
                float mid = x + wide * 0.5f, upTo = Mathf.Min(top, Top(mid) + 0.02f);
                x += wide;
                if (upTo - bottom < 0.05f || top < foot - 0.25f) continue;
                if (U(seed, salt + 1) < (1f - wear.upkeep) * 0.07f && upTo < Top(mid) - 0.1f) continue;
                float slip = (1f - wear.upkeep) * 0.05f, juts = (U(seed, salt + 2) - 0.5f) * (0.035f + slip) + (low ? 0.05f : 0f), tall = upTo - bottom, y = (upTo + bottom) * 0.5f;
                string look = band ? looks.band : low && looks.foot != null ? looks.foot : U(seed, salt + 3) < wear.Green * 0.55f ? looks.mossed : U(seed, salt + 4) < 0.18f + wear.age * 0.45f * (1.15f - wear.upkeep) ? looks.old : looks.stone;
                r.Add(SolidShape.Box, look, new Vector3(mid, y, 0.15f - WallLean * (Top(mid) - y) - juts), new Vector3(wide - Joint, tall - Joint, 0.3f), Quaternion.Euler(Mathf.Atan(WallLean) * Mathf.Rad2Deg, (U(seed, salt + 5) - 0.5f) * 40f * slip, (U(seed, salt + 6) - 0.5f) * 60f * slip));
            }
        }
        if (parapet) Parapet(r, looks, length, climbs, wear, seed, left, right);
        else Coping(r, looks, length, climbs, 0f, WallThick, 0f, wear, seed, left, right);
        r.FineTo();
        EarthworkFace.Mitre(r, length, WallThick, ends);
        r.Shut("a wall holding the ground behind it: walked along, not entered");
        return r;
    }

    static void Painted(KitRecipe r, EarthworkLooks looks, float length, IReadOnlyList<float> drops, float climbs, float ground, bool parapet, float lowest, float highest, float left, float right)
    {
        float deepest = Under, top = climbs * length * 0.5f, over = parapet ? ParapetHigh : 0f, slant = (length + right - left) * Mathf.Sqrt(1f + climbs * climbs), mid = (length + left + right) * 0.5f, least = float.MaxValue;
        foreach (float d in drops) (deepest, least) = (Mathf.Max(deepest, d + Under), Mathf.Min(least, d));
        var leans = Quaternion.Euler(Mathf.Atan(WallLean) * Mathf.Rad2Deg, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg);
        var climbing = Quaternion.Euler(0f, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg);
        r.Plain(SolidShape.Box, looks.stone, new Vector3(mid, top - deepest * 0.5f, 0.35f - WallLean * deepest * 0.5f), new Vector3(slant, deepest, 0.7f), leans);
        float thick = parapet ? ParapetThick : WallThick;
        if (parapet) r.Plain(SolidShape.Box, looks.stone, new Vector3(mid, top + over * 0.5f, thick * 0.5f), new Vector3(slant, over, thick), climbing);
        r.Plain(SolidShape.Box, looks.coping, new Vector3(mid, top + over + CopingHigh * 0.5f, (thick - CopingOver) * 0.5f), new Vector3(slant, CopingHigh, thick + CopingOver), climbing);
        if (looks.band == null) return;
        for (int c = Mathf.CeilToInt((ground + lowest) / CourseEvery / BandEvery) * BandEvery; CourseFoot(c) - ground < highest; c += BandEvery)
        {
            float y0 = CourseFoot(c) - ground, y1 = CourseFoot(c + 1) - ground, y = (y0 + y1) * 0.5f;
            if (y0 < Mathf.Max(0f, climbs * length) - least || y1 > Mathf.Min(0f, climbs * length)) continue;
            r.Plain(SolidShape.Box, looks.band, new Vector3(mid, y, 0.13f - WallLean * (top - y)), new Vector3(length + right - left, y1 - y0, 0.3f), Quaternion.Euler(Mathf.Atan(WallLean) * Mathf.Rad2Deg, 0f, 0f));
        }
    }

    static void Coping(KitRecipe r, EarthworkLooks looks, float length, float climbs, float z0, float z1, float y, EarthworkWear wear, int seed, float left, float right)
    {
        length += right;
        float x = left - Overlap;
        for (int k = 0; x < length; k++)
        {
            float wide = Mathf.Lerp(0.6f, 1.1f, U(seed, 900 + k * 3));
            if (length + Overlap - x - wide < 0.35f) wide = length + Overlap - x;
            float mid = x + wide * 0.5f;
            x += wide;
            if (wear.Forsaken && U(seed, 901 + k * 3) < 0.3f) continue;
            string look = U(seed, 902 + k * 3) < wear.Green ? looks.mossed : looks.step ?? looks.face ?? looks.coping;
            r.Add(SolidShape.Box, look, new Vector3(mid, y + climbs * mid + CopingHigh * 0.5f + 0.02f, (z0 + z1 - CopingOver) * 0.5f), new Vector3(wide - Joint, CopingHigh, z1 - z0 + CopingOver), Quaternion.Euler(0f, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg + (U(seed, 903 + k) - 0.5f) * 6f * (1f - wear.upkeep)));
        }
    }

    static void Parapet(KitRecipe r, EarthworkLooks looks, float length, float climbs, EarthworkWear wear, int seed, float left, float right)
    {
        r.Add(SolidShape.Box, looks.old, new Vector3(length * 0.5f, climbs * length * 0.5f + 0.03f, WallThick * 0.5f + 0.1f), new Vector3(length, 0.07f, WallThick - 0.2f), Quaternion.Euler(0f, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg));
        for (int c = 0; c < 2; c++)
        {
            float x = left - Overlap, end = length + right;
            for (int k = 0; x < end; k++)
            {
                int salt = 1200 + c * 300 + k * 4;
                float wide = Mathf.Lerp(0.45f, 0.9f, U(seed, salt));
                if (end + Overlap - x - wide < 0.3f) wide = end + Overlap - x;
                float mid = x + wide * 0.5f, tall = ParapetHigh * 0.5f;
                x += wide;
                if (wear.Forsaken && c == 1 && U(seed, salt + 1) < 0.35f) continue;
                string look = U(seed, salt + 2) < wear.Green * 0.4f ? looks.mossed : U(seed, salt + 3) < 0.2f + wear.age * 0.3f ? looks.old : looks.stone;
                r.Add(SolidShape.Box, look, new Vector3(mid, climbs * mid + tall * (c + 0.5f), ParapetThick * 0.5f + (U(seed, salt + 2) - 0.5f) * 0.02f), new Vector3(wide - Joint, tall - Joint, ParapetThick), Quaternion.Euler(0f, 0f, Mathf.Atan(climbs) * Mathf.Rad2Deg));
            }
        }
        Coping(r, looks, length, climbs, -0.03f, ParapetThick + 0.05f, ParapetHigh, wear, seed + 1, left, right);
    }
}
