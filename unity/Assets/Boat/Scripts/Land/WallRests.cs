using System.Collections.Generic;
using UnityEngine;

// The crew's wall at home as plain sums (-our-shelf, OurShelf), in its own frame: x along it, y up from its foot, z out of its front. Three boards, pegs over them, the two front posts a torch is stuck to, its ends where what is long leans, and the ground under the lowest board for what is thick and heavy. How a kind of thing rests there (WayOf, SizeOf), and where one goes that a hand lets go of while the eyes are on the wall (Goes): where they look, turned as the one who puts it stands, moved aside only as far as another thing there makes it; nowhere once Most things are on it or where they look is full. A thing put back by somebody else lies a little otherwise (PutBack). Two more numbers of the same kind (Laid): Lies, a thing lying just as the storm left it, in the wreck, on a limb or far off, and Saved, one that home's people took out of the wreck and keep by them until they hang it again.
public enum ShelfWay { Lies, Stands, Hangs, HangsByItsRing, Burns, Leans, Under }

public readonly struct ShelfRest
{
    public readonly LooseKind kind;
    public readonly Vector3 at;
    public readonly Quaternion turn;

    public ShelfRest(LooseKind kind, Vector3 at, Quaternion turn) => (this.kind, this.at, this.turn) = (kind, at, turn);
}

public static class WallRests
{
    public const int Slot = -7, Lies = -8, Saved = -9, Most = 40;
    public const int Pegs = 12, LeansAnEnd = 4;
    public const float Long = 3.7f, Half = Long * 0.5f, Deep = 0.36f, Thick = 0.04f, PostsOut = 0.62f, PegsUp = 1.9f, PegOut = 0.11f, EavesUp = 2.2f, RidgeUp = 2.55f;
    public const float Between = 0.025f, MovesAside = 0.55f, TorchUp = 0.8f, TorchOut = 0.44f, Past = 0.5f;
    public const float AskewMost = 26f;

    public static readonly float[] Boards = { 0.52f, 0.92f, 1.32f };

    public static ShelfWay WayOf(LooseKind kind) => kind switch
    {
        LooseKind.Torch => ShelfWay.Burns,
        LooseKind.LidLamp or LooseKind.Lamp => ShelfWay.HangsByItsRing,
        LooseKind.ShellString or LooseKind.CountCord or LooseKind.KnottedWay or LooseKind.Hat or LooseKind.WarningStick or LooseKind.LongFeather or LooseKind.PulleyBlock or LooseKind.HorseShoe => ShelfWay.Hangs,
        LooseKind.Hook or LooseKind.Oar or LooseKind.MarkPole or LooseKind.BrokenMast => ShelfWay.Leans,
        LooseKind.OldSail or LooseKind.WovenSail or LooseKind.MarusSail or LooseKind.RackPoles or LooseKind.ShelterRoll or LooseKind.RaftMat or LooseKind.GuestsBundle or LooseKind.MarkStone => ShelfWay.Under,
        _ => LooseGrips.Axis(kind) == Vector3.forward ? ShelfWay.Lies : ShelfWay.Stands,
    };

    public static bool Laid(int slot) => slot is Slot or Lies or Saved;

    public static bool Takes(LooseKind kind) => kind is not (LooseKind.Log or LooseKind.Mast or LooseKind.Timber or LooseKind.GuestsBundle);

