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

        public float this[int index]
        {
            get => index == 0 ? x : index == 1 ? y : index == 2 ? z : w;
            set
            {
                if (index == 0) x = value;
                else if (index == 1) y = value;
                else if (index == 2) z = value;
                else w = value;
            }
        }

        public static Vector4 zero => new Vector4(0f, 0f, 0f, 0f);

        public static implicit operator Vector4(Vector3 v) => new(v.x, v.y, v.z, 0f);

        public static implicit operator Vector3(Vector4 v) => new(v.x, v.y, v.z);
    }
}
