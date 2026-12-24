using UnityEngine;

// What keeps with a whale (#1502): five terns that wheel over her while she is up, for what her passing stirs to the top, and draw off high while she is deep; and nine fish that ride the still water at her chin and flanks. Plain sums of her pose and the clock, for the eye only.
public static class WhaleFollowers
{
    public const int Birds = 5, Fish = 9;

    public static (Vector3 at, Vector3 going) Bird(WhalePose p, int i, double world)
    {
        float a = Seeded.Unit(p.group.seed, i, 21), b = Seeded.Unit(p.group.seed, i, 22), round = 9f + 7f * a, wide = 7f + 11f * b;
        float turn = (float)(world / round % 1.0) * Mathf.PI * 2f * (i % 2 == 0 ? 1f : -1f) + a * 6.28f, deep = Mathf.Clamp01((-p.at[5].y - 5f) / 14f);
        float high = Mathf.Lerp(3.5f + 5f * b + 1.8f * Mathf.Sin(turn * 2f + b * 6f), 26f + 9f * a, deep), out_ = Mathf.Lerp(wide, wide + 26f, deep);
        var middle = new Vector2(p.at[4].x, p.at[4].z);
        var at = new Vector3(middle.x + Mathf.Sin(turn) * out_, high, middle.y + Mathf.Cos(turn) * out_ * 0.75f);
        float way = i % 2 == 0 ? 1f : -1f;
        var going = new Vector3(Mathf.Cos(turn) * out_ * way, 1.8f * Mathf.Cos(turn * 2f + b * 6f) * 2f * way * (1f - deep), -Mathf.Sin(turn) * out_ * 0.75f * way) * (Mathf.PI * 2f / round);
        return (at, going);
    }

    public static (Vector3 at, Vector3 going) Swimmer(WhalePose p, int i, double world)
    {
        float a = Seeded.Unit(p.group.seed, i, 31), b = Seeded.Unit(p.group.seed, i, 32), sway = Mathf.Sin((float)(world / (2f + 3f * a) % 1.0) * Mathf.PI * 2f + b * 6f);
        float s = 0.6f + 5.5f * a, side = i % 2 == 0 ? 1f : -1f;
        var at = p.Point(s, side * (WhaleShape.Ring(s).wide + 0.35f + 0.5f * b), -0.9f - 0.6f * b + 0.15f * sway);
        return (at, p.along[(int)(s / WhalePose.JointAt(1))]);
    }
}
