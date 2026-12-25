using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Experiment #1161: can the helm read from a crewmate's held-out arm (FreeHands.Hand, Ahead) which way a sign lies, or does the arm as built point too far off, against an arm aimed through the looked-at point.
public static class Program
{
    const double DeckOverSea = 1.5, EyeOverDeck = 1.62;
    static readonly double[] Ranges = { 100, 500, 2000 };
    static readonly double[] Behind = { 5, 10, 15 };
    static readonly double[] Bearings = { 0, 30, 90 };
    static readonly ArmKind[] Kinds = { ArmKind.AsBuilt, ArmKind.YawAimed, ArmKind.AlongLook, ArmKind.Aimed };
    static readonly StringBuilder text = new();

    static double EyeY => DeckOverSea + EyeOverDeck;

    static D3 Bow => new(0, EyeY, 0);

    static D3 Helm(double behind, double aside = 0) => new(aside, EyeY, -behind);

    static D3 Sign(double bearing, double range, double height = 0) => new(Math.Sin(bearing / ArmSight.Deg) * range, height, Bow.z + Math.Cos(bearing / ArmSight.Deg) * range);

    static string F(double v, int places = 1) => double.IsInfinity(v) ? "never" : v.ToString("F" + places, CultureInfo.InvariantCulture);

    static void Say(string line)
    {
        text.AppendLine(line);
        Console.WriteLine(line);
    }

    public static void Main(string[] args)
    {
        string dir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(dir);
        Say("Experiment #1161, the pointing arm. Units: metres and degrees.");
        Say($"Pointer at the bow, eyes {F(EyeY, 2)} m over the sea; the helm's eyes as high, 5, 10 or 15 m astern; the sign on the sea (height 0) at the range from the pointer's eyes.");
        Say($"Arm: FreeHands.Hand(Ahead) from a shoulder (+-0.2, -0.24, -0.04) off the eyes in the body's turn (Sailor.Shoulder), reach {F(FreeHands.Reach * ArmSight.ArmShare, 3)} m; the body turned to the look's yaw (standing).");
        Say("Columns: arm = the arm's way against the way from the shoulder to the sign (left/right, + is to starboard); rise = the arm's line above the line to the sign; sea = where the arm's line meets the sea, metres out;");
        Say("steer = the arm's way against the helm's own bearing to the sign (what the helm would steer by if they took the arm's way);");
        Say("look = how far the helm's eye lands from the sign looking at the arm's line at the sign's range; offline = how far the sign lies off the arm's line as the helm sees it (the line drawn on in their view);");
        Say($"seen = how long the arm looks from the wheel; slop = how far off the line the sign would read if the helm judged the arm's slant on screen {F(ArmSight.OrientationSlop, 0)} degrees wrong; glance = offline within {F(ArmSight.Glance, 0)} (yes), {F(ArmSight.Edge, 0)} (edge) or not.");
        Say("");
        RoundOne();
        RoundTwo();
        RoundThree();
        RoundFour();
        RoundFive();
        File.WriteAllText(Path.Combine(dir, "measure.txt"), text.ToString().Replace("\r", ""));
        Plan(Path.Combine(dir, "plan-30deg-500m.png"), 30, 500, 10);
        HelmView(Path.Combine(dir, "helm-view-30deg-500m.png"), 30, 500, 10);
        HelmView(Path.Combine(dir, "helm-view-90deg-500m.png"), 90, 500, 10);
        HelmView(Path.Combine(dir, "helm-view-0deg-500m.png"), 0, 500, 10);
        HelmView(Path.Combine(dir, "helm-view-30deg-100m-15m.png"), 30, 100, 15);
    }

    static void Header() => Say("  bearing range wheel side | arm    rise   sea     | steer  look   offline seen  slop | glance");

