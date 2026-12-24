// The ground near the eye as what lies on it (#1709, -ground-underfoot, one of the new parts everybody has): needles, leaves, moss, stones, mud and ravelled edges in the ground's own shader, and a few loose things on it. At the menu's low detail there is none of it: its word is then not compiled in (LooksCompiled) and nothing is laid.
public static class UnderfootLook
{
    public const string Flag = "-ground-underfoot";

    public static bool On = CommandLine.Has(Flag);

    public static bool Drawn(int detail) => On && detail > 0;
}
