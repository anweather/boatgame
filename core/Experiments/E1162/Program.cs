// Experiment #1162, the outside half: could the helm at the ship's wheel read a swimmer overboard tiring? The cues' size on the screen at 60 to 150 m, the share of a swell's time the head is hidden behind the waves between, and the wash-up's clock (WashUp's numbers, quoted), written to the folder given.
using System;
using System.Globalization;
using System.IO;
using System.Text;

static class Program
{
    const float SignFrom = 45f, LostAfter = 90f, BoatWithin = 60f, Fov = 60f, ShipEyeOverOrigin = 3.82f;
    static readonly float[] Distances = { 60f, 100f, 150f };
    static readonly int[] Heights = { 720, 1080 };
    static readonly float[] Swells = { 0.5f, 1f, 1.5f };
    const float SwellLength = 120f;

    static readonly (string name, float fresh, float spent)[] Cues =
    {
        ("head over the water (m)", 0.25f, 0.10f),
        ("arm raised over the water (m)", 0f, FreeHands.Reach + 0.3f),
        ("a stroke's splash, across (m)", 0.6f, 0.3f),
    };

    static float Weariness(float adrift) => Math.Clamp((adrift - SignFrom) / (LostAfter - SignFrom), 0f, 1f);

    static float Pixels(float metres, float distance, int height) => metres * height / (2f * distance * MathF.Tan(Fov * 0.5f * MathF.PI / 180f));

    static float HiddenShare(float eye, float head, float distance, float amplitude, float length)
    {
        int hidden = 0, phases = 360;
        for (int p = 0; p < phases; p++)
        {
            float phase = p * 2f * MathF.PI / phases;
            float Surface(float x) => amplitude * MathF.Sin(2f * MathF.PI * x / length + phase);
            float headTop = Surface(distance) + head;
            float eyeY = eye + Surface(0f) * 0.15f;
            bool blocked = false;
            for (float x = 1f; x < distance - 0.5f; x += 0.5f)
            {
                float line = eyeY + (headTop - eyeY) * x / distance;
                if (Surface(x) > line) { blocked = true; break; }
            }
            if (blocked) hidden++;
        }
        return (float)hidden / phases;
    }

    static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(folder);
        var inv = CultureInfo.InvariantCulture;
        var o = new StringBuilder();
        float eye = ShipEyeOverOrigin;
        o.AppendLine(string.Format(inv, "The helm's eye: ShipPlan.HelmEye {0:0.00} m over the ship's origin (taken as the waterline); field of view {1} degrees (Settings.FovDefault, vertical)", (ShipPlan.Helm + UnityEngine.Vector3.up * ShipPlan.Eye).y, Fov));
        o.AppendLine();
        o.AppendLine("The wash-up's clock (WashUp: SignFrom 45 s, LostAfter 90 s, a boat within 60 m stops it):");
        foreach (float t in new[] { 0f, 45f, 70f, 85f, 90f })
            o.AppendLine(string.Format(inv, "  {0,3:0} s adrift: weariness {1:0.00}", t, Weariness(t)));
        o.AppendLine();
        o.AppendLine("Each cue's size on the screen, fresh -> spent, in pixels (screen heights 720 and 1080):");
        foreach (var c in Cues)
        {
            o.Append("  ").Append(c.name).AppendLine(string.Format(inv, ", {0:0.00} -> {1:0.00}:", c.fresh, c.spent));
            foreach (float d in Distances)
            {
                o.Append(string.Format(inv, "    at {0,3:0} m:", d));
                foreach (int h in Heights) o.Append(string.Format(inv, "  {0,4}p {1,5:0.0} -> {2,5:0.0} px", h, Pixels(c.fresh, d, h), Pixels(c.spent, d, h)));
                o.AppendLine();
            }
        }
        o.AppendLine();
        o.AppendLine(string.Format(inv, "The share of a swell's time the head (fresh 0.25 m over the water, spent 0.10 m) is hidden behind the waves between, the swell {0:0} m long along the line of sight:", SwellLength));
        foreach (float a in Swells)
            foreach (float d in Distances)
                o.AppendLine(string.Format(inv, "  swell {0:0.0} m high, {1,3:0} m off: fresh {2,4:0}%, spent {3,4:0}%; the raised arm {4,4:0}%", 2f * a, d, 100f * HiddenShare(eye, 0.25f, d, a, SwellLength), 100f * HiddenShare(eye, 0.10f, d, a, SwellLength), 100f * HiddenShare(eye, FreeHands.Reach + 0.3f, d, a, SwellLength)));
        File.WriteAllText(Path.Combine(folder, "measure.txt"), o.ToString());
        Console.Write(o.ToString());
        return 0;
    }
}
