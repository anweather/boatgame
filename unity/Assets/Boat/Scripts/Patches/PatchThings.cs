using System.Collections.Generic;

// The things in play that have patches, each by a name kept from game to game (X30, D38): the ship and each of the village's buildings put themselves here, so a save keeps every one's patches (Kept, then Load by the same names) and a message between players reaches the thing it names (Of). A thing given no saved patches loads as new; one whose cut changed since the save loads as new and says why.
public static class PatchThings
{
    public sealed class Thing
    {
        public readonly string name;
        public readonly Patches set;
        public readonly System.Action<byte[]> take;
        public readonly System.Action asked;
        public readonly System.Action loaded;
        public readonly System.Action<int, UnityEngine.Vector3> deed;

        public Thing(string name, Patches set, System.Action<byte[]> take, System.Action asked, System.Action loaded, System.Action<int, UnityEngine.Vector3> deed)
        {
            this.name = name;
            this.set = set;
            this.take = take;
            this.asked = asked;
            this.loaded = loaded;
            this.deed = deed;
        }
    }

    public readonly struct Saved
    {
        public readonly string thing, state;
        public readonly List<PaceRecord.Named> dials;

        public Saved(string thing, string state, List<PaceRecord.Named> dials)
        {
            this.thing = thing;
            this.state = state;
            this.dials = dials;
        }
    }

    static readonly List<Thing> things = new();

    public static IReadOnlyList<Thing> All => things;

    public static Thing Keep(string name, Patches set, System.Action<byte[]> take = null, System.Action asked = null, System.Action loaded = null, System.Action<int, UnityEngine.Vector3> deed = null)
    {
        Forget(name);
        var t = new Thing(name, set, take, asked, loaded, deed);
        things.Add(t);
        return t;
    }

    public static void Forget(string name) => things.RemoveAll(t => t.name == name);

    public static void ForgetAll() => things.Clear();

    public static Thing Of(string name) => things.Find(t => t.name == name);

    public static List<Saved> Kept()
    {
        var all = new List<Saved>(things.Count);
        foreach (var t in things) all.Add(new Saved(t.name, PatchPack.SaveText(t.set), t.set.DialsRecord()));
        return all;
    }

    public static List<string> Load(System.Func<string, Saved?> find)
    {
        var said = new List<string>();
        foreach (var t in things)
        {
            var s = find(t.name);
            if (s is { } found && found.dials != null && found.dials.Count > 0) t.set.UseDials(found.dials);
            string why = PatchPack.Load(t.set, s?.state);
            if (why != null) said.Add($"{t.name}: {why}");
            t.loaded?.Invoke();
        }
        return said;
    }
}
