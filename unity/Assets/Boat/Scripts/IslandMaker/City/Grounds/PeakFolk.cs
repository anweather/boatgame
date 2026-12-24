using System.Collections.Generic;
using UnityEngine;

// The people of the hanging side of the city above the clouds by the hour, set by hand where the walking page's cast has them (tools/walk-page/cast/peak-hanging.json): by name, the place of their feet or their seat, the way they face, what they do, how tall, whose work they wear and whether they are old. The colours are the Tied's own (docs/design/cities/peak/people.md): felt and undyed cloth, and the deep blue only on a child, a kite maker and a watcher.
public static class PeakFolk
{
    static readonly Color Felt = new(0.51f, 0.49f, 0.46f), Undyed = new(0.86f, 0.84f, 0.79f), Tawny = new(0.66f, 0.54f, 0.39f), Dun = new(0.27f, 0.22f, 0.19f), Deep = new(0.1f, 0.19f, 0.46f);
    static readonly Color BrakeHand = Felt, Carrier = Tawny, CloudWatcher = Deep, GoatKeeper = Dun, KiteMaker = Deep, NetKeeper = Undyed;
    static readonly Color[] Everybody = { Felt, Undyed, Tawny, Dun };

    static readonly (string name, Vector3 at, float turn, PlacePose pose, float tall, Color? wears, bool old)[] Always =
    {
        ("Orrel", new(155.9f, 4.1f, 87.4f), 205f, PlacePose.Wave, 1.74f, BrakeHand, false), ("Tamsa", new(160.2f, 4.1f, 85.6f), 215f, PlacePose.Work, 1.7f, BrakeHand, false),
        ("Hesk", new(160f, 4.1f, 91.6f), 270f, PlacePose.Carry, 1.66f, Carrier, false), ("Bram", new(101f, 12.1f, 92.2f), 270f, PlacePose.Carry, 1.62f, Carrier, false),
        ("Yssa", new(62.7f, 14f, 99.3f), 0f, PlacePose.Reach, 1.76f, NetKeeper, false), ("Old Corm", new(33.6f, 20.49f, 113.62f), 195f, PlacePose.Sit, 1.72f, null, true),
        ("Mirrit", new(98.6f, 17.05f, 60.6f), 225f, PlacePose.Work, 1.64f, KiteMaker, false), ("Pip", new(96.9f, 17.05f, 64.2f), 170f, PlacePose.Wave, 1.2f, null, false),
        ("Asp", new(110.6f, 24.53f, 97.4f), 180f, PlacePose.Sit, 1.2f, null, false), ("Dessa", new(92.2f, 12.06f, 85.3f), 180f, PlacePose.Floor, 1.76f, NetKeeper, false),
        ("Tolm", new(101.4f, 12.06f, 84.5f), 180f, PlacePose.Floor, 1.72f, null, true), ("Hild", new(78.6f, 24f, 94.7f), 200f, PlacePose.Reach, 1.74f, GoatKeeper, false),
        ("Gran Ebba", new(64.9f, 14f, 103.9f), 160f, PlacePose.Floor, 1.66f, null, true), ("Vey", new(146f, 17f, 94f), 90f, PlacePose.Walk, 1.76f, null, false),
        ("Old Ismer", new(119.6f, 12.1f, 91.9f), 180f, PlacePose.Stand, 1.72f, null, true), ("Fenn", new(69f, 7.05f, 92.3f), 190f, PlacePose.Stand, 1.68f, null, false),
        ("Jory", new(133.2f, 7.45f, 93.1f), 240f, PlacePose.Reach, 1.4f, null, false), ("Sabel", new(80f, 24f, 92.8f), 90f, PlacePose.Walk, 1.6f, null, false),
        ("The reader", new(61.6f, 27.05f, 71.2f), 250f, PlacePose.Stand, 1.74f, null, true), ("Ilse", new(104.2f, 12.06f, 85.9f), 350f, PlacePose.Stand, 1.7f, KiteMaker, false),
        ("Dorr", new(98.3f, 12.06f, 83.2f), 235f, PlacePose.Stand, 1.66f, null, false), ("Mina", new(106.2f, 12.1f, 92.6f), 160f, PlacePose.Reach, 1.62f, NetKeeper, false),
    };

    static readonly (string name, Vector3 at, float turn, PlacePose pose, float tall, Color? wears, bool old)[] ByDay =
    {
        ("Seld", new(27.6f, 20.05f, 110.4f), 262f, PlacePose.Stand, 1.68f, CloudWatcher, false), ("Lark", new(108.6f, 24f, 94.2f), 80f, PlacePose.Play, 1.15f, null, false),
        ("Wren", new(111.2f, 24f, 92.9f), 0f, PlacePose.Run, 1.25f, null, false), ("Ruen", new(86.8f, 12.06f, 84f), 180f, PlacePose.Floor, 1.62f, NetKeeper, false),
        ("Ansa", new(93.3f, 12.06f, 81.9f), 335f, PlacePose.Stand, 1.68f, null, false), ("Garrow", new(86.4f, 12.06f, 80.7f), 10f, PlacePose.Stand, 1.64f, BrakeHand, false),
        ("Neve", new(97.3f, 12.1f, 92.9f), 60f, PlacePose.Squat, 1.6f, NetKeeper, false), ("Osk", new(86.2f, 24f, 92.3f), 180f, PlacePose.Squat, 1.7f, GoatKeeper, false),
        ("Kett", new(125.2f, 24f, 95f), 20f, PlacePose.Reach, 1.62f, BrakeHand, false), ("Teo", new(91.2f, 12.06f, 81.6f), 20f, PlacePose.Stand, 1.2f, null, false),
    };

    static readonly (string name, Vector3 at, float turn, PlacePose pose, float tall, Color? wears, bool old)[] ByDusk =
    {
        ("Seld", new(25.2f, 20.06f, 111.6f), 262f, PlacePose.Floor, 1.68f, CloudWatcher, false), ("Lark", new(24.4f, 20.06f, 110.6f), 262f, PlacePose.Floor, 1.15f, null, false),
        ("Wren", new(62.6f, 14f, 102.6f), 60f, PlacePose.Stand, 1.25f, null, false), ("Ruen", new(89.8f, 12.12f, 93.4f), 200f, PlacePose.Stand, 1.62f, NetKeeper, false),
        ("Ansa", new(34.6f, 20.06f, 110.2f), 265f, PlacePose.Stand, 1.68f, null, false), ("Garrow", new(88.6f, 12.12f, 93.6f), 170f, PlacePose.Stand, 1.64f, BrakeHand, false),
        ("Neve", new(74.9f, 24f, 94.8f), 180f, PlacePose.Stand, 1.6f, NetKeeper, false), ("Osk", new(92.4f, 12.1f, 92.4f), 20f, PlacePose.Stand, 1.7f, GoatKeeper, false),
        ("Kett", new(127.4f, 24f, 95f), 180f, PlacePose.Stand, 1.62f, BrakeHand, false),
    };

    public static int Count => Always.Length + ByDay.Length;

    public static IEnumerable<PlacePerson> At(PlaceHour hour)
    {
        var all = new List<PlacePerson>();
        foreach (var some in new[] { Always, hour == PlaceHour.Dusk ? ByDusk : ByDay })
            foreach (var f in some)
            {
                var cloth = f.wears ?? (f.tall < PlacePerson.Child ? Deep : Everybody[all.Count % Everybody.Length]);
                all.Add(new PlacePerson(f.at, f.turn, f.pose, all.Count, f.tall, cloth, f.old));
            }
        return all;
    }
}
