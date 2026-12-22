// A stand-in for Unity's Matrix4x4 (T14): a transform's local-to-world matrix, made from a place, a turn and a scale, and moving a point or a direction by it as Unity's MultiplyPoint3x4 and MultiplyVector do, or reading a column (GetColumn), in single precision.
namespace UnityEngine
{
    public struct Matrix4x4
    {
        public float m00, m10, m20, m30;
        public float m01, m11, m21, m31;
        public float m02, m12, m22, m32;
        public float m03, m13, m23, m33;

        public static Matrix4x4 identity => TRS(Vector3.zero, Quaternion.identity, new Vector3(1f, 1f, 1f));

        public static Matrix4x4 TRS(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            Vector3 x = rotation * new Vector3(scale.x, 0f, 0f);
            Vector3 y = rotation * new Vector3(0f, scale.y, 0f);
            Vector3 z = rotation * new Vector3(0f, 0f, scale.z);
            return new Matrix4x4
            {
                m00 = x.x,
                m10 = x.y,
                m20 = x.z,
                m01 = y.x,
                m11 = y.y,
                m21 = y.z,
                m02 = z.x,
                m12 = z.y,
                m22 = z.z,
                m03 = position.x,
                m13 = position.y,
                m23 = position.z,
                m33 = 1f,
            };
        }

        public Vector3 MultiplyPoint3x4(Vector3 point) => new Vector3(
            m00 * point.x + m01 * point.y + m02 * point.z + m03,
            m10 * point.x + m11 * point.y + m12 * point.z + m13,
            m20 * point.x + m21 * point.y + m22 * point.z + m23);

        public Vector3 MultiplyVector(Vector3 vector) => new Vector3(
            m00 * vector.x + m01 * vector.y + m02 * vector.z,
            m10 * vector.x + m11 * vector.y + m12 * vector.z,
            m20 * vector.x + m21 * vector.y + m22 * vector.z);

        public Vector4 GetColumn(int index) => index switch
        {
            0 => new Vector4(m00, m10, m20, m30),
            1 => new Vector4(m01, m11, m21, m31),
            2 => new Vector4(m02, m12, m22, m32),
            3 => new Vector4(m03, m13, m23, m33),
            _ => throw new System.IndexOutOfRangeException("Invalid column index!"),
        };
    }
}
