// The charts of where the three cities stand (ThreeSitesTool): a world a file, the near setting over the far one, each with every island, the great cities, the ways a crew sails anyway, the three places, and round each how far off it is seen: the peak's top over the sea's edge from a deck, in the clearest air at dawn and at noon; the smoke; the lamps.
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class ThreeSitesChart
{
    public const float Wide = 1500f, High = 800f;
    const float Shows = 122000f, ClearAir = Air.ClearReach, Deck = 2.5f;
    const string Peak = "#2c4a9a", Hollow = "#a4471f", Deep = "#0c7f79", Ink = "#2b2820", Door = "#a87a12";

    public static int Charts(string folder, int worlds)
    {
        Directory.CreateDirectory(folder);
        System.Threading.Tasks.Parallel.For(1, worlds + 1, seed =>
        {
            var s = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "<svg xmlns='http://www.w3.org/2000/svg' width='{0}' height='{1}' viewBox='0 0 {0} {1}' font-family='Georgia, serif' font-size='17'><rect width='100%' height='100%' fill='#f3ecdc'/>", Wide, 2f * High));
            Panel(s, ThreeCities.Of(seed, false), 0f);
            Panel(s, ThreeCities.Of(seed, true), High);
            File.WriteAllText(Path.Combine(folder, $"world-{seed}.svg"), s.Append("</svg>").ToString());
        });
        return 0;
    }

    public static float SeenAcross(float noticed, float eye) => Mathf.Min(ThreeCities.Curve.SeenTo(ThreeNumbers.PeakTop, eye), -Mathf.Log(noticed) * ClearAir);

    static void Panel(StringBuilder s, ThreeSites t, float top)
    {
        var home = World.HomeCentre;
        float scale = Wide / (2f * Shows), middle = 0.5f * (World.North + World.South);
        string N(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);
        float X(Vector2 at) => Wide * 0.5f + World.Offset(home, at).x * scale;
        float Y(Vector2 at) => top + High * 0.5f - (at.y - middle) * scale + 14f;
        void Ring(Vector2 at, float metres, string stroke, string dash, string fill = "none")
        {
            for (int k = -1; k <= 1; k++) s.Append($"<circle cx='{N(X(at) + k * World.Around * scale)}' cy='{N(Y(at))}' r='{N(metres * scale)}' fill='{fill}' stroke='{stroke}' stroke-width='1.6' stroke-dasharray='{dash}'/>");
        }
        void Line(Vector2 a, Vector2 b, string stroke, string dash = "none")
        {
            var end = a + World.Offset(a, b);
            float x = X(a), over = (end.x - a.x) * scale;
            s.Append($"<line x1='{N(x)}' y1='{N(Y(a))}' x2='{N(x + over)}' y2='{N(Y(b))}' stroke='{stroke}' stroke-width='3' stroke-dasharray='{dash}'/>");
        }
        void Mark(Vector2 at, float r, string fill, string name, float dx, float dy, string anchor = "start")
        {
            s.Append($"<circle cx='{N(X(at))}' cy='{N(Y(at))}' r='{N(r)}' fill='{fill}' stroke='#fff' stroke-width='1.5'/><text x='{N(X(at) + dx)}' y='{N(Y(at) + dy)}' fill='{fill}' stroke='#e6eeee' stroke-width='4' paint-order='stroke' font-weight='bold' text-anchor='{anchor}'>{name}</text>");
        }
        s.Append($"<svg x='0' y='{N(top)}' width='{N(Wide)}' height='{N(High)}' viewBox='0 {N(top)} {N(Wide)} {N(High)}'><rect x='8' y='{N(top + 8f)}' width='{N(Wide - 16f)}' height='{N(High - 16f)}' fill='#e6eeee' stroke='#8a8069'/>");
        Ring(EveningDoorPlace.Centre, EveningDoorPlace.Quiet, Door, "2 5", "#f6edcd");
        Ring(t.peak.at, SeenAcross(ThreeNumbers.Noticed, Deck), Peak, "none", "#2c4a9a18");
        Ring(t.peak.at, SeenAcross(ThreeNumbers.Noticed / ThreeNumbers.HighSunLeaves, Deck), Peak, "6 5");
        Ring(t.hollow.at, ThreeNumbers.SmokeSeenTo, Hollow, "none", "#a4471f1c");
        Ring(t.deep.at, ThreeNumbers.LampsRoam, Deep, "none", "#0c7f7930");
        foreach (var i in t.world.isles)
            if (i.key != t.peak.insteadOf) s.Append($"<circle cx='{N(X(i.at))}' cy='{N(Y(i.at))}' r='{N(Mathf.Max(1.4f, i.reach * scale))}' fill='#b3a982'/>");
        Line(t.world.yard, home, Hollow);
        Line(t.world.cities[t.peak.by], home, Peak);
        Line(EveningDoorPlace.Centre, home, Deep);
        Line(t.world.yard, t.hollow.at, Hollow, "2 6");
        Line(t.hollow.at, home, Hollow, "2 6");
        Line(t.world.cities[t.peak.by], t.peak.at, Peak, "2 6");
        Line(t.peak.at, home, Peak, "2 6");
        foreach (var c in t.world.cities) Mark(c, 6f, Ink, c == t.world.yard ? "the ship's city" : "", 10f, 22f);
        Mark(home, 8f, Ink, "home", -12f, 26f, "end");
        Mark(EveningDoorPlace.Centre, 7f, Door, "the Evening Door", 0f, 26f, "middle");
        Mark(t.hollow.at, 8f, Hollow, "the hollow", 12f, -8f);
        Mark(t.deep.at, 8f, Deep, "the deep", 0f, -14f, "middle");
        Mark(t.peak.at, 11f, Peak, "the peak", 0f, -18f, "middle");
        float away = World.Distance(home, t.peak.at);
        s.Append($"<text x='28' y='{N(top + 40f)}' font-size='25' fill='{Ink}'>World {t.world.seed}, the peak {(t.far ? "far" : "near")}: {N(away / 1000f)} km from home{(t.far ? ", never seen from there" : $", {N(ThreeCities.Curve.Degrees(ThreeNumbers.PeakTop, away, 1.7f))} degrees over the sea's edge")}</text>");
        float bar = 20000f * scale, foot = top + High - 26f;
        s.Append($"<line x1='28' y1='{N(foot)}' x2='{N(28f + bar)}' y2='{N(foot)}' stroke='{Ink}' stroke-width='2.5'/><text x='{N(36f + bar)}' y='{N(foot + 6f)}'>20 km</text><text x='{N(150f + bar)}' y='{N(foot + 6f)}' font-size='15'>Filled rings: how far off each is seen when the air is clearest, the peak at dawn; dashed: the peak at noon. Lines: ways the crew sails anyway; dotted: by the city.</text></svg>");
    }
}