    public static Vector3 SizeOf(LooseKind kind)
    {
        if (kind is LooseKind.Oar or LooseKind.Hook) return new Vector3(0.16f, 0.06f, (kind == LooseKind.Oar ? HeldPole.Oar : HeldPole.BoatHook).length);
        if (FoundThings.Is(kind)) return FoundThings.Size(kind) is var f ? new Vector3(kind == LooseKind.NameBoard ? 0.2f : kind == LooseKind.CarvedTern ? 0.3f : Mathf.Max(f.thick, 0.1f), f.thick, f.length) : default;
        float l = LooseSizes.Length(kind);
        return kind switch
        {
            LooseKind.OldSail or LooseKind.WovenSail => new Vector3(LooseSizes.SailThick, LooseSizes.SailThick, l),
            LooseKind.Torch => new Vector3(Torches.HeadThick, Torches.HeadThick, l),
            LooseKind.LidLamp => new Vector3(LidLampShape.Wide, LidLampShape.High, LidLampShape.Wide),
            LooseKind.Lamp => new Vector3(FirstLamp.Wide, FirstLamp.High, FirstLamp.Wide),
            LooseKind.Mould => new Vector3(Moulds.Width, Moulds.Height, Moulds.Width),
            LooseKind.Resin => new Vector3(l, l * 0.75f, l),
            LooseKind.Fish => new Vector3(Haul.FishThick * 0.55f, Haul.FishThick, l),
            LooseKind.Coconut => new Vector3(l * 0.86f, l * 0.86f, l * 0.86f),
            LooseKind.Parcel => new Vector3(CarriedParts.ParcelWide, CarriedParts.ParcelHigh, CarriedParts.ParcelDeep),
            LooseKind.GuestsBundle => new Vector3(l, 0.36f, 0.4f),
            LooseKind.RaftMat => new Vector3(CarriedParts.MatThick, CarriedParts.MatThick, l),
            LooseKind.Cloth => new Vector3(CarriedParts.ClothThick, CarriedParts.ClothThick, l),
            LooseKind.RackPoles or LooseKind.ShelterRoll => new Vector3(CarriedParts.BundleThick, CarriedParts.BundleThick, l),
            LooseKind.BlueKite => new Vector3(CarriedParts.ReelWide, CarriedParts.ReelThick, CarriedParts.ReelThick),
            LooseKind.SaltCake => new Vector3(CarriedParts.SaltWide, CarriedParts.SaltHigh, CarriedParts.SaltWide),
            LooseKind.Bucket or LooseKind.Basket => new Vector3(l, Pails.Lies(kind) * 2f, l),
            LooseKind.Egg => new Vector3(Pails.EggWide, Pails.EggWide, l),
            LooseKind.MarkPole => new Vector3(LeadingMarks.HeadWide, LeadingMarks.HeadWide, l),
            LooseKind.MarkStone => new Vector3(l, LeadingMarks.StoneHigh, l),
            LooseKind.Hat => new Vector3(HomeFinds.HatWide, HomeFinds.HatHigh, HomeFinds.HatWide),
            LooseKind.BrokenMast => new Vector3(HomeFinds.MastThick, HomeFinds.MastThick, l),
            LooseKind.ShoreStone => new Vector3(HomeFinds.StoneWide, HomeFinds.StoneHigh, HomeFinds.StoneLong),
            _ when HomeFinds.FarOf(kind) is not FarFind.None and var far => FarFinds.Size(far) is var f ? new Vector3(f.wide, f.high, f.length) : default,
            _ => new Vector3(Flax.BundleThick, Flax.BundleThick * 0.8f, l),
        };
    }

    public static float PegAt(int k) => -Half + Long * (k + 0.5f) / Pegs;

    static float Yaw(Quaternion turn)
    {
        var f = turn * Vector3.forward;
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
    }

    public static float Along(LooseKind kind, float yaw)
    {
        var s = SizeOf(kind);
        float a = yaw * Mathf.Deg2Rad;
        return Mathf.Abs(Mathf.Cos(a)) * s.x + Mathf.Abs(Mathf.Sin(a)) * s.z;
    }

    static float Out(LooseKind kind, float yaw) => Along(kind, yaw + 90f);

    public static float WideOf(ShelfRest r) => WayOf(r.kind) switch
    {
        ShelfWay.Hangs or ShelfWay.HangsByItsRing => SizeOf(r.kind).x,
        ShelfWay.Burns or ShelfWay.Leans => 0.16f,
        _ => Along(r.kind, Yaw(r.turn)),
    };

    public static int BoardOf(ShelfRest r)
    {
        if (WayOf(r.kind) is not (ShelfWay.Lies or ShelfWay.Stands)) return -1;
        float foot = r.at.y - SizeOf(r.kind).y * 0.5f;
        int best = 0;
        for (int k = 1; k < Boards.Length; k++)
            if (Mathf.Abs(foot - Boards[k]) < Mathf.Abs(foot - Boards[best])) best = k;
        return best;
    }

    static bool Clear(IReadOnlyList<ShelfRest> there, System.Predicate<ShelfRest> beside, float x, float wide)
    {
        foreach (var o in there)
            if (beside(o) && Mathf.Abs(o.at.x - x) < (WideOf(o) + wide) * 0.5f + Between) return false;
        return true;
    }

    static float? Free(IReadOnlyList<ShelfRest> there, System.Predicate<ShelfRest> beside, float x, float wide, float within)
    {
        float most = Half - 0.06f - wide * 0.5f;
        x = Mathf.Clamp(x, -most, most);
        for (float off = 0f; off <= within; off += 0.02f)
            foreach (float s in new[] { 1f, -1f })
                if (Mathf.Abs(x + s * off) <= most + 1e-4f && Clear(there, beside, x + s * off, wide)) return x + s * off;
        return null;
    }

