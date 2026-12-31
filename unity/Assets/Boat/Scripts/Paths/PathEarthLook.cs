using UnityEngine;

// The path kit's earth by the ground it crosses (C172): for each PathGround, the tint laid over the island's own worn
// earth and how far it goes to pale dust, and how much of the dry cracks, the rut, the damp in hollows and the stones it
// shows. A lawn's path is the hill path's earth as it was (F63) and the rest are measured against it. Handed to the
// shaders as a small table, a texel a kind in two rows (Bytes), read by PathKit.hlsl.
public static class PathEarthLook
{
    public struct Kind
    {
        public Vector3 tint;
        public float dust, cracks, rut, damp, stones;
        public Vector3 dustHue;
    }

    public static readonly Vector3 GreyDust = new(1.3f, 1.2f, 1.02f), SandDust = new(3.5f, 2.85f, 1.56f);
    public const float HueMost = 4f;

    public static Kind Of(PathGround ground) => ground switch
    {
        PathGround.DryGrass => new Kind { tint = new Vector3(1f, 0.96f, 0.88f), dust = 0.3f, cracks = 1f, rut = 0.7f, damp = 0f, stones = 0.8f },
        PathGround.Sand => new Kind { tint = new Vector3(1f, 0.97f, 0.9f), dust = 0.75f, cracks = 0f, rut = 0.4f, damp = 0f, stones = 0.15f, dustHue = SandDust },
        PathGround.ForestFloor => new Kind { tint = new Vector3(0.72f, 0.64f, 0.56f), dust = 0f, cracks = 0.15f, rut = 0.8f, damp = 0.7f, stones = 0.5f },
        PathGround.Mould => new Kind { tint = new Vector3(0.3f, 0.33f, 0.4f), dust = 0f, cracks = 0f, rut = 0.4f, damp = 1f, stones = 0.45f },
        PathGround.Rock => new Kind { tint = new Vector3(0.86f, 0.87f, 0.9f), dust = 0.2f, cracks = 0.3f, rut = 0f, damp = 0f, stones = 1f },
        _ => new Kind { tint = Vector3.one, dust = 0f, cracks = 1f, rut = 1f, damp = 0f, stones = 1f },
    };

    public const int Rows = 3;

    public static byte[] Bytes()
    {
        var bytes = new byte[PathNear.Kinds * Rows * 4];
        for (int k = 0; k < PathNear.Kinds; k++)
        {
            var kind = Of((PathGround)k);
            Put(bytes, k, kind.tint.x, kind.tint.y, kind.tint.z, kind.dust);
            Put(bytes, PathNear.Kinds + k, kind.cracks, kind.rut, kind.damp, kind.stones);
            var hue = (kind.dustHue == Vector3.zero ? GreyDust : kind.dustHue) / HueMost;
            Put(bytes, PathNear.Kinds * 2 + k, hue.x, hue.y, hue.z, 1f);
        }
        return bytes;
    }

    static void Put(byte[] bytes, int texel, float r, float g, float b, float a)
    {
        bytes[texel * 4] = Byte(r);
        bytes[texel * 4 + 1] = Byte(g);
        bytes[texel * 4 + 2] = Byte(b);
        bytes[texel * 4 + 3] = Byte(a);
    }

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);
}
