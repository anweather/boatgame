using System.Collections.Generic;

// Rows a module adds to the menu's Debug page without the menu naming it (T114: the face a module in an assembly of its own registers its row through, as the city's own scene does): each a function giving the row's words and what pressing it does, or no words for no row now; the Debug page shows them while alone (not in a session), after its own; Advanced's rows (R22: the frame meter's) on its Advanced page; and whether the menu is open (Open, R22), which the player reads to keep its hands off the game.
public static class MenuRows
{
    public delegate (string label, System.Action take) Row();

    public static readonly List<Row> Debug = new();

    public static readonly List<Row> Advanced = new();

    public static bool Open { get; set; }
}
