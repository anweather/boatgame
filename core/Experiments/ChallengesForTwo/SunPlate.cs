using UnityEngine;

// The sun in a plate: the wreck's hold is black and half its floor is gone. One stands on the deck with a polished plate and throws the sun down through the grating; the other walks where it falls.
public sealed class SunPlate : Challenge
{
    const int Wide = 5, Long = 13;
    const float Cell = 1.1f, Floor0 = 0.6f, Roof = 3.4f, Lags = 3.5f, Bright = 1.25f;
    static readonly string[] Boards =
    {
        "#####", "##.##", "#..##", "##.#.", ".#.##", ".##.#", "..###", "#.#..", "###.#", "#.###", "##..#", ".####", "#####",
    };

    Vector3 spot = new Vector3(0f, Floor0, 1.5f);
    float cloud;
    readonly float[] fell = { -9f, -9f };
    int deepest;

    public SunPlate()
    {
        float x = Wide * Cell / 2f, z = Long * Cell;
        Block(-x - 0.4f, -x, -1.5f, Roof, -3f, z + 3f, Wood);
        Block(x, x + 0.4f, -1.5f, Roof, -3f, z + 3f, Wood);
        Block(-x, x, -1.5f, Floor0, -3f, 0f, Wood);
        Block(-x, x, -1.5f, Floor0, z, z + 3f, Wood);
        Block(-x, x, -1.5f, Roof, z + 3f, z + 3.4f, Wood);
        Block(x + 0.4f, x + 3.4f, -1.5f, Roof, -3f, z + 3f, Pale);
        for (int k = 0; k < Long; k++)
            for (int i = 0; i < Wide; i++)
                if (Boards[k][i] == '#') Block(-x + i * Cell + 0.02f, -x + (i + 1) * Cell - 0.02f, Floor0 - 0.12f, Floor0, k * Cell + 0.02f, (k + 1) * Cell - 0.02f, (i + k) % 3 == 0 ? Pale : Wood);
        Starts(0, x + 1.2f, 0f, -0.9f);
        two[0].at.y = Roof;
        Starts(1, 0f, -2f, 0f);
        two[1].at.y = Floor0;
    }

    public override float Ground(float x, float z) => -1f + Hill(x, z, -16f, 10f, 11f, 5f) + Hill(x, z, 18f, 20f, 12f, 4f) - 1.6f * Mathf.SmoothStep(0f, 1f, (Mathf.Abs(z - 7f) - 18f) / 12f);
    public override Vector4 Darkness => new Vector4(-Wide * Cell / 2f, -3f, Wide * Cell / 2f, Long * Cell + 3f);
    public override Vector4 Spot => new Vector4(spot.x, spot.y, spot.z, Bright * (1f - cloud));
    public override float Restful(int who) => who == 0 ? -0.95f : -0.4f;
    public static float Lid => Roof;
    public override float Along => Mathf.Clamp01(two[1].at.z / (Long * Cell + 1f));

