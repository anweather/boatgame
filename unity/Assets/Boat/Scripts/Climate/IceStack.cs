using UnityEngine;

// The ice stowed in one bay of a boat (W24, D57): blocks put in join one stack, which melts as one block of its outer shape, a square twice as wide as high (the shape with the least open face) unless the bay is lower or narrower. Straw or sawdust is put in by the bale or the sack and takes room beside the ice (straw a third of the ice's, sawdust nearly three quarters); with enough of it round the ice and a roof over it (a deck or a cover) the ice is packed, with less it only lies below deck, covered or bare. A cover is a sail's cloth over it. Every change keeps the ice's mass.
public sealed class IceStack
{
    public enum Wrap { None, Straw, Sawdust }

    public const float StrawShare = 1f / 3f, SawdustShare = 0.74f, BaleVolume = 0.2f, SackVolume = 0.1f, BaleMass = 10f, SackMass = 20f;
    public const float Slack = 1e-4f, Crumb = 0.5f;

    public readonly IceBay Bay;

    public IceLump Ice { get; private set; }

    public Wrap Wrapped { get; private set; }

    public int Wraps { get; private set; }

    public bool Covered { get; private set; }

    public IceStack(IceBay bay) => Bay = bay;

    public float IceMass => Ice?.Mass ?? 0f;

    public bool Empty => Ice == null;

    public float WrapVolume => Wraps * VolumeOf(Wrapped);

    public float Mass => IceMass + Wraps * MassOf(Wrapped);

    public float RoomLeft => Mathf.Max(0f, Bay.Volume - WrapVolume - IceMass / IceMelt.Density);

    public Vector3 Middle => Bay.At + Vector3.up * ((Ice?.Body.Size.y ?? 0f) * 0.5f);

    public static float VolumeOf(Wrap wrap) => wrap == Wrap.Straw ? BaleVolume : wrap == Wrap.Sawdust ? SackVolume : 0f;

    public static float MassOf(Wrap wrap) => wrap == Wrap.Straw ? BaleMass : wrap == Wrap.Sawdust ? SackMass : 0f;

    public static float ShareOf(Wrap wrap) => wrap == Wrap.Straw ? StrawShare : wrap == Wrap.Sawdust ? SawdustShare : 0f;

    public static int Needs(Wrap wrap, float iceKg) => wrap == Wrap.None ? 0 : Mathf.CeilToInt(iceKg / IceMelt.Density * ShareOf(wrap) / VolumeOf(wrap) - Slack);

    public bool Packed => Wrapped != Wrap.None && (Bay.Below || Covered) && Wraps >= Needs(Wrapped, IceMass);

    public IceMelt.Packing Packing => Packed ? Wrapped == Wrap.Straw ? IceMelt.Packing.Straw : IceMelt.Packing.Sawdust
        : Bay.Below ? IceMelt.Packing.BelowDeck : Covered ? IceMelt.Packing.Covered : IceMelt.Packing.Bare;

    public bool Add(IceLump lump)
    {
        if (lump == null || lump.Gone || lump.Mass / IceMelt.Density > RoomLeft + Slack) return false;
        if (Ice == null)
        {
            var size = lump.Body.Size;
            bool fits = size.x <= Bay.Room.x && size.y <= Bay.Room.y && size.z <= Bay.Room.z;
            Ice = fits ? new IceLump(new IceBody(size), 0.0, lump.Rounded) : Stacked(lump.Mass, lump.Rounded);
        }
        else
        {
            float had = Ice.Mass, more = lump.Mass;
            Ice = Stacked(had + more, (had * Ice.Rounded + more * lump.Rounded) / (had + more));
        }
        Settle();
        return true;
    }

    public IceLump Take(float mostKg)
    {
        if (Ice == null || mostKg <= 0f) return null;
        float had = Ice.Mass, taken = had - mostKg < Crumb ? had : mostKg, rounded = Ice.Rounded;
        Ice = taken >= had ? null : Stacked(had - taken, rounded);
        Settle();
        return IceLump.OfMass(taken, rounded);
    }

    public int Pack(Wrap wrap, int units)
    {
        if (wrap == Wrap.None || units <= 0 || Wraps > 0 && wrap != Wrapped) return 0;
        int put = Mathf.Min(units, Mathf.FloorToInt((RoomLeft + Slack) / VolumeOf(wrap)));
        if (put <= 0) return 0;
        Wrapped = wrap;
        Wraps += put;
        Settle();
        return put;
    }

    public (Wrap wrap, int units) Unpack()
    {
        var had = (Wrapped, Wraps);
        Wrapped = Wrap.None;
        Wraps = 0;
        Settle();
        return had;
    }

    public void Cover(bool on)
    {
        Covered = on;
        Settle();
    }

    public float Step(in IceWeather weather, double seconds)
    {
        if (Ice == null) return 0f;
        float litres = Ice.Step(weather, seconds);
        if (Ice.Mass < Crumb)
        {
            litres += Ice.Mass;
            Ice = null;
        }
        Settle();
        return litres;
    }

    public IceSaved Saved(string boat) => new IceSaved
    {
        boat = boat,
        bay = Bay.Name,
        size = Ice?.Laid.Size ?? Vector3.zero,
        worn = Ice?.Worn ?? 0.0,
        rounded = Ice?.Rounded ?? 0f,
        wrap = (int)Wrapped,
        wraps = Wraps,
        covered = Covered,
    };

    public void Load(in IceSaved saved)
    {
        Wrapped = saved.wraps > 0 && System.Enum.IsDefined(typeof(Wrap), saved.wrap) ? (Wrap)saved.wrap : Wrap.None;
        Wraps = Wrapped == Wrap.None ? 0 : saved.wraps;
        Covered = saved.covered;
        var ice = new IceLump(new IceBody(saved.size), saved.worn, saved.rounded);
        Ice = ice.Gone ? null : ice;
        if (Ice != null) Ice = new IceLump(new IceBody(saved.size, Packing), saved.worn, saved.rounded);
    }

    void Settle() => Ice?.Repack(Packing, false);

    IceLump Stacked(float kg, float rounded) => new IceLump(new IceBody(Shape(kg / IceMelt.Density, Bay.Room)), 0.0, rounded);

    public static Vector3 Shape(float volume, Vector3 room)
    {
        float wide = Mathf.Pow(2f * volume, 1f / 3f);
        float up = Mathf.Min(wide * 0.5f, room.y);
        float flat = volume / up, side = Mathf.Sqrt(flat);
        float narrow = Mathf.Min(room.x, room.z), across = Mathf.Min(side, narrow), along = flat / across;
        float longest = Mathf.Max(room.x, room.z);
        if (along > longest)
        {
            along = longest;
            up = volume / (across * along);
        }
        return room.x <= room.z ? new Vector3(across, up, along) : new Vector3(along, up, across);
    }
}