    public static ShelfRest? Goes(LooseKind kind, Vector3 eye, Vector3 look, float yaw, float reach, IReadOnlyList<ShelfRest> there)
    {
        if (!Takes(kind) || there.Count >= Most || eye.z < 0.2f || look.z > -0.05f) return null;
        float far = (eye.z - Deep * 0.5f) / -look.z;
        var on = eye + look * far;
        if (far > reach || Mathf.Abs(on.x) > Half + Past || on.y < -0.1f || on.y > EavesUp + 0.1f) return null;
        return WayOf(kind) switch
        {
            ShelfWay.Lies or ShelfWay.Stands => OnABoard(kind, on, yaw, there),
            ShelfWay.Hangs or ShelfWay.HangsByItsRing => OnAPeg(kind, on.x, there),
            ShelfWay.Burns => OnAPost(kind, on.x, there),
            ShelfWay.Leans => AtAnEnd(kind, on.x, there),
            _ => UnderTheBoards(kind, on.x, there),
        };
    }

    public static float TurnedOnABoard(LooseKind kind, float yaw)
    {
        var s = SizeOf(kind);
        if (s.z <= Deep - 0.04f) return yaw;
        float off = Mathf.DeltaAngle(90f, yaw), other = Mathf.DeltaAngle(-90f, yaw), way = Mathf.Abs(off) <= Mathf.Abs(other) ? 90f : -90f;
        float most = Mathf.Min(AskewMost, Mathf.Asin(Mathf.Clamp01((Deep + 0.06f - s.x) / s.z)) * Mathf.Rad2Deg);
        return way + Mathf.Clamp(Mathf.DeltaAngle(way, yaw), -most, most);
    }

    static ShelfRest? OnABoard(LooseKind kind, Vector3 on, float yaw, IReadOnlyList<ShelfRest> there)
    {
        yaw = TurnedOnABoard(kind, yaw);
        float wide = Along(kind, yaw), high = SizeOf(kind).y;
        var order = new List<int> { 0, 1, 2 };
        float Off(int k) => on.y >= Boards[k] - 0.06f ? on.y - Boards[k] : (Boards[k] - on.y) * 2.2f;
        order.Sort((a, b) => Off(a).CompareTo(Off(b)));
        foreach (int k in order)
        {
            if (k + 1 < Boards.Length && high > Boards[k + 1] - Boards[k] - Thick) continue;
            if (Free(there, o => BoardOf(o) == k, on.x, wide, k == order[0] ? MovesAside : MovesAside * 0.5f) is not { } x) continue;
            float z = Mathf.Clamp(Deep * 0.5f, 0f, Mathf.Max(Deep * 0.5f, Out(kind, yaw) * 0.5f + 0.01f));
            return new ShelfRest(kind, new Vector3(x, Boards[k] + high * 0.5f, z), Quaternion.Euler(0f, yaw, 0f));
        }
        return null;
    }

    static bool Hung(ShelfRest o) => WayOf(o.kind) is ShelfWay.Hangs or ShelfWay.HangsByItsRing;

    public static ShelfRest OnThePeg(LooseKind kind, float x, float tilt = 0f)
    {
        var s = SizeOf(kind);
        var peg = new Vector3(x, PegsUp, PegOut * 0.6f);
        if (kind == LooseKind.LidLamp) return new ShelfRest(kind, new Vector3(x, PegsUp - LidLampShape.RingAt, PegOut + LidLampShape.Wide * 0.35f), Quaternion.Euler(0f, tilt, 0f));
        if (kind == LooseKind.Lamp) return new ShelfRest(kind, new Vector3(x, PegsUp - FirstLamp.High * 0.5f, PegOut + FirstLamp.Wide * 0.35f), Quaternion.Euler(0f, tilt, 0f));
        var lean = Quaternion.Euler(0f, 0f, tilt);
        if (kind == LooseKind.Hat) return new ShelfRest(kind, peg + lean * new Vector3(0f, -s.z * 0.24f, 0.02f), lean * Quaternion.Euler(78f, 0f, 0f));
        return new ShelfRest(kind, peg + lean * new Vector3(0f, -s.z * 0.5f + 0.03f, s.y * 0.5f - 0.03f), lean * Quaternion.LookRotation(Vector3.up, Vector3.forward));
    }