    protected override void Rules(float dt)
    {
        Body holder = two[0], walker = two[1];
        Vector3 sight = holder.Sight, eyes = holder.Eyes, to = spot;
        if (sight.y < -0.05f)
        {
            float t = (Floor0 - eyes.y) / sight.y;
            to = eyes + sight * t;
        }
        to.x = Mathf.Clamp(to.x, -Wide * Cell / 2f, Wide * Cell / 2f);
        to.z = Mathf.Clamp(to.z, -3f, Long * Cell + 3f);
        to.y = Floor0;
        spot += (to - spot) * Mathf.Min(1f, Lags * dt);
        cloud = Mathf.MoveTowards(cloud, Mathf.Repeat(clock, 12f) > 9.2f ? 1f : 0f, 1.6f * dt);
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            bool inside = Mathf.Abs(b.at.x) < Wide * Cell / 2f && b.at.z > -3f && b.at.z < Long * Cell + 3f;
            if (!inside || b.at.y > -0.4f || clock - fell[who] < 1f) continue;
            fell[who] = clock;
            slips++;
            Heard(Splash);
            b.Falls(0.8f);
            b.at = new Vector3(0f, Floor0 + 0.05f, -1.6f);
            b.goes = Vector3.zero;
            Says(who, "Brrr!", 1f);
        }
        holder.at.x = Mathf.Clamp(holder.at.x, Wide * Cell / 2f + 0.2f, Wide * Cell / 2f + 3f);
        holder.at.z = Mathf.Clamp(holder.at.z, -2.6f, Long * Cell + 2.6f);
        deepest = Mathf.Max(deepest, (int)(walker.at.z / Cell));
        if (walker.at.z > Long * Cell + 1.2f && walker.at.y > 0.3f) Ends();
    }

    static readonly int[] Aside = { 1, 1, 0, 0, 0, 1, 1, 1, 2, 2, 2, 2, 2, 3, 4, 4, 4, 3, 3 }, Ahead = { 0, 1, 1, 2, 3, 3, 4, 5, 5, 6, 7, 8, 9, 9, 9, 10, 11, 11, 12 };

    static Vector3 Way(int n)
    {
        n = Mathf.Clamp(n, 0, Aside.Length - 1);
        return new Vector3((Aside[n] - 2) * Cell, 0f, (Ahead[n] + 0.5f) * Cell);
    }

    static int Near(Vector3 at)
    {
        int best = -1;
        float least = at.z < 0f ? 0.6f : 99f;
        for (int n = 0; n < Aside.Length; n++)
        {
            Vector3 d = at - Way(n);
            float m = Mathf.Abs(d.x) + Mathf.Abs(d.z);
            if (m > least) continue;
            least = m;
            best = n;
        }
        return best;
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        int k = Near(two[1].at), last = Aside.Length - 1;
        if (who == 0)
        {
            Friend.Goes(ref w, b, new Vector3(Wide * Cell / 2f + 0.7f, 0f, two[1].at.z + 0.6f), 0.3f, 0.7f);
            Vector3 next = k < 0 ? Way(0) : (Way(k) + Way(k + 1) + Way(k + 2)) / 3f;
            if (f.Wrong((int)(clock / 4f))) next.x += 1.4f;
            if (k >= last - 1) next = new Vector3(0f, 0f, Long * Cell + 1f);
            Friend.Looks(ref w, b, new Vector3(next.x, Floor0, next.z));
            Says(who, cloud > 0.5f ? "Wait! A cloud!" : "Go where the light is!", cloud > 0.5f ? 3f : 7f);
            return;
        }
        bool dark = f.Hears(cloud > 0.4f ? 1 : 0, Tick) == 1;
        Friend.Looks(ref w, b, new Vector3(spot.x, Floor0, spot.z + 0.6f));
        if (dark)
        {
            Says(who, "I see nothing!", 5f);
            return;
        }
        if (k == last || b.at.z > Long * Cell)
        {
            Friend.Goes(ref w, b, new Vector3(Way(last).x, 0f, Long * Cell + 1.8f), 0.1f, 0.6f);
            return;
        }
        Vector3 to = Way(k + 1), lit = to - spot;
        lit.y = 0f;
        bool sees = lit.magnitude < Bright + 0.3f;
        if (!sees && f.Wrong(80 + (int)(clock / 5f)) && f.Wrong(180 + (int)(clock / 5f))) to = spot;
        else if (!sees) return;
        Friend.Goes(ref w, b, to, 0.06f, 0.38f);
    }

    protected override void Things(Shown s, int viewer)
    {
        float x = Wide * Cell / 2f, z = Long * Cell;
        for (int i = 0; i < 15; i++) s.Boxed(new Vector3(0f, Roof - 0.06f, -2.6f + i * 1.35f), new Vector3(x * 2f, 0.1f, 0.1f), 0f, Pale);
        for (int i = -1; i <= 1; i++) s.Boxed(new Vector3(i * 1.4f, Roof - 0.06f, z / 2f), new Vector3(0.1f, 0.1f, z + 6f), 0f, Pale);
        Body holder = two[0];
        Vector3 plate = holder.Eyes + holder.Ahead * 0.55f + holder.Aside * 0.34f - new Vector3(0f, 0.3f, 0f);
        s.glow = 0.9f * (1f - cloud);
        float across = viewer == 0 ? 0.22f : 0.42f;
        s.Turned(Shown.Ball, plate, new Vector3(across, across, 0.05f), holder.yaw, holder.pitch, 0f, new Color(1f, 0.86f, 0.5f));
        if (cloud < 0.5f) s.Bar(plate, spot, 0.03f, new Color(1f, 0.95f, 0.75f));
        s.glow = 0f;
        s.Boxed(new Vector3(0f, Floor0 + 0.3f, z + 2.2f), new Vector3(1f, 0.6f, 0.7f), 0.2f, Pale);
        s.Bar(new Vector3(0f, Roof, z + 5f), new Vector3(-1.6f, 10f, z + 6f), 0.4f, Wood);
    }
}
