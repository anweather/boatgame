using System;
using System.Text;

// The light of a room that hangs on the world, or on what became of a ship, kept on the disk after it was worked out once (WorkKept, RockKept): a home's rooms, whose size and door go by the hill they stand on, and the ship's inside once a city has given her something. A file's name is a print of the game's code and of all the light is laid from, its solid to the last corner and what says where within is, so a moved wall has no file and is laid anew. Written at once, by the worker that laid it: it is a few kilobytes. Where nothing is kept it is laid as ever.
public static class LightKept
{
    public static string Print(DarkAsk ask)
    {
        var print = WorkKept.Print("the light within", null);
        print.Add(Encoding.UTF8.GetBytes(typeof(DarkBox).Module.ModuleVersionId.ToString("N") + ask.indoors?.Method.Module.ModuleVersionId.ToString("N")));
        var place = ask.place;
        print.Add(place.at);
        print.Add(place.way);
        print.Add(place.white);
        print.Add(place.tris);
        print.Add(place.lamps);
        print.Add(place.holes);
        print.Add(new[] { ask.low, ask.high });
        print.Add(new[] { ask.cell, place.ground, place.reach });
        print.Add(new[] { ask.most, place.rays, place.evened, place.softened });
        return print.Said();
    }

    public static DarkBox Of(DarkAsk ask, Func<DarkAsk, DarkBox> lay = null)
    {
        DarkBox Laid() => lay != null ? lay(ask) : ask.Lay();
        if (!WorkKept.On) return Laid();
        string print = Print(ask);
        DarkBox box = null;
        if (RockKept.Read(print, r => box = DarkBoxKept.Take(r))) return box;
        box = Laid();
        RockKept.Write(print, w => DarkBoxKept.Put(w, box));
        return box;
    }
}