    static ShelfRest? OnAPeg(LooseKind kind, float x, IReadOnlyList<ShelfRest> there)
    {
        float wide = SizeOf(kind).x;
        ShelfRest? best = null;
        float least = float.MaxValue;
        for (int k = 0; k < Pegs; k++)
        {
            float at = PegAt(k), off = Mathf.Abs(at - x);
            if (off >= least || !Clear(there, Hung, at, Mathf.Max(wide - 0.12f, 0.02f))) continue;
            (least, best) = (off, OnThePeg(kind, at));
        }
        return best;
    }

    static ShelfRest? OnAPost(LooseKind kind, float x, IReadOnlyList<ShelfRest> there)
    {
        foreach (float s in x < 0f ? new[] { -1f, 1f } : new[] { 1f, -1f })
        {
            float at = s * (Half + 0.02f);
            if (!Clear(there, o => WayOf(o.kind) == ShelfWay.Burns, at, 0.1f)) continue;
            return new ShelfRest(kind, new Vector3(at + s * 0.14f, TorchUp + Torches.Length * 0.5f, PostsOut + TorchOut), Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(0f, s * -9f, 0f));
        }
        return null;
    }

    static ShelfRest? AtAnEnd(LooseKind kind, float x, IReadOnlyList<ShelfRest> there)
    {
        float length = SizeOf(kind).z, up = Mathf.Min(EavesUp - 0.12f, length * 0.94f), back = Mathf.Sqrt(Mathf.Max(0.01f, length * length - up * up));
        foreach (float s in x < 0f ? new[] { -1f, 1f } : new[] { 1f, -1f })
            for (int k = 0; k < LeansAnEnd; k++)
            {
                float z = 0.06f + 0.13f * k;
                if (!Holds(there, o => WayOf(o.kind) != ShelfWay.Leans || Mathf.Sign(o.at.x) != s || Mathf.Abs(o.at.z - z) > 0.1f)) continue;
                Vector3 head = new(s * (Half + 0.1f), up, z), foot = new(s * (Half + 0.1f + Mathf.Min(back, 0.9f)), 0f, z);
                var way = (head - foot).normalized;
                return new ShelfRest(kind, foot + way * (length * 0.5f), Quaternion.LookRotation(way, Vector3.forward));
            }
        return null;
    }

    static bool Holds(IReadOnlyList<ShelfRest> there, System.Predicate<ShelfRest> holds)
    {
        foreach (var o in there)
            if (!holds(o)) return false;
        return true;
    }

    static ShelfRest? UnderTheBoards(LooseKind kind, float x, IReadOnlyList<ShelfRest> there)
    {
        var s = SizeOf(kind);
        bool upright = kind == LooseKind.MarkStone;
        float yaw = upright ? 0f : 90f, wide = Along(kind, yaw);
        if (Free(there, o => WayOf(o.kind) == ShelfWay.Under, x, wide, Long) is not { } at) return null;
        return new ShelfRest(kind, new Vector3(at, s.y * 0.5f, 0.2f), Quaternion.Euler(0f, yaw, 0f));
    }

    public static ShelfRest PutBack(ShelfRest was, IReadOnlyList<ShelfRest> others, float u, float v)
    {
        float side = u < 0.5f ? -1f : 1f, much = 0.35f + 0.65f * v;
        switch (WayOf(was.kind))
        {
            case ShelfWay.Lies or ShelfWay.Stands:
                int board = BoardOf(was);
                float yaw = TurnedOnABoard(was.kind, Yaw(was.turn) + side * Mathf.Lerp(18f, 50f, v)), wide = Along(was.kind, yaw);
                if (Mathf.Abs(Mathf.DeltaAngle(yaw, Yaw(was.turn))) < 8f) yaw = TurnedOnABoard(was.kind, Yaw(was.turn) + 180f - side * 9f);
                return Free(others, o => BoardOf(o) == board, was.at.x + side * 0.07f * much, wide, 0.3f) is { } x ? new ShelfRest(was.kind, new Vector3(x, was.at.y, was.at.z), Quaternion.Euler(0f, yaw, 0f)) : was;
            case ShelfWay.Hangs or ShelfWay.HangsByItsRing:
                float at = Nearest(was.at.x);
                return OnThePeg(was.kind, at, side * (WayOf(was.kind) == ShelfWay.Hangs ? 5f + 9f * v : 30f + 60f * v));
            default:
                return was;
        }
    }

    static float Nearest(float x)
    {
        float best = PegAt(0);
        for (int k = 1; k < Pegs; k++)
            if (Mathf.Abs(PegAt(k) - x) < Mathf.Abs(best - x)) best = PegAt(k);
        return best;
    }
}