    static void Row(double bearing, double range, double behind, int side, ArmKind kind, double aside = 0, double height = 0)
    {
        var p = ArmSight.Point(Bow, Sign(bearing, range, height), side, kind);
        var r = ArmSight.Read(p, Helm(behind, aside));
        Say($"  {F(bearing, 0),7} {F(range, 0),5} {F(behind, 0),5} {(side == 0 ? "left " : "right")} | {F(r.armOff, 2),6} {F(r.rise, 2),6} {F(r.seaAt, 0),7} | {F(r.steer, 2),6} {F(r.lookAt, 2),6} {F(r.offLine, 2),7} {F(r.armSeen, 1),5} {F(r.slop, 2),5} | {r.Glance}");
    }

    static void Table(ArmKind kind, IEnumerable<int> sides)
    {
        Header();
        foreach (var bearing in Bearings)
            foreach (var range in Ranges)
                foreach (var behind in Behind)
                    foreach (var side in sides)
                        Row(bearing, range, behind, side, kind);
    }

    static void RoundOne()
    {
        Say("Round 1: the arm as built (FreeHands.Hand, Ahead), each arm, signs dead ahead, 30 degrees to starboard and abeam.");
        Table(ArmKind.AsBuilt, new[] { 1, 0 });
        Say("");
    }

    static void RoundTwo()
    {
        Say("Round 2: the arm aimed, the shoulder-to-hand line through the looked-at point (yaw and pitch both), the starboard arm.");
        Table(ArmKind.Aimed, new[] { 1 });
        Say("");
    }

    static void RoundThree()
    {
        Say("Round 3: which half of the aim matters. Yaw-aimed = turned to the sign but kept the built rise (0.05 in 1); along-look = parallel to the look from the shoulder (no range needed). Wheel 10 m astern, starboard arm.");
        foreach (var kind in new[] { ArmKind.YawAimed, ArmKind.AlongLook })
        {
            Say($" {kind}:");
            Header();
            foreach (var bearing in Bearings)
                foreach (var range in Ranges)
                    Row(bearing, range, 10, 1, kind);
        }
        Say("");
    }

    static void RoundFour()
    {
        Say("Round 4: other places and things. The wheel 2 m off the middle to port; a sail's top 8 m up; 30 degrees, wheel 10 m astern, starboard arm.");
        Header();
        foreach (var kind in Kinds)
        {
            Say($" {kind}, wheel 2 m to port:");
            foreach (var range in Ranges) Row(30, range, 10, 1, kind, -2);
            Say($" {kind}, a sail's top 8 m up:");
            foreach (var range in Ranges) Row(30, range, 10, 1, kind, 0, 8);
        }
        Say("");
    }

    static void RoundFive()
    {
        Say("Round 5: the summary, the worst over the three bearings and three wheels for each range (starboard arm; the left arm across the body as built in brackets).");
        Say("  kind        range | worst arm  worst steer  worst offline  first glance (of 9)");
        foreach (var kind in Kinds)
            foreach (var range in Ranges)
            {
                double arm = 0, steer = 0, off = 0, offLeft = 0;
                int glances = 0;
                foreach (var bearing in Bearings)
                    foreach (var behind in Behind)
                    {
                        var r = ArmSight.Read(ArmSight.Point(Bow, Sign(bearing, range), 1, kind), Helm(behind));
                        arm = Math.Max(arm, Math.Abs(r.armOff));
                        steer = Math.Max(steer, Math.Abs(r.steer));
                        off = Math.Max(off, r.offLine);
                        if (r.offLine <= ArmSight.Glance) glances++;
                        if (kind == ArmKind.AsBuilt) offLeft = Math.Max(offLeft, ArmSight.Read(ArmSight.Point(Bow, Sign(bearing, range), 0, kind), Helm(behind)).offLine);
                    }
                string left = kind == ArmKind.AsBuilt ? $" ({F(offLeft, 1)})" : "";
                Say($"  {kind,-10} {F(range, 0),6} | {F(arm, 2),8}  {F(steer, 2),10}  {F(off, 2) + left,13}  {glances}");
            }
    }

    sealed class Camera
    {
        public D3 at, forward, right, up;
        public double scale;
        public int x0, y0, w, h;

