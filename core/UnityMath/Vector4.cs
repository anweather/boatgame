// A stand-in for Unity's Vector4 (T16): four floats, as the gusts' waves are kept.
namespace UnityEngine
{
    public struct Vector4
    {
        public float x, y, z, w;

        public Vector4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static Vector4 zero => new Vector4(0f, 0f, 0f, 0f);
    }
}
