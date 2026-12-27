// A swimmer carried by a current to the right, with no Unity (453): `current <out.png>` draws half a second, a second and two seconds of it under the water, the specks as streaks as long as they move across the eye in a quarter of a second, above as it was (the specks lay still in the world, so to whoever is carried they went the wrong way) and below as it is (CurrentFelt).
using System;
using System.Collections.Generic;
using UnityEngine;

public static class CurrentTool
{
    public const int Wide = 560, High = 315, Specks = 160;
    public const float Taken = 0.6f, Trail = 0.25f, Frame = 1f / 30f;

    public static int Run(string[] args)
    {
        var sheet = new Picture(Wide * 3 + 20, High * 2 + 10);
        foreach (bool now in new[] { false, true })
        {
            var random = new System.Random(453);
            float Next() => (float)random.NextDouble();
            var specks = new List<Vector3>();
            for (int i = 0; i < Specks; i++) specks.Add(new Vector3((Next() - 0.5f) * 16f, (Next() - 0.5f) * 8f, Next() * 8f + 1f));
            Vector3 eye = Vector3.zero, felt = Vector3.zero, carried = Vector3.right * Taken;
            int shown = 0;
            for (int f = 1; f <= 60; f++)
            {
                felt = CurrentFelt.Eased(felt, carried, true, Frame);
                eye += carried * Frame;
                var goes = now ? CurrentFelt.Speck(felt) : Vector3.zero;
                for (int i = 0; i < specks.Count; i++) specks[i] += goes * Frame;
                if (f is not (15 or 30 or 60)) continue;
                var level = Quaternion.Inverse(Quaternion.Euler(0f, 0f, now ? CurrentFelt.Tips(felt, 0f) : 0f));
                var k = new KitRaster(Wide, High, 2);
                k.Look(Vector3.zero, Vector3.forward, 60f);
                Vector3 Seen(Vector3 p) => level * (p - eye);
                k.Quad(new Vector3(-90f, -60f, 60f), new Vector3(-90f, 60f, 60f), new Vector3(90f, 60f, 60f), new Vector3(90f, -60f, 60f), new Color(0.05f, 0.3f, 0.42f), 1);
                k.Quad(Seen(eye + new Vector3(-40f, -1.6f, 1f)), Seen(eye + new Vector3(-40f, -1.6f, 40f)), Seen(eye + new Vector3(40f, -1.6f, 40f)), Seen(eye + new Vector3(40f, -1.6f, 1f)), new Color(0.35f, 0.5f, 0.45f), 1);
                foreach (var p in specks)
                {
                    var across = level * ((goes - carried) * Trail);
                    var at = Seen(p);
                    var thin = level * Vector3.up * 0.012f;
                    k.Quad(at - thin, at + thin, at + thin - across, at - thin - across, new Color(0.95f, 1f, 1f), 2);
                }
                k.Into(sheet, shown++ * (Wide + 10), now ? High + 10 : 0, 1, false);
            }
        }
        sheet.Save(args[1]);
        return 0;
    }
}