        public Camera(D3 at, double yaw, double pitch, double fov, int x0, int y0, int w, int h)
        {
            this.at = at;
            double cy = Math.Cos(yaw / ArmSight.Deg), sy = Math.Sin(yaw / ArmSight.Deg), cp = Math.Cos(pitch / ArmSight.Deg), sp = Math.Sin(pitch / ArmSight.Deg);
            forward = new D3(sy * cp, sp, cy * cp);
            right = new D3(cy, 0, -sy);
            up = new D3(-sp * sy, cp, -sp * cy);
            scale = w * 0.5 / Math.Tan(fov * 0.5 / ArmSight.Deg);
            this.x0 = x0;
            this.y0 = y0;
            this.w = w;
            this.h = h;
        }

        public bool Project(D3 p, out double sx, out double sy, out double depth)
        {
            var c = p - at;
            depth = D3.Dot(c, forward);
            sx = sy = 0;
            if (depth < 0.05) return false;
            sx = x0 + w * 0.5 + D3.Dot(c, right) / depth * scale;
            sy = y0 + h * 0.5 - D3.Dot(c, up) / depth * scale;
            return true;
        }

        public D3 Ray(int px, int py) => forward + right * ((px - x0 - w * 0.5) / scale) + up * (-(py - y0 - h * 0.5) / scale);
    }

    static void Segment(Png png, Camera cam, D3 a, D3 b, double width, byte r, byte g, byte bl, double dash = 0)
    {
        if (cam.Project(a, out var ax, out var ay, out _) && cam.Project(b, out var bx, out var by, out _))
            ClipLine(png, cam, ax, ay, bx, by, width, r, g, bl, dash);
    }

    static void ClipLine(Png png, Camera cam, double ax, double ay, double bx, double by, double width, byte r, byte g, byte b, double dash)
    {
        double t0 = 0, t1 = 1, dx = bx - ax, dy = by - ay;
        double[] p = { -dx, dx, -dy, dy }, q = { ax - cam.x0, cam.x0 + cam.w - 1 - ax, ay - cam.y0, cam.y0 + cam.h - 1 - ay };
        for (int i = 0; i < 4; i++)
        {
            if (p[i] == 0) { if (q[i] < 0) return; continue; }
            double t = q[i] / p[i];
            if (p[i] < 0) t0 = Math.Max(t0, t); else t1 = Math.Min(t1, t);
        }
        if (t0 > t1) return;
        Draw.Line(png, ax + dx * t0, ay + dy * t0, ax + dx * t1, ay + dy * t1, width, r, g, b, dash);
    }

