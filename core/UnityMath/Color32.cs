// A stand-in for Unity's Color32 (I16): a colour in four bytes, turned to and from Color as UnityEngine.Color32 turns them, for the game's pure code that keeps a grid's colours small (the grass's ground).
namespace UnityEngine
{
    public struct Color32 : System.IEquatable<Color32>
    {
        public byte r, g, b, a;

        public Color32(byte r, byte g, byte b, byte a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }

        public static implicit operator Color32(Color c) => new Color32((byte)Mathf.Round(Mathf.Clamp01(c.r) * 255f), (byte)Mathf.Round(Mathf.Clamp01(c.g) * 255f), (byte)Mathf.Round(Mathf.Clamp01(c.b) * 255f), (byte)Mathf.Round(Mathf.Clamp01(c.a) * 255f));

        public static implicit operator Color(Color32 c) => new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);

        public bool Equals(Color32 other) => r == other.r && g == other.g && b == other.b && a == other.a;

        public override bool Equals(object other) => other is Color32 c && Equals(c);

        public override int GetHashCode() => (r << 24) | (g << 16) | (b << 8) | a;

        public override string ToString() => $"RGBA({r}, {g}, {b}, {a})";
    }
}
