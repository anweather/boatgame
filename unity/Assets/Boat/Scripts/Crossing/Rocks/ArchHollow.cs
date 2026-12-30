using UnityEngine;

// The way the sea has cut through a rock (SeaRockForm.Arch), as a plain sum: walls that go straight down under the water and lean together over it into a round roof, the crown a little to one side, wider and higher at both mouths than in the middle. Inside says how far within it a place is and which way the stone's face there looks. Near it the stone is smooth, for the sea has worn what stood proud (Smooth).
public sealed class ArchHollow
{
    public const float Smooth = 0.3f, SmoothFor = 1.4f, Round = 2.4f, MouthsWider = 0.011f, MouthsHigher = 0.005f;

    readonly float half, high, aside;

    public ArchHollow(float half, float high, float aside)
    {
        this.half = half;
        this.high = high;
        this.aside = aside;
    }

    public float Inside(Vector3 p, out Vector3 wall)
    {
        float wide = half * (1f + MouthsWider * p.z * p.z), tall = high * (1f + MouthsHigher * p.z * p.z), up = Mathf.Max(0f, p.y) / tall, off = p.x - aside * up;
        float u = Mathf.Abs(off) / wide, sum = Mathf.Pow(u, Round) + Mathf.Pow(up, Round);
        if (sum < 0.01f)
        {
            wall = Vector3.down;
            return half * 0.8f;
        }
        float at = Mathf.Pow(sum, 1f / Round), share = Mathf.Pow(sum, 1f / Round - 1f);
        float x = share * Mathf.Pow(u, Round - 1f) / wide * Mathf.Sign(off), y = share * Mathf.Pow(up, Round - 1f) / tall, steep = Mathf.Sqrt(x * x + y * y);
        wall = new Vector3(-x, -y, 0f) / steep;
        return (1f - at) / steep;
    }
}
