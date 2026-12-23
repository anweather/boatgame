using System.Collections.Generic;
using UnityEngine;

// A boat meeting something hard, or sand (223, #1415, -ears): the blow by how fast the two come together and how heavy she is, in the stuff it meets (sand a hiss under a dull weight, rock a crack and a grind, a dock wood on wood, another hull the same and hollow), then the scrape for as long as she slides, louder and brighter the faster; a new blow only when the last has had its time or this one is harder.
public enum HullMeets { Sand, Rock, Dock, Hull }

public static class HullsHeard
{
    public const float Least = 0.12f, Again = 0.45f, ScrapeEach = 0.55f, ScrapesFrom = 0.25f, Plain = 1.2f;

    public static float Hard(float closing, float tonnes) => Mathf.Clamp(Mathf.Pow(Mathf.Max(closing, 0f) / Plain, 0.75f) * Mathf.Clamp(Mathf.Pow(Mathf.Max(tonnes, 0.1f), 0.12f), 0.8f, 1.5f), 0f, 1.8f);

    public static bool Strikes(float closing, float since, float lastHard, float tonnes) => closing > Least && (since > Again || Hard(closing, tonnes) > 1.5f * lastHard);

    public static float Reach(float hard) => 60f + 180f * Mathf.Clamp01(hard);

    public static void Struck(List<TouchLaid> into, HullMeets what, float closing, float tonnes, int count)
    {
        float hard = Hard(closing, tonnes), deep = Mathf.Clamp(Mathf.Pow(Mathf.Max(tonnes, 0.1f), -0.1f), 0.68f, 1.15f) * (1f + 0.05f * TouchMixer.Jig(count, 301)), open = 0.5f + 0.5f * Mathf.Clamp01(hard);
        void Add(TouchSet set, float at, float loud, float pitch, float cut, int salt) => into.Add(new TouchLaid(set, TouchMixer.Take(set, count + salt), at, loud * hard, pitch * deep, cut * open));
        Add(TouchSet.Thump, 0f, what == HullMeets.Sand ? 0.3f : what == HullMeets.Rock ? 0.6f : 1f, 0.8f, what == HullMeets.Sand ? 260f : 900f, 0);
        switch (what)
        {
            case HullMeets.Sand:
                Add(TouchSet.SandRub, 0f, 1f, 0.75f, 7000f, 1);
                Add(TouchSet.SandRub, 0.2f, 0.85f, 0.66f, 5500f, 2);
                Add(TouchSet.SandRub, 0.5f, 0.6f, 0.6f, 4000f, 3);
                Add(TouchSet.WadeKnee, 0.03f, 0.4f, 0.85f, 4000f, 4);
                break;
            case HullMeets.Rock:
                Add(TouchSet.Stone, 0f, 1f, 0.62f, 9000f, 1);
                Add(TouchSet.StoneRub, 0.05f, 0.7f, 0.65f, 8000f, 5);
                Add(TouchSet.Oak, 0.004f, 0.8f, 0.62f, 4000f, 2);
                Add(TouchSet.Oak, 0.09f + 0.04f * TouchMixer.Share(count, 303), 0.4f, 0.7f, 2600f, 3);
                Add(TouchSet.WoodRub, 0.06f, 0.45f, 0.7f, 4200f, 4);
                break;
            case HullMeets.Dock:
                Add(TouchSet.Oak, 0f, 0.8f, 0.6f, 3200f, 1);
                Add(TouchSet.Oak, 0.13f + 0.06f * TouchMixer.Share(count, 305), 0.3f, 0.66f, 2000f, 2);
                Add(TouchSet.Creak, 0.12f, 0.3f, 0.7f, 2500f, 3);
                break;
            case HullMeets.Hull:
                Add(TouchSet.Thump, 0.018f, 0.7f, 1.1f, 1000f, 1);
                Add(TouchSet.Oak, 0.002f, 0.75f, 0.68f, 3600f, 2);
                Add(TouchSet.WoodRub, 0.08f, 0.35f, 0.8f, 3000f, 3);
                break;
        }
    }

    public static void Slid(List<TouchLaid> into, HullMeets what, float speed, float tonnes, int count)
    {
        if (speed < ScrapesFrom) return;
        float loud = Mathf.Clamp(0.5f * Mathf.Pow(speed / Plain, 0.6f), 0f, 1f), pitch = Mathf.Clamp(0.62f + 0.12f * speed, 0.6f, 1.1f);
        var rub = what == HullMeets.Sand ? TouchSet.SandRub : TouchSet.WoodRub;
        into.Add(new TouchLaid(rub, TouchMixer.Take(rub, count), 0f, loud, pitch * (1f + 0.06f * TouchMixer.Jig(count, 307)), 1500f + 1600f * speed));
        if (what == HullMeets.Rock) into.Add(new TouchLaid(TouchSet.StoneRub, TouchMixer.Take(TouchSet.StoneRub, count), 0.05f, 0.7f * loud, 0.7f * pitch, 4500f));
    }
}
