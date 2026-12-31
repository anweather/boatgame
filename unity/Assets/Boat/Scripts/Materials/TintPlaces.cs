using System.Collections.Generic;

// Which place each name has in a small table of colours, handed out as first asked and never changed, from any thread: so a mesh is packed on a worker with its colours' places in it, and the colours themselves are painted on the drawing thread before it is drawn (ColourTable, KitDrawn's palette).
public sealed class TintPlaces
{
    readonly Dictionary<string, int> places = new();
    readonly List<string> names = new();
    readonly int most;

    public TintPlaces(int most) => this.most = most;

    public int Count
    {
        get { lock (places) return names.Count; }
    }

    public int Of(string name)
    {
        lock (places)
        {
            if (places.TryGetValue(name, out int at)) return at;
            at = names.Count;
            names.Add(name);
            return places[name] = at;
        }
    }

    public int Held(string name) => System.Math.Min(Of(name), most - 1);

    static readonly Dictionary<string, TintPlaces> tables = new();

    public static TintPlaces Table(string name, int most)
    {
        lock (tables) return tables.TryGetValue(name, out var known) ? known : tables[name] = new TintPlaces(most);
    }
}
