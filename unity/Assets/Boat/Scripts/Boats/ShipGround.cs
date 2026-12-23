using UnityEngine;

// Where the ship made as a home has her ground tackle worked (ShipMade): on her fore deck and not in the middle of the crew's cabin. The hand on the anchor's line stands at the windlass, the stone hangs outside her at the port cathead, the sea anchor's cone lies furled by the bow and the painter is coiled by the port rail. Where the line and the painter pull at her is not moved (Anchor.cleat, SeaAnchor.stem, BoatGear.PainterCleat), so she lies to them and sails as she did; only where a hand finds them and where they are drawn. Drawn let go, the stone starts at the cathead and comes under the place it pulls from as the line runs out.
public static class ShipGround
{
    public const float UnderTheBow = 6f, ThereBy = 14f, SettlesOver = 3f;

    public static readonly Vector3 Windlass = new(-0.95f, ShipPlan.ForeDeck + 0.72f, 10.6f);
    public static readonly Vector3 Cathead = new(-1.72f, ShipPlan.ForeDeck + 0.5f, 13.2f);
    public static readonly Vector3 StoneHangs = new(-1.72f, ShipPlan.ForeDeck - 0.72f, 13.2f);
    public static readonly Vector3 ConeLies = new(0.6f, ShipPlan.ForeDeck + 0.24f, 11.75f);
    public static readonly Vector3 PainterCoiled = new(-0.6f, ShipPlan.ForeDeck + 0.04f, 11.92f);
    public static readonly Vector3 PainterLeads = new(-1.33f, ShipPlan.ForeDeck + 1.26f, 12.2f);

    public static Vector3 StoneDrawn(Vector3 pullsAt, Vector3 stone, float lineOut)
    {
        var off = StoneHangs - pullsAt;
        float aside = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(UnderTheBow, ThereBy, lineOut)), up = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(lineOut / SettlesOver));
        return stone + new Vector3(off.x * aside, off.y * up, off.z * aside);
    }
}
