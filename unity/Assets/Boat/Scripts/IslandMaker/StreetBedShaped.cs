using System.Collections.Generic;
using UnityEngine;

// The ground as a city's beds shape it (StreetBeds; #1783, brief 495): a square's shelf level, but for a street that leaves it lower at its edge; a street's bed at its own height, cut into the hill or filled up to it; and beside it a bank of turf (TurfBank), a wall or a cut (EarthRuns) up or down to the hill, eased off under a building (HeldFor), which has a pad of its own (Padded).
public sealed partial class StreetBeds
{
    float Shaped(Vector2 p, float h)
    {
        if (Count == 0) return h;
        var about = LevelsAbout(p);
        var level = On(about, p);
        if (level != null && !level.small && (h > 0f || Fills(level, p))) return ToTheQuay(p, h, UnderAStreet(p, level));
        if (h <= 0f && (h < -Wades || about == null || !about.Exists(l => l.shelf != null))) return h;
        if (h <= 0f) return Mathf.Lerp(h, LevelGround.Round(about, p, h), OffWhatIsKept(p));
        float natural = h;
        if (level != null) natural = h = level.y;
        else if (about != null && LevelGround.Round(about, p, h) is var round && round != h) h = Mathf.Lerp(natural, round, OffWhatIsKept(p));
        bool streets = cells.TryGetValue(Key(p), out var list), plots = plotBeds.TryGetValue(Key(p), out var under);
        if (!streets && !plots) return h;
        float held = kept.Count > 0 ? HeldFor(p) : 0f;
        float hi = float.MaxValue, cutPast = 0f, on = float.MaxValue;
        if (streets) (hi, cutPast, on) = Over(list, p);
        bool onStreet = on < float.MaxValue;
        if (streets && !onStreet)
        {
            float to = planned ? h : Mathf.Min(h, hi);
            if (!planned && level == null && held < 1f && natural > FillsFrom && !OnTheSlip(p)) to = Raised(list, p, natural, to, hi, cutPast, Mathf.Clamp01((natural - FillsFrom) / (FillsWhole - FillsFrom)) * OffWhatIsKept(p));
            h = Mathf.Lerp(to, h, held);
        }
        else if (streets && level == null && natural > FillsFrom && !OnTheSlip(p)) h = Mathf.Lerp(h, Mathf.Max(h, on), Mathf.Clamp01((natural - FillsFrom) / (FillsWhole - FillsFrom)) * OffWhatIsKept(p));
        if (byTheMetre && onStreet && natural > FillsWhole && !OnTheSlip(p)) return Mathf.Lerp(Mathf.Min(h, on), on, OffWhatIsKept(p));
        return Mathf.Min(plots ? Padded(under, p, h, held, onStreet) : h, on);
    }

    static (float hi, float cutPast, float on) Over(List<(StreetBed bed, int segment)> list, Vector2 p)
    {
        float hi = float.MaxValue, cutPast = 0f, on = float.MaxValue, nearest = float.MaxValue, height = 0f;
        StreetBed was = null;
        foreach (var (bed, k) in list)
        {
            if (bed != was)
            {
                if (nearest <= Shoulder) on = Mathf.Min(on, height);
                was = bed;
                nearest = float.MaxValue;
            }
            if (!bed.NearestWithin(k, p, StreetBeds.Reach, out float off, out float y)) continue;
            if (off < nearest) (nearest, height) = (off, y);
            if (off > Shoulder && StreetBeds.Reach - off > 0f && y + SquareShelf.Cut(off - Shoulder, bed.Walled(k, p)) is var most && most < hi) (hi, cutPast) = (most, off - Shoulder);
        }
        return (hi, cutPast, nearest <= Shoulder ? Mathf.Min(on, height) : on);
    }

    static float Padded(List<(Vector2 at, Vector2 front, float across, float deep, float y, bool fills)> under, Vector2 p, float h, float held, bool onStreet)
    {
        float hi = float.MaxValue, within = -1f, pad = float.MaxValue;
        foreach (var (at, f, across, deep, y, fills) in under)
        {
            var d = p - at;
            float u = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - deep), v = Mathf.Max(0f, Mathf.Abs(d.x * f.y - d.y * f.x) - across);
            float off = Mathf.Sqrt(u * u + v * v);
            if (fills && !onStreet) h = Mathf.Max(h, y - off * PadBank);
            if (off <= 0f)
            {
                float into = Mathf.Min(deep - Mathf.Abs(Vector2.Dot(d, f)), across - Mathf.Abs(d.x * f.y - d.y * f.x));
                if (into > within) (within, pad) = (into, y);
                continue;
            }
            float bank = off * Bank;
            if (bank <= Deepest) hi = Mathf.Min(hi, y + bank);
        }
        if (hi < h) h = Mathf.Lerp(hi, h, held);
        return Mathf.Min(h, pad);
    }

    static float Raised(List<(StreetBed bed, int segment)> list, Vector2 p, float natural, float h, float hi, float cutPast, float share)
    {
        float to = h, over = 0f;
        foreach (var (bed, k) in list)
        {
            if (!bed.NearestWithin(k, p, StreetBeds.Reach, out float off, out float y)) continue;
            if (y <= to || StreetBeds.Reach - off < 0f) continue;
            float past = Mathf.Max(0f, off - Shoulder), walled = bed.Walled(k, p);
            float down = past * Bank + TurfBank.Past(past);
            if (walled > 0f) down = Mathf.Lerp(down, Mathf.Max(0f, off - WallFrom) * WallBank, walled);
            float most = Mathf.Min(y - down, natural + Mathf.Max(0f, bed.Stands(k, p)) * FillsTwice + FillsOver);
            if (most > to && bed.Stands(k, p) > 0f) (to, over) = (most, past);
        }
        if (to > hi) to = Mathf.Lerp(hi, to, cutPast / Mathf.Max(1e-3f, cutPast + over));
        return Mathf.Lerp(h, to, share);
    }

    float HeldFor(Vector2 p)
    {
        if (!kept.TryGetValue(Key(p), out var list)) return 0f;
        float most = 0f;
        foreach (var (at, f, across, deep) in list)
        {
            var d = p - at;
            most = Mathf.Max(most, Mathf.Min(deep - Mathf.Abs(Vector2.Dot(d, f)), across - Mathf.Abs(d.x * f.y - d.y * f.x)) / KeptEases);
        }
        return Mathf.Clamp01(most);
    }

    float UnderAStreet(Vector2 p, LevelGround level)
    {
        float y = level.y;
        if (level.shelf == null || level.Off(p) < -YieldsWithin || !cells.TryGetValue(Key(p), out var list)) return y;
        foreach (var (bed, k) in list)
        {
            bed.Nearest(k, p, out float off, out float own);
            if (off <= 0f && own < y) y = own;
        }
        return y;
    }
}
