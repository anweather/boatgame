using UnityEngine;

// A kept town's light (TownKept: what glows, the canopies, the lamps, the rooms with their fires and doors), written and read again in the same order.
static class TownLampsKept
{
    public static void Write(TownPacked w, TownLamps lamps)
    {
        w.Say(lamps.glows.Length);
        foreach (var g in lamps.glows)
        {
            TownWords.Word(w, g.look);
            w.Say(g.share);
            w.Say(g.lights);
            w.Say(g.burns ? 1 : 0);
        }
        w.Say(lamps.canopies.Count);
        foreach (var c in lamps.canopies)
        {
            TownWords.V(w, new Vector3(c.x, c.y, c.z));
            w.Say(c.w);
        }
        w.Say(lamps.lamps.Count);
        foreach (var l in lamps.lamps)
        {
            TownWords.V(w, l.at);
            w.Say(l.reach);
            TownWords.V(w, l.colour);
            w.Say(l.room);
            w.Say((int)l.kind);
        }
        w.Say(lamps.rooms.Count);
        foreach (var r in lamps.rooms)
        {
            TownWords.V(w, r.middle);
            TownWords.V(w, r.half);
            w.Say(r.turn);
            w.Say(r.fireMost);
            w.Say(r.number);
            TownWords.Maybe(w, r.fire);
            TownWords.Maybe(w, r.lamp);
            w.Say(r.doors.Count);
            foreach (var d in r.doors) TownWords.V(w, d);
        }
    }

    public static TownLamps Read(TownPacked.Read r)
    {
        var glows = new PlaceGlow[r.Int()];
        for (int i = 0; i < glows.Length; i++) glows[i] = new PlaceGlow(TownWords.Word(r), r.Float(), r.Float(), r.Int() == 1);
        var canopies = new Vector4[r.Int()];
        for (int i = 0; i < canopies.Length; i++) canopies[i] = new Vector4(r.Float(), r.Float(), r.Float(), r.Float());
        var lamps = new CanopyLamp[r.Int()];
        for (int i = 0; i < lamps.Length; i++) lamps[i] = new CanopyLamp(r.V(), r.Float(), r.V(), r.Int(), (CanopyLampKind)r.Int());
        var rooms = new TownRoom[r.Int()];
        for (int i = 0; i < rooms.Length; i++)
        {
            var room = rooms[i] = new TownRoom { middle = r.V(), half = r.V(), turn = r.Float(), fireMost = r.Float(), number = r.Int(), fire = TownWords.Maybe(r), lamp = TownWords.Maybe(r) };
            int doors = r.Int();
            for (int k = 0; k < doors; k++) room.doors.Add(r.V());
        }
        return new TownLamps(glows, canopies, lamps, rooms);
    }
}