    static void Panel(Png png, int x0, int y0, int w, int h, double bearing, double range, double behind, int side, ArmKind kind)
    {
        var helm = Helm(behind);
        var sign = Sign(bearing, range);
        var p = ArmSight.Point(Bow, sign, side, kind);
        var reading = ArmSight.Read(p, helm);
        double toPointer = (Bow - helm).Bearing, toSign = (sign - helm).Bearing;
        double spread = Math.Abs(ArmSight.Wrap(toSign - toPointer));
        var cam = new Camera(helm, toPointer + ArmSight.Wrap(toSign - toPointer) * 0.5, -4, Math.Min(130, Math.Max(50, spread + 30)), x0, y0, w, h);
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
            {
                var ray = cam.Ray(x, y);
                if (ray.y < 0)
                {
                    double far = Math.Min(1, (helm.y / -ray.y * ray.Flat) / 3000);
                    png.Set(x, y, (byte)(30 + 60 * far), (byte)(70 + 70 * far), (byte)(110 + 60 * far));
                }
                else png.Set(x, y, 190, 210, 228);
            }
        double deck = DeckOverSea, beam = 2.2;
        var corners = new[] { new D3(0, deck, 2.5), new D3(beam, deck, 0.5), new D3(beam, deck, -behind - 4), new D3(-beam, deck, -behind - 4), new D3(-beam, deck, 0.5) };
        for (int i = 0; i < corners.Length; i++) Segment(png, cam, corners[i], corners[(i + 1) % corners.Length], 2, 110, 80, 50);
        var mast = new D3(0, deck, -behind * 0.45);
        Segment(png, cam, mast, mast + new D3(0, 9, 0), 3, 90, 65, 40);
        var prev = p.hand;
        bool first = true;
        for (int i = 1; i <= 400; i++)
        {
            double along = 0.6 * Math.Pow(6000 / 0.6, i / 400.0);
            var next = p.shoulder + p.Way * along;
            if (!first || along > 0.7) Segment(png, cam, prev, next, 2, 250, 220, 60, 8);
            prev = next;
            first = false;
        }
        double radius = 0;
        if (cam.Project(sign, out var bx, out var by, out var bd))
        {
            radius = Math.Max(3, 0.6 / bd * cam.scale);
            Draw.Ring(png, bx, by, Math.Tan(ArmSight.Glance / ArmSight.Deg) * cam.scale, 255, 255, 255);
            Draw.Dot(png, bx, by, radius, 230, 40, 30);
        }
        var feet = new D3(p.eye.x, deck, p.eye.z);
        var neck = p.eye + new D3(0, -0.24, 0);
        var hips = p.eye + new D3(0, -0.85, 0);
        var other = ArmSight.Point(Bow, sign, 1 - side, kind).shoulder;
        Segment(png, cam, neck, hips, 4, 40, 40, 50);
        Segment(png, cam, hips, feet, 4, 40, 40, 50);
        Segment(png, cam, p.shoulder, other, 4, 40, 40, 50);
        Segment(png, cam, other, other + new D3(0, -0.55, 0), 3, 40, 40, 50);
        Segment(png, cam, p.shoulder, p.hand, 5, 200, 30, 160);
        if (cam.Project(p.eye, out var hx, out var hy, out var hd)) Draw.Dot(png, hx, hy, Math.Max(2, 0.12 / hd * cam.scale), 40, 40, 50);
        string name = kind == ArmKind.AsBuilt ? $"AS BUILT {(side == 0 ? "LEFT" : "RIGHT")} ARM" : "AIMED ARM";
        Draw.Fill(png, x0, y0, x0 + w, y0 + 52, 20, 24, 32);
        Font.Write(png, x0 + 8, y0 + 6, name, 2, 255, 255, 255);
        Font.Write(png, x0 + 8, y0 + 20, $"BUOY {F(reading.offLine, 1)} DEG OFF THE LINE  STEER ERROR {F(reading.steer, 1)} DEG", 2, 255, 230, 120);
        Font.Write(png, x0 + 8, y0 + 34, $"FIRST GLANCE: {reading.Glance.ToUpperInvariant()}  RING = {F(ArmSight.Glance, 0)} DEG  ARM SEEN {F(reading.armSeen, 1)} DEG", 2, 200, 220, 255);
    }

    static void HelmView(string path, double bearing, double range, double behind)
    {
        int w = 720, h = 460, head = 30;
        var png = new Png(w * 3, h + head);
        Draw.Fill(png, 0, 0, w * 3, head, 255, 255, 255);
        Font.Write(png, 8, 8, $"FROM THE WHEEL {F(behind, 0)} M ASTERN: A BUOY {F(range, 0)} M OFF - {F(bearing, 0)} DEG TO STARBOARD OF THE BOW - YELLOW = THE ARM LINE DRAWN ON", 2, 0, 0, 0);
        Panel(png, 0, head, w, h, bearing, range, behind, 1, ArmKind.AsBuilt);
        Panel(png, w, head, w, h, bearing, range, behind, 0, ArmKind.AsBuilt);
        Panel(png, 2 * w, head, w, h, bearing, range, behind, 1, ArmKind.Aimed);
        for (int y = 0; y < h + head; y++)
        {
            png.Set(w, y, 255, 255, 255);
            png.Set(2 * w, y, 255, 255, 255);
        }
        png.Save(path);
    }

