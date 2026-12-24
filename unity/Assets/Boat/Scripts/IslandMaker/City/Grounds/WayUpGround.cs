using System.Linq;
using UnityEngine;

// The way up to the city above the clouds as a place in the list: its ground is the sea's bed far down, for what one walks on is WayUpRock's stone and earth and the works along the way.
public sealed class WayUpGround : ITestGround
{
    public static readonly MadePlace[] Places =
    {
        new(WayUp.Key, WayUp.Settlement, () => new WayUpGround(), PeakHangingGround.Places[0].kit)
        {
            ways = () => WayUp.Ways.Select(w => (w.name, w.line.Select(p => new Vector2(p.x, p.z)).ToArray(), w.half)), heights = () => WayUp.Ways,
            glows = new PlaceGlow[] { new(CityLooks.LampFlame, 1.1f), new(CityLooks.OiledLamp, 0.6f, 1.7f), new(CityLooks.Ember, 0.1f, burns: true) },
        },
    };

    static readonly TestPalette Colours = new(new Color(0.3f, 0.36f, 0.2f), new Color(0.4f, 0.42f, 0.26f), new Color(0.5f, 0.48f, 0.38f), new Color(0.4f, 0.38f, 0.32f), new Color(0.36f, 0.35f, 0.31f), new Color(0.4f, 0.39f, 0.36f), new Color(0.26f, 0.27f, 0.25f), new Color(0.38f, 0.37f, 0.35f), new Color(0.6f, 0.6f, 0.58f), new Color(0.5f, 0.5f, 0.46f));

    public string Key => WayUp.Key;
    public float Size => WayUpRock.Size;
    public float Water => 0f;
    public float WaterAt(float x, float z) => 0f;
    public float Folded(float v) => v;
    public TestPalette Palette => Colours;
    public float Height(float x, float z) => -40f;
    public TestLook Look(float x, float z, float height, float slope, float hollow) => new(0f, 0f, 1f, 0f, 0f);
    public TestGroundScatter Scatter() => new();
}
