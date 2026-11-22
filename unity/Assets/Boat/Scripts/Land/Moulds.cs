using UnityEngine;

// The sandcastle moulds (B99, GLOSSARY: mould): small carved wooden buckets, three on a low shelf at the top of the village's beach by the path from the dock (B231) and one by the wreck on the starting island. A mould is a loose thing (LooseThings keeps it, ids from FirstId); let go looking at a mound tall enough, it stamps a castle on it (Sandcastles) and lies beside it; let go looking at a free place on the shelf, it goes back there.
public static class Moulds
{
    public const int FirstId = 60, Places = 4, AtTheVillage = 0, ByTheWreck = 1, OnTheShelf = 3, ShelfPlaces = 4;
    public const float ShelfLength = 1.6f, ShelfHigh = 0.5f, ShelfDeep = 0.32f, ShelfSpacing = 0.36f;

    static readonly Vector3[] shelfAt = new Vector3[ShelfPlaces];
    static bool shelved;

    public static bool Shelved => shelved;

    public static Vector3 ShelfAt(int i) => shelfAt[i];

    public static void SetShelf(Vector3 middle, Quaternion turn)
    {
        for (int i = 0; i < ShelfPlaces; i++)
            shelfAt[i] = middle + turn * new Vector3((i - (ShelfPlaces - 1) * 0.5f) * ShelfSpacing, ShelfHigh + Height * 0.5f + 0.02f, 0f);
        shelved = true;
    }

    public static int ShelfPlaceOf(int mould) => mould == AtTheVillage ? 0 : mould >= 2 ? mould - 1 : -1;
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
        shelved = false;
    }
}
