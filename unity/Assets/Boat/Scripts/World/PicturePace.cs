// How many pictures a second the game may draw (#396: a fast card drew as many as it could in the menu too, and a laptop grew hot and loud and its battery went). By itself it holds itself to Sixty where more is only heat: while the menu is open, and in play on a battery; plugged in and in play it draws all it can, as it always did. The player may set a number, which then holds everywhere, or say as many as it can. Plain; PicturePaced puts it to Unity.
public static class PicturePace
{
    public const int ByItself = 0, AllItCan = -1, Sixty = 60;

    static readonly int[] places = { ByItself, 30, 60, 90, 120, 144, AllItCan };

    public static int LastMenuPlace => places.Length - 1;

    public static int AtMenuPlace(int place) => places[place < 0 ? 0 : place > LastMenuPlace ? LastMenuPlace : place];

    public static int MenuPlace(int chosen)
    {
        for (int k = 0; k < places.Length; k++)
            if (places[k] == chosen) return k;
        return 0;
    }

    public static int Most(int chosen, bool menuOpen, bool onABattery)
    {
        if (chosen > 0) return menuOpen && chosen > Sixty ? Sixty : chosen;
        return menuOpen || chosen == ByItself && onABattery ? Sixty : AllItCan;
    }
}
