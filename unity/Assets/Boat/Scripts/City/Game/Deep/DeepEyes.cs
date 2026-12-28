using UnityEngine;

// The ten eyes to stand at in the city under the sea and what each looks toward, in the reef's own metres (brief 361): the study's views of the same names (quarters/deep/views.json), for the scripted player (-the-deep-try), the pictures and the counts.
public static class DeepEyes
{
    public readonly struct Eye
    {
        public readonly string name;
        public readonly Vector3 from, to;

        public Eye(string name, Vector3 from, Vector3 to)
        {
            this.name = name;
            this.from = from;
            this.to = to;
        }
    }

    static Vector3 W(float x, float y, float out_) => DeepRock.OnWall(x, y, out_);

    public static readonly Eye[] All =
    {
        new("2-over-the-edge", W(27f, -11.5f, 9f), W(45f, -27f, 3.5f)),
        new("34-a-house", W(33.2f, -13.2f, 10.5f), W(36.6f, -14.2f, 4f)),
        new("6-the-ship", W(29f, -23.5f, 17f), W(42f, -26.5f, 4f)),
        new("9-the-deep-street", W(39f, -42.4f, 7.4f), W(14f, -42.8f, 5.4f)),
        new("10-looking-up", W(12f, -43.3f, 9f), W(6f, -27f, 15.5f)),
        new("11-the-arch", W(62f, -30f, 18f), new Vector3(90f, -24f, 26f)),
        new("19-the-grotto", new Vector3(4f, -25f, -24f), new Vector3(16f, -22f, -45f)),
        new("3-the-market", new Vector3(-9f, -29.3f, -27f), new Vector3(12f, -27.8f, -40f)),
        new("8-the-bell-of-air", DeepRock.BellAt(true) + new Vector3(0.1f, 0.85f, 0.7f), DeepRock.BellAt(true) + new Vector3(-0.5f, 0.42f, -2.3f)),
        new("37-along-the-wall", W(-60f, -21.4f, 7.6f), W(-90f, -23.4f, 11f)),
    };
}
