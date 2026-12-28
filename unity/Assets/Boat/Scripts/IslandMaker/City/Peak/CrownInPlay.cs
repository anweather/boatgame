using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The crown of the peak as its file holds it for play (-town peak-hanging, TownSpots.Upon): its houses, bridges, stairs, people and lamps without its rock, which is one with the peak's (CrownSolid, PeakRock), begun on the Sill where the ladder way from the goats' ledge ends (PeakWays.LadderHead), and nothing but air for ground. Who falls between its pinnacles is lost from Under down to Rocks; the ladder way and the town below are not its air.
public sealed class CrownInPlay : ITestGround
{
    public const float Air = -60f, Under = -5f, Rocks = -62f, PaneLights = 0.3f, LadderTo = 272f, LadderBack = 180f;

    public static readonly Vector3 Begins = PeakWays.LadderHead - PeakWays.CrownAt, Faces = new(268f, 4f, 186f);

    public static readonly Vector3[] Eyes =
    {
        Begins, new(250f, 4f, 190f), new(304.4f, 44f, 176.6f), new(315f, 46f, 217f), new(318f, 57f, 264f),
        new(326f, 60f, 312.5f), new(286.5f, 74f, 354.5f), new(272f, 96f, 374f), new(391f, 53f, 244.4f), new(246f, 57.6f, 280f),
    };

    public static MadePlace Of(MadePlace drawn) => new(PeakCrown.Key, () => PeakCrown.Settlement(false), () => new CrownInPlay(), drawn.kit)
    {
        people = drawn.people, folk = drawn.folk, glows = drawn.glows.Append(new PlaceGlow(CityLooks.Glow, 0.45f, PaneLights)).ToArray(), heights = CrownSolid.Ways, dress = PersonDress.Coat, begins = (Begins, Faces), lost = Lost, eyes = Eyes,
        chair = new PlaceChair(PeakWorks.FerryChair, PeakCrown.Plan.chairFrom, PeakCrown.Plan.chairTo, PeakWorks.ChairSags, PeakWorks.ChairWide, PeakWorks.ChairDeep),
        wholeUnderfoot = true, meets = look => look != CrownParts.Net && look != CrownParts.Cloth,
    };

    public static bool Lost(Vector3 at) => at.y < Under && at.y > Rocks && (at.x > LadderTo || at.z > LadderBack);

    static readonly PeakDrawn drawn = new();

    public string Key => PeakCrown.Key;
    public float Size => 512f;
    public float Water => -20f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestPalette Palette => drawn.Palette;
    public float Height(float x, float z) => Air;
    public float Stands(float x, float z) => drawn.Stands(x, z);
    public TestLook Look(float x, float z, float height, float slope, float hollow) => new(0f, 0f, 1f, 0f, 0f);
    public TestGroundScatter Scatter() => new();
}
