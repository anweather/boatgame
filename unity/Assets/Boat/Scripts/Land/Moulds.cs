using UnityEngine;

// The sandcastle moulds (B99, GLOSSARY: mould): small carved wooden buckets, one lying on the sand by the village's dock and one by the wreck on the starting island. A mould is a loose thing (LooseThings keeps it, ids from FirstId); let go looking at a mound tall enough, it stamps a castle on it (Sandcastles) and lies beside it.
public static class Moulds
{
    public const int FirstId = 60, Places = 2, AtTheVillage = 0, ByTheWreck = 1;
    public const float Width = 0.26f, Height = 0.22f, Mass = 0.6f;

    static readonly Vector3[] placeAt = new Vector3[Places];
    static readonly bool[] placed = new bool[Places];

    public static void SetPlace(int i, Vector3 at)
    {
        placeAt[i] = at;
        placed[i] = true;
    }

    public static bool Placed(int i) => placed[i];

    public static Vector3 PlaceAt(int i) => placeAt[i];

    public static void Forget()
    {
        for (int i = 0; i < Places; i++) placed[i] = false;
    }
}
