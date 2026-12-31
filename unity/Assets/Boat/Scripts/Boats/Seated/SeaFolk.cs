using System.Collections.Generic;
using UnityEngine;

// The people met at sea, as one small file (Resources/Sea fisher.bytes, written by core/Experiments/SeaOnTheWay's `fisher` from Assets/Boat/People, never by hand): the fisher's near and far figures, their joints, the two moves every pose begins from, and the rows of those who wear that figure. The game reads it once, on a worker.
public sealed class SeaFolk
{
    public const string File = "Sea fisher", Near = "near", Far = "far", Bodies = "bodies", People = "people", MoveMark = "move ";

    public readonly PersonShape near, far;
    public readonly PersonFrame frame;
    public readonly PersonMoves moves = new();
    public readonly PeopleRows rows;

    public SeaFolk(byte[] data)
    {
        var all = Parts(data);
        near = new PersonShape("fisher", all[Near]);
        far = new PersonShape("fisher", all[Far]);
        frame = PersonFrame.Read(Said(all[Bodies]))["fisher"];
        rows = new PeopleRows(Said(all[People]), "");
        foreach (var part in all)
            if (part.Key.StartsWith(MoveMark)) moves.Add(part.Key[MoveMark.Length..], part.Value);
    }

    public PersonRow Of(int seed) => rows.All[(int)(Seeded.Unit(seed, 5, 5790) * rows.All.Count) % rows.All.Count];

    static string Said(byte[] part) => PersonBytes.Letters(part, 0, part.Length);

    static Dictionary<string, byte[]> Parts(byte[] data)
    {
        var all = new Dictionary<string, byte[]>();
        int at = 4;
        for (int left = PersonBytes.Int(data, 0); left > 0; left--)
        {
            string name = PersonBytes.Letters(data, at + 1, data[at]);
            at += 1 + data[at];
            var part = new byte[PersonBytes.Int(data, at)];
            System.Array.Copy(data, at + 4, part, 0, part.Length);
            all[name] = part;
            at += 4 + part.Length;
        }
        return all;
    }
}
