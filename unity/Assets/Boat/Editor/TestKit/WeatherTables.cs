using System.Globalization;
using System.Text;
using UnityEngine;

// The weather's tables for tools/measure/weather/weather.mjs (B43, B50, B55, T08): the weather ahead at a place, the storms counted at a place over days, the home waters, the land and sea breezes (B61), the calms (B59) and the fogs (B60), and the sea's heights at places and times, and tools/measure/weather/weather.cs's weather at the start, as lines for the tool to print. Pure arithmetic from the seed and the pace, the same code in the open Editor and in the .NET build (core/), so the two give the same numbers.
public static class WeatherTables
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Answer(string[] words, int seed, PaceSettings pace, string said, float latitude, float cloudBase, float cloudTop, float shift, double now, Vector2? here)
    {
        pace = Flagged(pace, string.Join(" ", words), ref said);
        double Flag(string name, double otherwise)
        {
            int i = System.Array.IndexOf(words, name);
            return i >= 0 && i + 1 < words.Length ? double.Parse(words[i + 1], NumberStyles.Float, Inv) : otherwise;
        }
        string At(int i) => i < words.Length ? words[i] : throw new System.ArgumentException("too few words for " + words[0]);
        Vector2 Where(string name) => name == "here" ? here ?? throw new System.ArgumentException("here is the camera: only the Editor in Play mode knows it") : Place(seed, pace, name);
        switch (words.Length > 0 ? words[0] : "")
        {
            case "ahead":
                return Ahead(seed, Where(At(1)), Flag("--from", now), double.Parse(At(2), Inv), pace, said, shift, latitude, Flag("--reach", double.NaN), Flag("--storm-in", double.NaN));
            case "count":
                return Count(seed, At(1), Where(At(1)), Flag("--from", 0.0), double.Parse(At(2), Inv), At(3) == "1", At(4) == "1", pace, said, latitude);
            case "home":
                return Home(seed, At(1), Where(At(1)), Flag("--from", 0.0), double.Parse(At(2), Inv), double.Parse(At(3), Inv), At(4) == "1", pace, said, latitude, cloudBase, cloudTop);
            case "waves":
                return Waves(seed, pace, int.Parse(At(1), Inv));
            case "breeze":
                return Breeze(seed, Where(At(1)), int.Parse(At(2), Inv), At(3) == "strong", pace, said, latitude);
            case "breeze-reach":
                return said + "; " + pace + "#" + WeatherAhead.BreezeReach(seed, pace);
            case "script":
                return AtTheStart();
            case "kinds":
                return Kinds();
            case "calm":
                return Calms(seed, At(1), Where(At(1)), Flag("--from", 0.0), double.Parse(At(2), Inv), At(3) == "1", pace, said, latitude);
            case "fog":
                return Fogs(seed, At(1), Where(At(1)), Flag("--from", 0.0), double.Parse(At(2), Inv), At(3) == "1", pace, said, latitude);
            case "lightning":
                return Lightning(seed, At(1), Where(At(1)), Flag("--from", Storms.QuietSeconds(pace)), double.Parse(At(2), Inv), double.Parse(At(3), Inv), pace, said);
            case "swell":
                return Swell(seed, At(1), Flag("--from", 0.0), double.Parse(At(2), Inv), double.Parse(At(3), Inv), pace, said);
            case "lane":
                return Lane(seed, Flag("--from", 0.0), double.Parse(At(1), Inv), Flag("--raft", 1.7), Flag("--canoe", 2.6), Flag("--every", 10.0), pace, said);
            case "passes":
                return Passes(At(1), double.Parse(At(2), Inv), At(3) == "1", pace, said);
            case "kind":
                return Kind(seed, At(1), At(2), Where(At(2)), Flag("--from", 0.0), double.Parse(At(3), Inv), At(4) == "1", pace, said);
        }
        throw new System.ArgumentException("no table called " + (words.Length > 0 ? words[0] : "(none)"));
    }

    public static string Passes(string seeds, double days, bool overhead, PaceSettings pace, string said)
    {
        var list = new System.Collections.Generic.List<int>();
        foreach (var w in seeds.Split(',')) list.Add(int.Parse(w, Inv));
        var r = new StringBuilder();
        r.Append(said).Append("; ").Append(pace.ToString()).Append('\n');
        foreach (var row in StormPasses.Table(list, days, pace, overhead))
            r.Append(string.Format(Inv, "{0}|{1}|{2}|{3:0}|{4:0}|{5}|{6}\n", row.seed, row.switches, row.place, row.at.x, row.at.y, string.Join(" ", System.Array.ConvertAll(row.passes, n => n.ToString(Inv))), row.overhead));
        return r.ToString();
    }

    public static Vector2 Place(int seed, PaceSettings pace, string name)
    {
        var home = IslandPlan.Home(seed);
        var steering = WeatherCells.Steering(seed);
        var across = new Vector2(steering.y, -steering.x);
        switch (name)
        {
            case "crossing": return 0.5f * (IslandPlan.Wreck(seed).dockFrom + home.DockHead);
            case "village": return home.DockHead;
            case "wreck": return IslandPlan.Wreck(seed).dockFrom;
            case "lane": return home.DockHead - across * 32000f;
            case "across20": return home.DockHead + across * 20000f;
            case "across40": return home.DockHead + across * 40000f;
            case "across60": return home.DockHead + across * 60000f;
            case "seas": return Storms.SeasMiddle(seed, pace);
            case "seasout": return Storms.SeasMiddle(seed, pace) + (Storms.SeasMiddle(seed, pace) - home.centre).normalized * (Storms.SeasRadius(pace) + 10000f);
            case "homelane": return HomeLane.Of(seed).Middle;
            case "homelane20": return HomeLane.Of(seed).Middle + HomeLane.Of(seed).Across * 20000f;
        }
        var km = System.Text.RegularExpressions.Regex.Match(name, @"^([\d.]+)km@(-?[\d.]+)$");
        if (km.Success)
        {
            double a = double.Parse(km.Groups[2].Value, Inv) * System.Math.PI / 180.0, d = double.Parse(km.Groups[1].Value, Inv) * 1000.0;
            return home.centre + new Vector2(Tenth(System.Math.Sin(a) * d), Tenth(System.Math.Cos(a) * d));
        }
        var xz = System.Text.RegularExpressions.Regex.Match(name, @"^(-?[\d.]+),(-?[\d.]+)$");
        if (xz.Success) return new Vector2(float.Parse(xz.Groups[1].Value, Inv), float.Parse(xz.Groups[2].Value, Inv));
        throw new System.ArgumentException("no place called " + name);
    }

    static string Bits(float v) => System.BitConverter.SingleToInt32Bits(v).ToString("x8", Inv);

    static float Tenth(double v) => float.Parse(v.ToString("0.0", Inv), Inv);

    public static PaceSettings Flagged(PaceSettings pace, string flags, ref string said)
    {
        pace = PaceSettings.FromFlags(flags.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries), "--", pace, out bool changed);
        if (changed) said += ", changed by the flags";
        return pace.Fit();
    }

    struct Flashing
    {
        public double first;
        public float size, height, flashes, nearest, seas;
    }

    public static string Lightning(int seed, string name, Vector2 place, double from, double days, double km, PaceSettings pace, string said)
    {
        const double step = 10.0;
        float within = (float)km * 1000f;
        var s = new WeatherCells.Systems();
        var seen = new System.Collections.Generic.Dictionary<int, Flashing>();
        var order = new System.Collections.Generic.List<int>();
        var seasAt = Storms.SeasMiddle(seed, pace);
        for (double t = from; t < from + days * pace.DaySeconds; t += step)
        {
            Storms.Gather(seed, pace.Weather(t), pace, place, within, s);
            for (int k = 0; k < Storms.Count(s); k++)
            {
                var site = s.sites[k];
                float d = (site.at - place).magnitude;
                if (d > within || site.towers <= 0f) continue;
                if (!seen.TryGetValue(site.key, out var f))
                {
                    f = new Flashing { first = t, size = site.size, nearest = d, seas = Storms.Seas(site.at, seasAt, pace) };
                    order.Add(site.key);
                }
                float rate = Storms.FlashesAMinute(site.flash);
                f.height = Mathf.Max(f.height, rate);
                f.flashes += rate * (float)step / 60f;
                f.nearest = Mathf.Min(f.nearest, d);
                seen[site.key] = f;
            }
        }
        var r = new StringBuilder();
        r.Append(string.Format(Inv, "The storms within {0:0} km of {1} over {2:0.##} days from {3:0} s, seed {4} ({5}): each storm's kind, size, flashes a minute at its height and over its life\n", km, name, days, from, seed, said));
        var kinds = new[] { "light", "middling", "great" };
        var count = new int[3];
        var none = new int[3];
        var least = new[] { float.MaxValue, float.MaxValue, float.MaxValue };
        var most = new float[3];
        var groups = new System.Collections.Generic.List<Flashing>();
        var towers = new System.Collections.Generic.List<int>();
        foreach (int key in order)
        {
            var f = seen[key];
            int g = groups.FindIndex(x => x.size == f.size && System.Math.Abs(x.first - f.first) < 600.0);
            if (g < 0)
            {
                groups.Add(f);
                towers.Add(1);
                continue;
            }
            var o = groups[g];
            o.height = Mathf.Max(o.height, f.height);
            o.flashes += f.flashes;
            o.nearest = Mathf.Min(o.nearest, f.nearest);
            o.seas = Mathf.Max(o.seas, f.seas);
            groups[g] = o;
            towers[g]++;
        }
        for (int i = 0; i < groups.Count; i++)
        {
            var f = groups[i];
            int c = System.Array.IndexOf(kinds, Storms.Kind(f.size));
            count[c]++;
            if (f.height <= 0f) none[c]++;
            least[c] = Mathf.Min(least[c], f.height);
            most[c] = Mathf.Max(most[c], f.height);
            r.Append(string.Format(Inv, "  {0,9:0} s {1,5:0.0} km{2} {3,-8} size {4:0.00} {5,2} tower{6} {7,5:0.0} a minute at its height ({8}), {9,4:0} flashes in all\n",
                f.first, f.nearest / 1000f, f.seas > 0f ? " seas" : "     ", kinds[c], f.size, towers[i], towers[i] == 1 ? " " : "s", f.height,
                f.height > 0f ? string.Format(Inv, "one every {0:0.0} s", 60f / f.height) : "none", f.flashes));
        }
        for (int c = 0; c < 3; c++)
            if (count[c] > 0)
                r.Append(string.Format(Inv, "{0}: {1} storms, {2} with no lightning, at their height {3:0.0} to {4:0.0} a minute\n", kinds[c], count[c], none[c], least[c], most[c]));
        return r.ToString();
    }

    public static string Kinds()
    {
        var r = new StringBuilder();
        foreach (var k in WeatherKinds.All)
        {
            r.Append(k.Name).Append('|').Append(k.Over.ToString("0.##", Inv)).Append('|');
            foreach (var st in k.Settings)
                r.Append(string.Format(Inv, "{0} {1} {2:0.###} {3:0.###} {4:0.###} {5};", st.name, st.Flag, st.byDefault, st.least, st.most, st.what));
            r.Append('|');
            foreach (var sign in k.Signs) r.Append(string.Format(Inv, "{0} {1:0.###} {2:0.###} {3} {4};", sign.name, sign.lead, sign.at, sign.needed ? 1 : 0, sign.ordered ? 1 : 0));
            r.Append('\n');
        }
        return r.ToString();
    }

    public static string Kind(int seed, string kindName, string name, Vector2 place, double from, double days, bool list, PaceSettings pace, string said)
    {
        var kind = WeatherKinds.Named(kindName) ?? throw new System.ArgumentException("no kind of weather called " + kindName);
        double span = days * pace.DaySeconds;
        var spells = WeatherKinds.Spells(kind, seed, place, from, span, pace);
        var s = new WeatherCells.Systems();
        float now = kind.Here(seed, place, from, pace, 0f, s);
        double on = 0.0, least = double.PositiveInfinity, most = 0.0, shortest = double.PositiveInfinity, longest = 0.0, leastLead = double.PositiveInfinity;
        int bare = 0, outOfOrder = 0;
        var each = new StringBuilder();
        bool signed = kind.Signs.Length > 0;
        for (int i = 0; i < spells.Count; i++)
        {
            var sp = spells[i];
            double goes = double.IsNaN(sp.goes) ? from + span : sp.goes;
            on += goes - sp.comes;
            if (!double.IsNaN(sp.goes))
            {
                shortest = System.Math.Min(shortest, sp.goes - sp.comes);
                longest = System.Math.Max(longest, sp.goes - sp.comes);
            }
            if (i > 0)
            {
                least = System.Math.Min(least, sp.comes - spells[i - 1].comes);
                most = System.Math.Max(most, sp.comes - spells[i - 1].comes);
            }
            var signs = signed && sp.comes > from ? WeatherKinds.SignsBefore(kind, seed, place, sp.comes, pace) : null;
            if (signs != null)
            {
                if (WeatherKinds.Bare(kind, signs)) bare++;
                if (!WeatherKinds.InOrder(kind, signs)) outOfOrder++;
                double lead = sp.comes - WeatherKinds.First(signs);
                if (!double.IsNaN(lead)) leastLead = System.Math.Min(leastLead, lead);
            }
            if (!list) continue;
            each.Append(string.Format(Inv, "{0:0.0} {1:0.0} {2:0.00}", sp.comes, sp.goes, sp.most));
            if (signs != null) foreach (double at in signs) each.Append(string.Format(Inv, " {0:0.0}", sp.comes - at));
            each.Append(';');
        }
        var signNames = new StringBuilder();
        foreach (var sign in kind.Signs) signNames.Append(sign.name).Append(';');
        return string.Join("|", kind.Name, name, place.x.ToString("0", Inv), place.y.ToString("0", Inv), said + "; " + pace, (span / 3600.0).ToString("0.0", Inv), now.ToString("0.000", Inv),
            spells.Count, spells.Count > 0 ? (spells[0].comes - from).ToString("0.0", Inv) : "NaN", least.ToString("0", Inv), most.ToString("0", Inv), shortest.ToString("0", Inv), longest.ToString("0", Inv),
            (on / span).ToString("0.000", Inv), signed ? bare.ToString(Inv) : "-", signed ? outOfOrder.ToString(Inv) : "-", leastLead.ToString("0", Inv), signNames, each);
    }

    public static string Calms(int seed, string name, Vector2 place, double from, double days, bool list, PaceSettings pace, string said, float latitude)
    {
        var kind = Calm.Weather;
        double span = days * pace.DaySeconds;
        var calms = WeatherKinds.Spells(kind, seed, place, from, span, pace);
        var storms = WeatherAhead.Storms(seed, place, from - 3600.0, span + 7200.0, pace);
        var s = new WeatherCells.Systems();
        double least = double.PositiveInfinity, most = 0.0, shortest = double.PositiveInfinity, longest = 0.0, leastLead = double.PositiveInfinity, on = 0.0;
        float windMost = 0f, strengthMost = 0f, acrossLeast = float.MaxValue, acrossMost = 0f;
        int overlapping = 0, signed = 0, bare = 0, outOfOrder = 0;
        var each = new StringBuilder();
        for (int i = 0; i < calms.Count; i++)
        {
            var c = calms[i];
            double goes = double.IsNaN(c.goes) ? from + span : c.goes, middle = 0.5 * (c.comes + goes);
            on += goes - c.comes;
            if (!double.IsNaN(c.goes))
            {
                shortest = System.Math.Min(shortest, c.goes - c.comes);
                longest = System.Math.Max(longest, c.goes - c.comes);
            }
            if (i > 0)
            {
                least = System.Math.Min(least, c.comes - calms[i - 1].comes);
                most = System.Math.Max(most, c.comes - calms[i - 1].comes);
            }
            var m = WeatherAhead.At(seed, place, middle, pace, 0f, latitude, s);
            windMost = Mathf.Max(windMost, m.wind.magnitude);
            strengthMost = Mathf.Max(strengthMost, m.strength);
            bool meets = false;
            foreach (var st in storms)
                if (st.arrives <= goes && (double.IsNaN(st.leaves) || st.leaves >= c.comes)) meets = true;
            if (meets) overlapping++;
            float sign = 0f;
            for (double t = c.comes; t <= goes; t += 10.0) sign = Mathf.Max(sign, Calm.StormNear(seed, place, pace.Weather(t), pace, null));
            if (sign >= WeatherAhead.SignAt) signed++;
            var signs = c.comes > from ? WeatherKinds.SignsBefore(kind, seed, place, c.comes, pace) : null;
            double lead = double.NaN;
            if (signs != null)
            {
                if (WeatherKinds.Bare(kind, signs)) bare++;
                if (!WeatherKinds.InOrder(kind, signs)) outOfOrder++;
                lead = c.comes - WeatherKinds.First(signs);
                if (!double.IsNaN(lead)) leastLead = System.Math.Min(leastLead, lead);
            }
            Across(seed, Calm.SiteOf(seed, place, pace), middle, pace, out float narrow, out float wide);
            acrossLeast = Mathf.Min(acrossLeast, narrow);
            acrossMost = Mathf.Max(acrossMost, wide);
            if (!list) continue;
            each.Append(string.Format(Inv, "{0:0.0} {1:0.0} {2:0.00} {3:0.00} {4} {5:0.0} {6:0.0}", c.comes, c.goes, m.wind.magnitude, m.strength, meets ? 1 : sign >= WeatherAhead.SignAt ? 2 : 0, narrow / 1000f, wide / 1000f));
            if (signs != null) foreach (double at in signs) each.Append(string.Format(Inv, " {0:0.0}", c.comes - at));
            each.Append(';');
        }
        double set = span / Calm.Period(pace);
        return string.Join("|", name, place.x.ToString("0", Inv), place.y.ToString("0", Inv), said + "; " + pace, (span / 3600.0).ToString("0.0", Inv), calms.Count, set.ToString("0.0", Inv),
            calms.Count > 0 ? (calms[0].comes - from).ToString("0.0", Inv) : "NaN", least.ToString("0", Inv), most.ToString("0", Inv), shortest.ToString("0", Inv), longest.ToString("0", Inv), (on / span).ToString("0.000", Inv),
            windMost.ToString("0.00", Inv), strengthMost.ToString("0.00", Inv), overlapping, signed, storms.Count, bare, outOfOrder, leastLead.ToString("0", Inv),
            (acrossLeast / 1000f).ToString("0.0", Inv), (acrossMost / 1000f).ToString("0.0", Inv), each);
    }

    public static string Fogs(int seed, string name, Vector2 place, double from, double days, bool list, PaceSettings pace, string said, float latitude)
    {
        var kind = Fog.Weather;
        double span = days * pace.DaySeconds, hour = pace.DaySeconds / 24.0, lead = kind.Lead(pace);
        var fogs = WeatherKinds.Spells(kind, seed, place, from, span, pace);
        var s = new WeatherCells.Systems();
        double least = double.PositiveInfinity, most = 0.0, shortest = double.PositiveInfinity, longest = 0.0, leastLead = double.PositiveInfinity, on = 0.0;
        float windMost = 0f, signWindMost = 0f, seeLeast = float.MaxValue, seeMost = 0f, set = pace[Fog.FogSee];
        int dawns = 0, rains = 0, either = 0, bare = 0, outOfOrder = 0, thick = 0;
        var each = new StringBuilder();
        for (int i = 0; i < fogs.Count; i++)
        {
            var c = fogs[i];
            double goes = double.IsNaN(c.goes) ? from + span : c.goes;
            on += goes - c.comes;
            if (!double.IsNaN(c.goes))
            {
                shortest = System.Math.Min(shortest, c.goes - c.comes);
                longest = System.Math.Max(longest, c.goes - c.comes);
            }
            if (i > 0)
            {
                least = System.Math.Min(least, c.comes - fogs[i - 1].comes);
                most = System.Math.Max(most, c.comes - fogs[i - 1].comes);
            }
            float h = pace.HourAt(c.comes, 0f), fromDawn = Mathf.Abs(Mathf.DeltaAngle(h * 15f, Fog.DawnHour * 15f)) / 15f;
            bool dawn = fromDawn <= 1f, rain = false;
            for (double t = c.comes - lead - hour; t <= c.comes + 1e-6 && !rain; t += 20.0)
                rain = Fog.RainAtPlace(seed, place, pace.Weather(t), pace, s, out _, out _) > Fog.RainAt;
            if (dawn) dawns++;
            if (rain) rains++;
            if (dawn || rain) either++;
            float wind = 0f, signWind = 0f, thinnest = float.MaxValue;
            for (double t = c.comes - lead; t <= goes + 1e-6; t += 20.0)
            {
                var m = WeatherAhead.At(seed, place, t, pace, 0f, latitude, s);
                if (t < c.comes) signWind = Mathf.Max(signWind, m.strength);
                else
                {
                    wind = Mathf.Max(wind, m.strength);
                    thinnest = Mathf.Min(thinnest, m.see);
                }
            }
            windMost = Mathf.Max(windMost, wind);
            signWindMost = Mathf.Max(signWindMost, signWind);
            seeLeast = Mathf.Min(seeLeast, thinnest);
            seeMost = Mathf.Max(seeMost, thinnest);
            if (thinnest <= 1.25f * set && thinnest >= 0.75f * set) thick++;
            var signs = c.comes > from ? WeatherKinds.SignsBefore(kind, seed, place, c.comes, pace) : null;
            if (signs != null)
            {
                if (WeatherKinds.Bare(kind, signs)) bare++;
                if (!WeatherKinds.InOrder(kind, signs)) outOfOrder++;
                double first = c.comes - WeatherKinds.First(signs);
                if (!double.IsNaN(first)) leastLead = System.Math.Min(leastLead, first);
            }
            if (!list) continue;
            int why = Fog.At(seed, place, pace.Weather(0.5 * (c.comes + goes)), pace).why;
            each.Append(string.Format(Inv, "{0:0.0} {1:0.0} {2:0.00} {3} {4} {5:0.00} {6:0.0} {7}", c.comes, c.goes, h, dawn ? 1 : 0, rain ? 1 : 0, wind, thinnest, why));
            if (signs != null) foreach (double at in signs) each.Append(string.Format(Inv, " {0:0.0}", c.comes - at));
            each.Append(';');
        }
        return string.Join("|", name, place.x.ToString("0", Inv), place.y.ToString("0", Inv), said + "; " + pace, (span / 3600.0).ToString("0.0", Inv), fogs.Count, (span / Fog.Period(pace)).ToString("0.0", Inv),
            fogs.Count > 0 ? (fogs[0].comes - from).ToString("0.0", Inv) : "NaN", least.ToString("0", Inv), most.ToString("0", Inv), shortest.ToString("0", Inv), longest.ToString("0", Inv), (on / span).ToString("0.000", Inv),
            dawns, rains, either, windMost.ToString("0.00", Inv), seeLeast.ToString("0.0", Inv), seeMost.ToString("0.0", Inv), thick, bare, outOfOrder, leastLead.ToString("0", Inv), signWindMost.ToString("0.00", Inv), each);
    }

    static void Across(int seed, Vector2 site, double world, PaceSettings pace, out float narrow, out float wide)
    {
        narrow = float.MaxValue;
        wide = 0f;
        double weather = pace.Weather(world);
        for (int b = 0; b < 8; b++)
        {
            float a = b * Mathf.PI / 8f, chord = 0f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            foreach (float side in new[] { 1f, -1f })
            {
                float r = 0f;
                while (r < 20000f && Calm.Level(Calm.Regional(seed, site + way * (side * (r + 100f)), weather, pace)) >= Calm.StillAt) r += 100f;
                chord += r;
            }
            narrow = Mathf.Min(narrow, chord);
            wide = Mathf.Max(wide, chord);
        }
    }

    public static string Breeze(int seed, Vector2 place, int day, bool strong, PaceSettings pace, string said, float latitude)
    {
        if (day <= 0) day = WeatherAhead.FindDay(seed, place, pace, 1, 400, !strong);
        if (day <= 0) return "none";
        return day.ToString(Inv) + "#" + said + "; " + pace + "#" + WeatherAhead.BreezeDay(seed, place, day, pace, latitude);
    }

    public static string Ahead(int seed, Vector2 place, double from, double hours, PaceSettings pace, string said, float shift, float latitude, double reach, double stormIn)
    {
        var r = new StringBuilder();
        r.Append("(" + said + ")\n");
        r.Append(WeatherAhead.Ahead(seed, place, from, hours, pace, shift, latitude));
        if (!double.IsNaN(reach))
        {
            double at = WeatherAhead.FirstReaches(seed, place, from, (float)reach, pace, 48 * 3600.0, 1.0);
            r.Append(double.IsNaN(at) ? "The wind does not reach wind level " + reach.ToString("0.0#", Inv) + " in 48 hours\n"
                : string.Format(Inv, "The wind first reaches wind level {0:0.0#} at {1:0.0} s of the world's clock ({2:0.0} s after {3:0}), {4:0.0} s into the seed's weather\n", reach, at, at - from, from, pace.Weather(at)));
        }
        if (!double.IsNaN(stormIn))
        {
            double onset = WeatherAhead.NextStorm(seed, place, from, (float)stormIn, pace);
            r.Append(double.IsNaN(onset) ? "No storm comes overhead here in the next 48 hours of the weather\n"
                : string.Format(Inv, "The next storm here with {0:0} s calm before it: {1:0.0} s into the seed's weather; to have it {0:0} s after {2:0}, the weather's start is {3:0.0} s\n",
                    stormIn, pace.Weather(onset), from, pace.Weather(onset) - (from + stormIn) * pace.weatherPace));
        }
        return r.ToString();
    }

    public static string Count(int seed, string name, Vector2 place, double from, double days, bool list, bool waves, PaceSettings pace, string said, float latitude)
    {
        double span = days * pace.DaySeconds;
        var storms = WeatherAhead.Storms(seed, place, from, span, pace);
        var r = new StringBuilder();
        r.Append(string.Format(Inv, "{0}|{1:0}|{2:0}|{3}|{4}|{5:0.0}|", name, place.x, place.y, storms.Count, said + "; " + pace, span / 3600.0));
        double overheadAll = 0.0;
        foreach (var st in storms) overheadAll += (double.IsNaN(st.leaves) ? from + span : st.leaves) - st.arrives;
        double first = storms.Count > 0 ? storms[0].arrives - from : double.NaN, least = double.PositiveInfinity, most = 0.0, longest = 0.0, shortest = double.PositiveInfinity, leastLead = double.PositiveInfinity;
        int night = 0, bare = 0, outOfOrder = 0, great = 0, light = 0;
        double lastGreat = double.NaN, greatLeast = double.PositiveInfinity, greatMost = 0.0;
        float seaMost = 0f, seaLight = 0f, seaMiddling = 0f, seaGreat = 0f;
        var each = new StringBuilder();
        for (int i = 0; i < storms.Count; i++)
        {
            var st = storms[i];
            if (i > 0)
            {
                double gap = st.arrives - storms[i - 1].arrives;
                least = System.Math.Min(least, gap);
                most = System.Math.Max(most, gap);
            }
            double over = double.IsNaN(st.leaves) ? double.NaN : st.leaves - st.arrives;
            if (!double.IsNaN(over))
            {
                longest = System.Math.Max(longest, over);
                shortest = System.Math.Min(shortest, over);
            }
            double middle = double.IsNaN(st.leaves) ? st.arrives : 0.5 * (st.arrives + st.leaves);
            float hour = pace.HourAt(middle, 0f);
            bool dark = Sky.SunDirection(hour, latitude).y < 0f;
            if (dark) night++;
            var signs = WeatherAhead.SignsBefore(seed, place, st.arrives, pace);
            if (signs.Bare) bare++;
            if (!signs.InOrder) outOfOrder++;
            double lead = st.arrives - signs.First;
            if (!double.IsNaN(lead)) leastLead = System.Math.Min(leastLead, lead);
            string kind = Storms.Kind(st.size);
            if (kind == "light") light++;
            if (kind == "great")
            {
                great++;
                if (!double.IsNaN(lastGreat))
                {
                    greatLeast = System.Math.Min(greatLeast, st.arrives - lastGreat);
                    greatMost = System.Math.Max(greatMost, st.arrives - lastGreat);
                }
                lastGreat = st.arrives;
            }
            float sea = waves ? SeaOfWeatherAhead.HighestSea(seed, place, st, pace) : float.NaN;
            if (!float.IsNaN(sea))
            {
                seaMost = System.Math.Max(seaMost, sea);
                if (kind == "light") seaLight = System.Math.Max(seaLight, sea);
                else if (kind == "great") seaGreat = System.Math.Max(seaGreat, sea);
                else seaMiddling = System.Math.Max(seaMiddling, sea);
            }
            if (list)
                each.Append(string.Format(Inv, "{0:0.0} {1:0.0} {2:0.00} {3:0.00} {4} {5:0.0} {6:0.0} {7:0.0} {8:0.0} {9:0.00} {10:0.00};", st.arrives, over, st.most, hour, dark ? 1 : 0,
                    st.arrives - signs.cirrus, st.arrives - signs.high, st.arrives - signs.mid, st.arrives - signs.towers, st.size, sea));
        }
        r.Append(string.Format(Inv, "{0:0.0}|{1:0}|{2:0}|{3:0}|{4:0}|{5}|{6}|{7}|{8:0}|{9}|{10}|{11:0}|{12:0}|{13:0.00}|{14:0.00}|{15:0.00}|{16:0.00}|{17:0.000}|",
            first, least, most, shortest, longest, night, bare, outOfOrder, leastLead, light, great, greatLeast, greatMost, seaMost, seaLight, seaMiddling, seaGreat, overheadAll / span));
        r.Append(each);
        return r.ToString();
    }

    public static string Home(int seed, string name, Vector2 place, double from, double days, double step, bool sea, PaceSettings pace, string said, float latitude, float cloudBase, float cloudTop)
    {
        const float earth = WorldShapes.EarthRadius, eye = 3f, range = 60000f;
        double span = days * pace.DaySeconds;
        var all = new WeatherCells.Systems();
        var s = new WeatherCells.Systems();
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        int samples = 0, seen = 0, seenNear = 0, run = 0, runMost = 0, k = 0, clear = 0, clearMost = 0, stormy = 0, stormyMost = 0;
        double runMostEnds = from;
        float nearMost = 0f, nearLeast = float.MaxValue, windMost = 0f, seaMost = 0f;
        double windAt = from, seaAt = from;
        for (double t = from; t < from + span; t += step, k++)
        {
            Storms.Gather(seed, pace.Weather(t), pace, place, range, all);
            float near = float.MaxValue;
            for (int n = 0; n < Storms.Count(all); n++)
            {
                var site = all.sites[n];
                if (site.towers < WeatherAhead.TowersAt) continue;
                float d = (site.at - place).magnitude;
                if (d > range) continue;
                float top = cloudBase + site.towers * Mathf.Lerp(0.6f, 1f, site.size) * (cloudTop - cloudBase);
                if (Mathf.Sqrt(2f * earth * top) + Mathf.Sqrt(2f * earth * eye) < d) continue;
                near = Mathf.Min(near, d);
            }
            samples++;
            if (near <= 30000f)
            {
                seenNear++;
                clear = 0;
                stormyMost = System.Math.Max(stormyMost, ++stormy);
            }
            else
            {
                stormy = 0;
                clearMost = System.Math.Max(clearMost, ++clear);
            }
            if (near < float.MaxValue)
            {
                seen++;
                run = 0;
                nearMost = Mathf.Max(nearMost, near);
                nearLeast = Mathf.Min(nearLeast, near);
            }
            else if (++run > runMost)
            {
                runMost = run;
                runMostEnds = t;
            }
            var m = WeatherAhead.At(seed, place, t, pace, 0f, latitude, s);
            if (m.strength > windMost)
            {
                windMost = m.strength;
                windAt = t;
            }
            if (sea && k % 2 == 0)
            {
                float h = SeaOfWeatherAhead.Sea(seed, place, t, pace, waves, energy, scratch, s);
                if (h > seaMost)
                {
                    seaMost = h;
                    seaAt = t;
                }
            }
        }
        var centre = IslandPlan.Home(seed).centre;
        float home = Storms.Home(place, centre, pace);
        return string.Join("|", name, place.x.ToString("0", Inv), place.y.ToString("0", Inv), ((place - centre).magnitude / 1000f).ToString("0.0", Inv), home.ToString("0.00", Inv),
            said + "; " + pace, (span / 3600.0).ToString("0.0", Inv), samples, seen, (runMost * step).ToString("0", Inv), runMostEnds.ToString("0", Inv), nearLeast.ToString("0", Inv), nearMost.ToString("0", Inv),
            windMost.ToString("0.00", Inv), windAt.ToString("0", Inv), seaMost.ToString("0.00", Inv), seaAt.ToString("0", Inv), seenNear, (clearMost * step).ToString("0", Inv), (stormyMost * step).ToString("0", Inv));
    }

    public static Vector2 Neighbour(int seed)
    {
        var home = IslandPlan.Home(seed);
        var near = new System.Collections.Generic.List<IslandPlan>();
        IslandPlan.Near(seed, home.centre, 12000f, near);
        IslandPlan best = null;
        foreach (var p in near)
            if ((p.centre - home.centre).sqrMagnitude > 1f && (best == null || (p.centre - home.centre).sqrMagnitude < (best.centre - home.centre).sqrMagnitude)) best = p;
        return best != null ? best.centre : IslandPlan.Wreck(seed).centre;
    }

    public static float Bearing(Vector2 toward) => Mathf.Repeat(Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg + 180f, 360f);

    public static string Swell(int seed, string name, double from, double minutes, double step, PaceSettings pace, string said)
    {
        var home = IslandPlan.Home(seed);
        var to = name == "crossing" ? Neighbour(seed) : Place(seed, pace, name);
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        var s = new WeatherCells.Systems();
        var r = new StringBuilder();
        r.Append(said).Append("; swell on the way from ").Append(home.DockHead.x.ToString("0", Inv)).Append(',').Append(home.DockHead.y.ToString("0", Inv))
            .Append(" to ").Append(to.x.ToString("0", Inv)).Append(',').Append(to.y.ToString("0", Inv)).Append(", seed ").Append(seed.ToString(Inv)).Append('\n');
        r.Append("minute|from deg|swell m|swell length m|swell period s|wind from deg|wind sea m|wind sea period s|wind level\n");
        int samples = (int)System.Math.Floor(minutes / step + 1e-6);
        float first = float.NaN, most = 0f, turned = 0f, least = float.MaxValue, highest = 0f, lowestRatio = float.MaxValue;
        for (int n = 0; n <= samples; n++)
        {
            double world = from + n * step * 60.0;
            float k = samples > 0 ? (float)n / samples : 0f;
            var place = Vector2.Lerp(home.DockHead, to, k);
            float windHs = SeaOfWeatherAhead.Sea(seed, place, world, pace, waves, energy, scratch, s);
            float windPeriod = waves.MeanPeriod;
            var windWay = Vector2.zero;
            for (int i = 0; i < waves.drawn; i++) windWay += waves.waves[i].dir * (waves.waves[i].a * waves.waves[i].a);
            var m = WeatherAhead.At(seed, place, world, pace, 0f, 15f, s);
            var (toward, height, length) = SeaWaves.FarSwell(seed, pace.Weather(world), pace[Storms.SwellStrength]);
            float bearing = Bearing(toward);
            if (float.IsNaN(first)) first = bearing;
            float off = Mathf.DeltaAngle(first, bearing);
            most = Mathf.Max(most, Mathf.Abs(off));
            turned = off;
            least = Mathf.Min(least, height);
            highest = Mathf.Max(highest, height);
            if (windHs > 0.01f) lowestRatio = Mathf.Min(lowestRatio, height / windHs);
            r.Append((n * step).ToString("0", Inv)).Append('|').Append(bearing.ToString("0.0", Inv)).Append('|').Append(height.ToString("0.00", Inv)).Append('|')
                .Append(length.ToString("0", Inv)).Append('|').Append(SeaWaves.Period(length).ToString("0.0", Inv)).Append('|').Append(Bearing(windWay).ToString("0.0", Inv)).Append('|')
                .Append(windHs.ToString("0.00", Inv)).Append('|').Append(windPeriod.ToString("0.0", Inv)).Append('|').Append(m.strength.ToString("0.00", Inv)).Append('\n');
        }
        r.Append("drift most ").Append(most.ToString("0.0", Inv)).Append(" deg, at the end ").Append(turned.ToString("0.0", Inv)).Append(" deg; swell ")
            .Append(least.ToString("0.00", Inv)).Append(" to ").Append(highest.ToString("0.00", Inv)).Append(" m; swell over wind sea at least ")
            .Append(lowestRatio.ToString("0.00", Inv)).Append('\n');
        return r.ToString();
    }

    public static string Waves(int seed, PaceSettings pace, int count)
    {
        var r = new StringBuilder();
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        var s = new WeatherCells.Systems();
        var centre = IslandPlan.Home(seed).centre;
        for (int i = 0; i < count; i++)
        {
            double bearing = i * 137.50777 * System.Math.PI / 180.0, far = 2000.0 + i * 7919 % 50 * 1000.0;
            var place = centre + new Vector2((float)(System.Math.Sin(bearing) * far), (float)(System.Math.Cos(bearing) * far));
            double world = 600.0 + i * 2161.3;
            float hs = SeaOfWeatherAhead.Sea(seed, place, world, pace, waves, energy, scratch, s);
            waves.Advance(world, place.x, place.y);
            var (height, velocity) = waves.Sample(new Vector2(3.7f, -1.9f));
            var moved = waves.Displacement(Vector2.zero);
            r.Append(i.ToString(Inv));
            foreach (float v in new[] { place.x, place.y, hs, height, velocity.x, velocity.y, velocity.z, moved.y, waves.FloatedHeight }) r.Append(' ').Append(Bits(v));
            r.Append(' ').Append(System.BitConverter.DoubleToInt64Bits(world).ToString("x16", Inv)).Append(' ').Append(waves.drawn.ToString(Inv)).Append(' ').Append(waves.count.ToString(Inv)).Append('\n');
        }
        return r.ToString();
    }

    public static string AtTheStart()
    {
        int seed = 1;
        var at = new UnityEngine.Vector2(0f, 0f);
        double from = 0, step = 30, until = 2700;
        var s = new WeatherCells.Systems();
        var r = new System.Text.StringBuilder();
        string[] names = { "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW" };
        r.Append(" min  hum storm ovc tops | cirr high  mid rain strat | warm  cold |  wind      m/s str  cells\n");
        for (double t = from; t <= until; t += step)
        {
            var drift = WeatherCells.Steering(seed) * (float)(8.0 * t);
            WeatherCells.Now(seed, t, at, s);
            var l = WeatherCells.At(seed, at, drift, s);
            var w = WeatherCells.Wind(seed, at, s);
            WeatherCells.Fronts(at, s, out float warm, out float cold);
            float bearing = UnityEngine.Mathf.Repeat(UnityEngine.Mathf.Atan2(-w.x, -w.y) * UnityEngine.Mathf.Rad2Deg, 360f);
            int storms = 0, towers = 0;
            for (int i = 0; i < s.cellCount; i++)
            {
                var c = s.cells[i];
                if ((c.at - at).magnitude > 40000f) continue;
                if (c.storm * c.intensity > 0.3f) storms++;
                else if (c.intensity > 0.3f) towers++;
            }
            r.Append($"{t / 60.0,4:0.0} {l.humidity,4:0.00} {l.storm,5:0.00} {l.overcast,4:0.00} {l.tops,4:0.00} | {l.cirrus,4:0.00} {l.high,4:0.00} {l.mid,4:0.00} {l.rainSheet,4:0.00} {l.stratus,5:0.00} | "
                + $"{(float.IsNaN(warm) ? "   - " : (warm / 1000f).ToString("0.0").PadLeft(5))} {(float.IsNaN(cold) ? "   - " : (cold / 1000f).ToString("0.0").PadLeft(5))} | "
                + $"{names[UnityEngine.Mathf.RoundToInt(bearing / 22.5f) % 16],-4} {w.magnitude,4:0.0} {WeatherCells.Strength(w.magnitude),4:0.0}  {towers}t {storms}s\n");
        }

        int n = 0, clear = 0, fair = 0, deck = 0, veil = 0, rain = 0, stratus = 0, storm = 0, most = 0;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int k = 0; k < 40; k++)
        {
            double t = 5000 + k * 977;
            var drift = WeatherCells.Steering(seed) * (float)(8.0 * t);
            for (int gx = 0; gx < 20; gx++)
                for (int gz = 0; gz < 10; gz++)
                {
                    var p = new UnityEngine.Vector2(gx * 30000f - 300000f, gz * 30000f - 150000f);
                    WeatherCells.Now(seed, t, p, s, 40000f);
                    var l = WeatherCells.At(seed, p, drift, s);
                    n++;
                    if (l.storm > 0.3f) storm++;
                    else if (l.rainSheet > 0.4f) rain++;
                    else if (l.stratus > 0.4f) stratus++;
                    else if (l.mid > 0.4f || l.high > 0.4f) veil++;
                    else if (l.humidity >= 0.8f || l.overcast > 0.4f) deck++;
                    else if (l.humidity >= 0.25f) fair++;
                    else clear++;
                    int near = 0;
                    for (int i = 0; i < s.cellCount; i++)
                        if ((s.cells[i].at - p).magnitude < 40000f && s.cells[i].storm * s.cells[i].intensity > 0.3f) near++;
                    most = System.Math.Max(most, near);
                }
        }
        float pc(int v) => 100f * v / n;
        r.Append($"\nmap: clear {pc(clear):0}%  fair cumulus {pc(fair):0}%  deck {pc(deck):0}%  veil {pc(veil):0}%  rain {pc(rain):0}%  stratus {pc(stratus):0}%  storm {pc(storm):0}%;  most storms within 40 km {most}\n");

        var d0 = WeatherCells.Steering(seed) * 4800f;
        for (int k = 0; k < 2; k++)
        {
            sw.Restart();
            WeatherCells.Now(seed, 600, at, s);
            for (int j = 0; j < 128; j++) for (int i = 0; i < 128; i++) WeatherCells.At(seed, new UnityEngine.Vector2(i * 937.5f - 60000f, j * 937.5f - 60000f), d0, s);
        }
        r.Append($"bake: {sw.Elapsed.TotalMilliseconds:0} ms, {s.lowCount} lows, {s.highCount} highs, {s.cellCount} cells gathered\n");
        return r.ToString();
    }

    public const float CrossingEndsShortOfTheCity = 2000f;
    public const double CrossingLooksEvery = 60.0, LaneSignsLookBack = 3600.0;

    public static string Lane(int seed, double from, double hours, double raft, double canoe, double everyMinutes, PaceSettings pace, string said)
    {
        var ends = HomeLane.Of(seed);
        var r = new StringBuilder();
        r.Append(string.Format(Inv, "the home lane: home {0:0},{1:0} to the nearest great city {2:0},{3:0}, {4:0.0} km; {5:0} hours from {6:0} s; {7}\n",
            ends.home.x, ends.home.y, ends.city.x, ends.city.y, ends.Km, hours, from, said + "; " + pace));
        if (!ends.any) return r.Append("no city: no lane\n").ToString();
        double span = hours * 3600.0;
        r.Append("place | km off the lane | storms | an hour | warning, mean min | median min | least min | most min | bare\n");
        foreach (var name in new[] { "village", "homelane", "homelane20" })
        {
            var at = Place(seed, pace, name);
            var storms = WeatherAhead.Storms(seed, at, from, span, pace);
            var leads = new System.Collections.Generic.List<double>();
            int bare = 0;
            foreach (var st in storms)
            {
                var signs = WeatherAhead.SignsBefore(seed, at, st.arrives, pace, LaneSignsLookBack);
                if (signs.Bare) bare++;
                double lead = st.arrives - signs.First;
                if (!double.IsNaN(lead)) leads.Add(lead / 60.0);
            }
            leads.Sort();
            double mean = 0.0;
            foreach (var l in leads) mean += l / leads.Count;
            r.Append(string.Format(Inv, "{0} | {1:0.0} | {2} | {3:0.00} | {4:0.0} | {5:0.0} | {6:0.0} | {7:0.0} | {8}\n", name, ends.Off(at) / 1000f, storms.Count, storms.Count / hours,
                leads.Count > 0 ? mean : double.NaN, leads.Count > 0 ? leads[leads.Count / 2] : double.NaN, leads.Count > 0 ? leads[0] : double.NaN, leads.Count > 0 ? leads[leads.Count - 1] : double.NaN, bare));
        }
        var start = IslandPlan.Home(seed).DockHead;
        var end = ends.city - ends.Way * CrossingEndsShortOfTheCity;
        float metres = (end - start).magnitude;
        r.Append(string.Format(Inv, "crossings from the village's dock head to {0:0} m short of the city's middle, {1:0.0} km, one setting off every {2:0} min, a storm met when one is over the boat (over half) at a look every {3:0} s\n",
            CrossingEndsShortOfTheCity, metres / 1000f, everyMinutes, CrossingLooksEvery));
        r.Append("boat | m/s | minutes | crossings | met a storm | share\n");
        var s = new WeatherCells.Systems();
        foreach (var (boat, speed) in new[] { ("raft", raft), ("canoe", canoe) })
        {
            double takes = metres / speed;
            int crossings = 0, met = 0;
            for (double leaves = from; leaves + takes <= from + span; leaves += everyMinutes * 60.0)
            {
                crossings++;
                for (double t = 0.0; t <= takes; t += CrossingLooksEvery)
                {
                    var at = Vector2.Lerp(start, end, (float)(t / takes));
                    if (Storms.Weather.Here(seed, at, leaves + t, pace, 0f, s) < Storms.Weather.Over) continue;
                    met++;
                    break;
                }
            }
            r.Append(string.Format(Inv, "{0} | {1:0.0} | {2:0} | {3} | {4} | {5:P1}\n", boat, speed, takes / 60.0, crossings, met, crossings > 0 ? (double)met / crossings : 0.0));
        }
        return r.ToString();
    }
}
