using System.Collections.Generic;

// Rows a module adds to the menu's Debug page without the menu naming it (T114: the face a module in an assembly of its own registers its row through, as the city's own scene does; R03: every one of the page's rows, each module placing its own at a number of its own, the page drawing them in that order): Placed, each a function handing the page the rows it has now and whether they show in a session too; Debug, each a function giving the row's words and what pressing it does, or no words for no row now, shown while alone (not in a session) after the placed ones; Advanced's rows (R22: the frame meter's) on its Advanced page; and whether the menu is open (Open, R22), which the player reads to keep its hands off the game.
public static class MenuRows
{
    public delegate (string label, System.Action take) Row();

    public delegate void Rows(System.Action<string, System.Action> add);

    public static readonly List<(int order, bool together, Rows rows)> Placed = new();

    public static void Place(int order, bool together, Rows rows)
    {
        Placed.RemoveAll(p => p.order == order);
        Placed.Add((order, together, rows));
        Placed.Sort((a, b) => a.order.CompareTo(b.order));
    }

    public static readonly List<Row> Debug = new();

    public static readonly List<Row> Advanced = new();

    public static bool Open { get; set; }
}
