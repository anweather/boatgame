// How a brook sounds (#1819): each small fall and each quick stretch a riffle's sound, soft, heard from farther than the water is seen among its ferns; asked as a river's sounds are (RiverHeard).
using UnityEngine;

public static class BrookHeard
{
    public const int Every = 8;

    public static RiverHeard Of(BrookLand land)
    {
        var heard = new RiverHeard(p => land.before(p) + 0.2f);
        foreach (var brook in land.brooks)
            for (int from = 0; from < brook.steps.Length; from += Every)
            {
                float drops = 0f, quick = 0f;
                int to = Mathf.Min(from + Every, brook.steps.Length);
                for (int k = from; k < to; k++) (drops, quick) = (drops + brook.steps[k].drop, quick + brook.steps[k].quick / Every);
                var s = brook.steps[(from + to) / 2 - ((from + to) / 2 == brook.steps.Length ? 1 : 0)];
                float strength = Mathf.Clamp((0.25f + drops * 1.1f + quick * 0.4f) * (0.25f + 0.5f * s.half), 0.05f, 0.7f);
                heard.points[RiverHeard.Riffle].Add(new RiverSounding { at = new Vector3(s.at.x, s.level + 0.1f, s.at.y), strength = strength });
            }
        return heard;
    }
}
