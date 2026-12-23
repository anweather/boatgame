// The little of Unity's Texture2D that Paint.cs paints into, so the game's own paintings are painted here as they stand and read back as pixels.
namespace UnityEngine
{
    public enum TextureFormat { RGB24 }

    public enum TextureWrapMode { Repeat, Clamp }

    public sealed class Texture2D
    {
        public readonly int width, height;
        public string name;
        public TextureWrapMode wrapMode;
        public int anisoLevel;
        public Color[] pixels;

        public Texture2D(int width, int height, TextureFormat format, bool mips)
        {
            this.width = width;
            this.height = height;
        }

        public void SetPixels(Color[] painted) => pixels = painted;

        public void Apply(bool mips) { }
    }
}
