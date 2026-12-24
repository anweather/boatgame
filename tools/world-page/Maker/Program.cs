// The page's door into the game's own C#, compiled to WebAssembly: each question of Asked handed to a worker's JavaScript.
using System.Runtime.InteropServices.JavaScript;

public static partial class Program
{
    public static void Main() { }

    [JSExport]
    public static void File(string name, byte[] bytes) => Asked.File(name, bytes);

    [JSExport]
    public static string Begin(int seed) => Asked.Begin(seed);

    [JSExport]
    public static string Island(int key, int day, int most) => Asked.Island(key, day, most);

    [JSExport]
    public static byte[] Picture() => Asked.Picture();

    [JSExport]
    public static byte[] Heights() => Asked.Heights();

    [JSExport]
    public static void Ground(int key, float reach, int n, byte[] heights) => Asked.Ground(key, reach, n, heights);

    [JSExport]
    public static string Rockfall(int key) => Asked.Rockfall(key);

    [JSExport]
    public static string Still() => Asked.Still();

    [JSExport]
    public static string Creatures() => Asked.Creatures();

    [JSExport]
    public static string Winds(double at) => Asked.Winds(at);

    [JSExport]
    public static string Day(double at) => Asked.Day(at);

    [JSExport]
    public static int[] Wants(double[] xz) => Asked.Wants(xz);

    [JSExport]
    public static string Passage(double[] xz, int boat, double depart) => Asked.Passage(xz, boat, depart);
}
