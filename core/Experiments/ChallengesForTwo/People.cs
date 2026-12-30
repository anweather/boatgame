using UnityEngine;

// The two as they are drawn: a round body, a face that shows where it looks, a straw hat, arms that go where the hands are. Whoever looks sees only their own arms.
public static class People
{
    public static void Draws(Shown s, Body b, int who, bool own, bool speaks, float clock)
    {
        Color shirt = who == 0 ? Challenge.Red : Challenge.Teal, legs = new Color(0.32f, 0.27f, 0.22f);
        Vector3 up = new Vector3(0f, 1f, 0f), ahead = b.Ahead, aside = b.Aside, foot = b.at;
        if (b.lies > 0f)
        {
            if (own) return;
            Lies(s, b, shirt, legs);
            return;
        }
        float low = b.seated ? -0.45f : 0f, swing = Mathf.Sin(b.stride * 3.4f) * Mathf.Min(1f, new Vector3(b.goes.x, 0f, b.goes.z).magnitude / 2f) * 0.32f;
        if (own)
        {
            Mine(s, b, false, shirt, clock);
            Mine(s, b, true, shirt, clock);
            return;
        }
        Arm(s, b, false, shirt, low, clock);
        Arm(s, b, true, shirt, low, clock);
        Vector3 hips = foot + up * (0.78f + low), neck = foot + up * (1.36f + low);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 hip = hips + aside * (0.11f * side), sole = b.seated ? foot + aside * (0.13f * side) + ahead * 0.5f + up * 0.08f : foot + aside * (0.12f * side) + ahead * (swing * side) + up * 0.05f;
            s.Bar(hip, sole, 0.17f, legs);
            s.Turned(Shown.Ball, sole + ahead * 0.06f, new Vector3(0.17f, 0.12f, 0.3f), b.yaw, 0f, 0f, Challenge.Skin);
        }
        s.Turned(Shown.Ball, (hips + neck) * 0.5f, new Vector3(0.52f, 0.86f, 0.4f), b.yaw, 0f, 0f, shirt);
        Vector3 head = foot + up * (1.58f + low), sight = b.Sight;
        s.Balled(head, 0.36f, Challenge.Skin);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 eye = head + sight * 0.15f + aside * (0.075f * side) + up * 0.04f;
            s.Balled(eye, 0.085f, Challenge.Foam);
            s.Balled(eye + sight * 0.03f, 0.05f, Challenge.Dark);
        }
        float open = speaks ? 0.05f + 0.05f * Mathf.Abs(Mathf.Sin(clock * 17f)) : 0.02f;
        s.Turned(Shown.Ball, head + sight * 0.165f - up * 0.075f, new Vector3(0.11f, open, 0.04f), b.yaw, 0f, 0f, Challenge.Dark);
        s.Turned(Shown.Post, head + up * 0.13f, new Vector3(0.66f, 0.03f, 0.66f), b.yaw, 0f, 0f, Challenge.Straw);
        s.Turned(Shown.Cone, head + up * 0.25f, new Vector3(0.38f, 0.24f, 0.38f), b.yaw, 0f, 0f, Challenge.Straw);
    }

    public static Vector3 Seen(Body b, bool right, bool raised)
    {
        Vector3 up = Vector3.Cross(b.Sight, b.Aside);
        return b.Eyes + b.Sight * (raised ? 0.5f : 0.62f) + b.Aside * (right ? 0.3f : -0.3f) + up * (raised ? 0.12f : -0.24f);
    }

    static void Mine(Shown s, Body b, bool right, Color shirt, float clock)
    {
        bool closed = right ? b.right : b.left, took = right ? b.rightTook : b.leftTook;
        bool sore = right ? b.rightSore : b.leftSore;
        if (!closed && !took && !sore) return;
        Vector3 hand = Seen(b, right, !took && !sore) + (sore && !took ? b.Aside * (0.03f * Mathf.Sin(clock * 38f)) : Vector3.zero), from = hand - b.Sight * 0.35f + b.Aside * (right ? 0.12f : -0.12f) - Vector3.Cross(b.Sight, b.Aside) * 0.3f, wrist = hand + (from - hand) * 0.45f;
        s.Bar(from, wrist, 0.13f, shirt);
        s.Bar(wrist, hand, 0.085f, Challenge.Skin);
        s.Balled(hand, 0.12f, Challenge.Skin);
    }

    static void Arm(Shown s, Body b, bool right, Color shirt, float low, float clock)
    {
        bool closed = right ? b.right : b.left, took = right ? b.rightTook : b.leftTook;
        Vector3 shoulder = b.at + b.Aside * (right ? 0.27f : -0.27f) + new Vector3(0f, 1.28f + low, 0f), hand = b.Hand(right, closed && !took);
        bool flies = !b.stands && !b.swims && !b.seated && !took && Mathf.Abs(b.goes.y) > 4.8f;
        if (flies) hand = shoulder + new Vector3(0f, 0.35f + 0.25f * Mathf.Sin(clock * 21f + (right ? 2f : 0f)), 0f) + b.Aside * ((right ? 0.55f : -0.55f) + 0.1f * Mathf.Cos(clock * 21f));
        else if (!took && !closed && (right ? b.rightSore : b.leftSore)) hand += b.Aside * (0.05f * Mathf.Sin(clock * 38f));
        else if (!closed && !took) hand = shoulder + b.Ahead * (0.16f + (right ? -0.2f : 0.2f) * Mathf.Sin(b.stride * 3.4f)) + new Vector3(0f, -0.5f, 0f);
        Vector3 elbow = (shoulder + hand) * 0.5f + b.Aside * (right ? 0.08f : -0.08f) - new Vector3(0f, 0.06f, 0f);
        s.Bar(shoulder, elbow, 0.14f, shirt);
        s.Bar(elbow, hand, 0.1f, Challenge.Skin);
        s.Balled(hand, 0.14f, Challenge.Skin);
    }

    static void Lies(Shown s, Body b, Color shirt, Color legs)
    {
        Vector3 at = b.at + new Vector3(0f, 0.22f, 0f), way = b.Ahead;
        s.Turned(Shown.Ball, at, new Vector3(0.52f, 0.4f, 0.86f), b.yaw, 0f, 0f, shirt);
        s.Balled(at - way * 0.6f, 0.36f, Challenge.Skin);
        for (int side = -1; side <= 1; side += 2)
        {
            s.Bar(at + way * 0.35f + b.Aside * (0.12f * side), at + way * 0.8f + b.Aside * (0.24f * side) + new Vector3(0f, 0.5f, 0f), 0.16f, legs);
            s.Bar(at - way * 0.25f + b.Aside * (0.2f * side), at - way * 0.3f + b.Aside * (0.7f * side) + new Vector3(0f, 0.15f, 0f), 0.11f, Challenge.Skin);
        }
        s.Turned(Shown.Cone, at - way * 0.95f + new Vector3(0f, -0.08f, 0f), new Vector3(0.6f, 0.25f, 0.6f), b.yaw, 0f, 0.4f, Challenge.Straw);
    }
}
