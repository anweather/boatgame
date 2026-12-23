using UnityEngine;

// Ken Perlin's improved noise on a plane, standing in for Unity's Mathf.PerlinNoise (its permutation, gradients and 0.69 and 1.483 scale as remembered, never set beside Unity's own numbers), so the sky bench can hold a view's weather by hand (Sky.ForcedAt).
public static class Perlin
{
    static readonly int[] Order =
    {
        151, 160, 137, 91, 90, 15, 131, 13, 201, 95, 96, 53, 194, 233, 7, 225, 140, 36, 103, 30, 69, 142, 8, 99, 37, 240, 21, 10, 23,
        190, 6, 148, 247, 120, 234, 75, 0, 26, 197, 62, 94, 252, 219, 203, 117, 35, 11, 32, 57, 177, 33, 88, 237, 149, 56, 87, 174, 20,
        125, 136, 171, 168, 68, 175, 74, 165, 71, 134, 139, 48, 27, 166, 77, 146, 158, 231, 83, 111, 229, 122, 60, 211, 133, 230, 220,
        105, 92, 41, 55, 46, 245, 40, 244, 102, 143, 54, 65, 25, 63, 161, 1, 216, 80, 73, 209, 76, 132, 187, 208, 89, 18, 169, 200, 196,
        135, 130, 116, 188, 159, 86, 164, 100, 109, 198, 173, 186, 3, 64, 52, 217, 226, 250, 124, 123, 5, 202, 38, 147, 118, 126, 255,
        82, 85, 212, 207, 206, 59, 227, 47, 16, 58, 17, 182, 189, 28, 42, 223, 183, 170, 213, 119, 248, 152, 2, 44, 154, 163, 70, 221,
        153, 101, 155, 167, 43, 172, 9, 129, 22, 39, 253, 19, 98, 108, 110, 79, 113, 224, 232, 178, 185, 112, 104, 218, 246, 97, 228,
        251, 34, 242, 193, 238, 210, 144, 12, 191, 179, 162, 241, 81, 51, 145, 235, 249, 14, 239, 107, 49, 192, 214, 31, 181, 199, 106,
        157, 184, 84, 204, 176, 115, 121, 50, 45, 127, 4, 150, 254, 138, 236, 205, 93, 222, 114, 67, 29, 24, 72, 243, 141, 128, 195, 78,
        66, 215, 61, 156, 180,
    };

    static int At(int i) => Order[i & 255];

    static float Fade(float t) => t * t * t * (t * (t * 6f - 15f) + 10f);

    static float Slope(int hash, float x, float y)
    {
        int h = hash & 15;
        float u = h < 8 ? x : y;
        float v = h < 4 ? y : h == 12 || h == 14 ? x : 0f;
        return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
    }

    public static float Noise(float x, float y)
    {
        x = Mathf.Abs(x);
        y = Mathf.Abs(y);
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        x -= i;
        y -= j;
        float u = Fade(x), v = Fade(y);
        int a = At(i & 255) + (j & 255), b = At((i & 255) + 1) + (j & 255);
        float n = Mathf.Lerp(
            Mathf.Lerp(Slope(At(At(a)), x, y), Slope(At(At(b)), x - 1f, y), u),
            Mathf.Lerp(Slope(At(At(a + 1)), x, y - 1f), Slope(At(At(b + 1)), x - 1f, y - 1f), u), v);
        return (n + 0.69f) / 1.483f;
    }
}
