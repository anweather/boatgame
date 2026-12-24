using UnityEngine;

// The small things a kept town is written in (TownKept), each beside how it is read again: a place whole or to the centimetre, a word, a colour, a thousandth, and what may not be there.
public static class TownWords
{
    public static void V(TownPacked w, Vector3 v)
    {
        w.Say(v.x);
        w.Say(v.y);
        w.Say(v.z);
    }

    public static void Word(TownPacked w, string s)
    {
        w.Say(s.Length);
        foreach (char c in s) w.Say(c);
    }

    public static string Word(TownPacked.Read r)
    {
        var s = new char[r.Int()];
        for (int i = 0; i < s.Length; i++) s[i] = (char)r.Int();
        return new string(s);
    }

    public static void C(TownPacked w, Color c)
    {
        w.Say(c.r);
        w.Say(c.g);
        w.Say(c.b);
        w.Say(c.a);
    }

    public static Color C(TownPacked.Read r) => new(r.Float(), r.Float(), r.Float(), r.Float());

    public static int Fine(float v) => Mathf.RoundToInt(v * 1000f);

    public static void Centimetres(TownPacked w, Vector3 v)
    {
        w.Say(Mathf.RoundToInt(v.x * 100f));
        w.Say(Mathf.RoundToInt(v.y * 100f));
        w.Say(Mathf.RoundToInt(v.z * 100f));
    }

    public static Vector3 Centimetres(TownPacked.Read r) => new(r.Int() * 0.01f, r.Int() * 0.01f, r.Int() * 0.01f);

    public static void Maybe(TownPacked w, Vector3? v)
    {
        w.Say(v.HasValue ? 1 : 0);
        if (v is { } there) V(w, there);
    }

    public static Vector3? Maybe(TownPacked.Read r) => r.Int() == 1 ? r.V() : null;
}