    static void Plan(string path, double bearing, double range, double behind)
    {
        int size = 820;
        var png = new Png(size * 2, size + 30);
        Draw.Fill(png, 0, 0, size * 2, size + 30, 245, 247, 250);
        Font.Write(png, 8, 8, $"FROM ABOVE: A BUOY {F(range, 0)} M OFF AT {F(bearing, 0)} DEG - POINTER AT THE BOW - WHEEL {F(behind, 0)} M ASTERN - RED = AS BUILT RIGHT - ORANGE = AS BUILT LEFT - GREEN = AIMED", 2, 0, 0, 0);
        var sign = Sign(bearing, range);
        var arms = new[] { (1, ArmKind.AsBuilt, (byte)220, (byte)40, (byte)40), (0, ArmKind.AsBuilt, (byte)240, (byte)150, (byte)20), (1, ArmKind.Aimed, (byte)30, (byte)160, (byte)60) };
        for (int half = 0; half < 2; half++)
        {
            double span = half == 0 ? range * 1.25 : range * 0.3;
            double cx = half == 0 ? sign.x * 0.5 : sign.x, cz = half == 0 ? range * 0.5 : sign.z;
            double k = size / span;
            int ox = half * size;
            (double, double) At(D3 p) => (ox + size * 0.5 + (p.x - cx) * k, 30 + size * 0.5 - (p.z - cz) * k);
            for (int g = -10; g <= 10; g++)
            {
                double step = half == 0 ? 100 : 20;
                var (ax, ay) = At(new D3(Math.Round(cx / step) * step + g * step, 0, cz - span));
                var (bx, by) = At(new D3(Math.Round(cx / step) * step + g * step, 0, cz + span));
                ClipBox(png, ax, ay, bx, by, ox, size, 220, 225, 235);
                (ax, ay) = At(new D3(cx - span, 0, Math.Round(cz / step) * step + g * step));
                (bx, by) = At(new D3(cx + span, 0, Math.Round(cz / step) * step + g * step));
                ClipBox(png, ax, ay, bx, by, ox, size, 220, 225, 235);
            }
            var helm = Helm(behind);
            var (hx, hy) = At(helm);
            var (sx, sy) = At(sign);
            ClipBox(png, hx, hy, sx, sy, ox, size, 150, 150, 160, 6);
            foreach (var (side, kind, r, g, b) in arms)
            {
                var p = ArmSight.Point(Bow, sign, side, kind);
                var (ax, ay) = At(p.shoulder);
                var (bx, by) = At(p.shoulder + p.Way * (range * 1.6));
                ClipBox(png, ax, ay, bx, by, ox, size, r, g, b, 0, 3);
            }
            Draw.Dot(png, sx, sy, 6, 230, 40, 30);
            if (half == 0)
            {
                var (px, py) = At(Bow);
                Draw.Dot(png, px, py, 4, 20, 20, 30);
                Draw.Dot(png, hx, hy, 4, 60, 60, 200);
                Font.Write(png, ox + 8, size + 8, $"100 M GRID", 2, 80, 80, 90);
            }
            else Font.Write(png, ox + 8, size + 8, $"ROUND THE BUOY - 20 M GRID", 2, 80, 80, 90);
        }
        for (int y = 30; y < size + 30; y++) png.Set(size, y, 40, 40, 40);
        png.Save(path);
    }

    static void ClipBox(Png png, double ax, double ay, double bx, double by, int ox, int size, byte r, byte g, byte b, double dash = 0, double width = 1.5)
    {
        double t0 = 0, t1 = 1, dx = bx - ax, dy = by - ay;
        double[] p = { -dx, dx, -dy, dy }, q = { ax - ox, ox + size - 1 - ax, ay - 30, 30 + size - 1 - ay };
        for (int i = 0; i < 4; i++)
        {
            if (p[i] == 0) { if (q[i] < 0) return; continue; }
            double t = q[i] / p[i];
            if (p[i] < 0) t0 = Math.Max(t0, t); else t1 = Math.Min(t1, t);
        }
        if (t0 > t1) return;
        Draw.Line(png, ax + dx * t0, ay + dy * t0, ax + dx * t1, ay + dy * t1, width, r, g, b, dash);
    }
}
