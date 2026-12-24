using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The moments of the third note stood still for the deep bench (brief 390), at the page's own eyes (tools/third-note/see.mjs): the game's own rules (ThirdKeeping, ThirdHum, ThirdSung) are played up to each with somebody who looks as high as the note asks, and the people, the light on their skin, the net and the door are where the game would have them. One's own body and a friend's are the reef's stand-ins for the game's players.
public sealed class ThirdPictured
{
    public struct Moment
    {
        public string name;
        public Vector3 eye, at;
        public (float seconds, float ratio)[] does;
        public float net, hour, town;
        public Vector3? friend;
        public bool self;
    }

    const float Dt = 1f / 30f;
    const double Clock = 5000.0;

    static readonly Vector3 childEye = new(-15.4f, -16.9f, 9.6f), childAt = new(-16.55f, -17.05f, 8.52f), netEye = new(-25.2f, -18.6f, 10.6f), netAt = new(-27f, -19.6f, 8.6f), doorEye = new(-15f, -24f, 10.2f), doorAt = new(-13f, -24.7f, 8.3f);

    static Moment M(string name, Vector3 eye, Vector3 at, params (float, float)[] does) => new() { name = "third-" + name, eye = eye, at = at, does = does, hour = 11.4f };

    static Moment With(Moment m, float net = 0f, float hour = 11.4f, float town = -1f, Vector3? friend = null, bool self = false)
    {
        (m.net, m.hour, m.town, m.friend, m.self) = (net, hour, town, friend, self);
        return m;
    }

    public static readonly Moment[] All =
    {
        With(M("1-the-child", childEye, childAt, (2f, 0f))),
        With(M("2-nearly", childEye, childAt, (1f, 0f), (1.1f, 1.535f))),
        With(M("3-it-laughs", childEye, childAt, (1f, 0f), (3.4f, 1.5f))),
        With(M("4-the-net-is-light", netEye, netAt, (1f, 0f), (0.9f, 2.5f)), net: 2.3f),
        With(M("5-before-the-door", doorEye, doorAt, (3f, 0f))),
        With(M("6-it-is-in", doorEye, doorAt, (1f, 0f), (7f, 2.5f))),
        With(M("7-only-there", new Vector3(-14.7f, -24.3f, 9.9f), new Vector3(-13f, -24.7f, 8.5f), (17f, 0f))),
        With(M("8-the-hour-of-the-lamps", new Vector3(-0.5f, -29.6f, -34f), new Vector3(9f, -30.6f, -39f), (0.5f, 0f), (3f, 2.5f)), hour: 18.7f, town: 36f),
        With(M("9-ones-own-hand", childEye, new Vector3(-15.9f, -18.4f, 9.1f), (0.5f, 0f), (1f, 1f)), self: true),
        With(M("a-the-childs-face", new Vector3(-16.05f, -16.92f, 9.12f), new Vector3(-16.55f, -17.02f, 8.52f), (1f, 0f), (1.1f, 1.535f))),
        With(M("b-the-haulers-hands", new Vector3(-26.4f, -18.75f, 9.15f), new Vector3(-27.1f, -19.1f, 8.5f), (0.7f, 0f), (0.9f, 2.5f)), net: 2.3f),
        With(M("c-the-hand-on-the-door", new Vector3(-13.95f, -24.15f, 8.9f), new Vector3(-13.1f, -24.4f, 8.05f), (3f, 0f))),
        With(M("10-a-friend", childEye, new Vector3(-16.5f, -17.1f, 10.4f), (1.5f, 0f)), friend: new Vector3(-16.4f, -16.9f, 10.9f)),
    };

    public static Moment? Of(string name)
    {
        int i = Array.FindIndex(All, m => m.name == name);
        return i < 0 ? null : All[i];
    }

    public static IEnumerable<DeepEyes.Eye> Eyes(string asked) => asked.Contains("third") ? asked == "third" ? All.Select(Eye) : DeepEyes.All.Concat(All.Select(Eye)) : DeepEyes.All;

    static DeepEyes.Eye Eye(Moment m) => new(m.name, m.eye, m.at);

    public readonly ThirdFolk folk;
    readonly DeepFolkKept people;
    readonly ThirdKeeping kept;
    readonly Moment m;
    readonly Vector3 eye, look;

    public ThirdPictured(DeepFolkKept people, Moment m, Vector3 eye, Vector3 look)
    {
        (this.people, this.m, this.eye, this.look) = (people, m, eye, look);
        kept = new ThirdKeeping(Clock, 1, false) { net = m.net };
        folk = new ThirdFolk(people, kept);
        folk.sung.up = m.net;
    }

    public void Plays(Action<float, float> goes)
    {
        var hum = new ThirdHum();
        var crew = new List<ThirdOne>();
        float t = 0f, whole = m.does.Sum(d => d.seconds);
        foreach (var (seconds, ratio) in m.does)
            for (float s = 0f; s < seconds; s += Dt)
            {
                t += Dt;
                hum.Step(Dt, Clock + t, ratio > 0f, 1, true, true, ratio > 0f ? ThirdNote.LookFor(ratio) : 0f, r => kept.Drawn(0, r));
                crew.Clear();
                crew.Add(new ThirdOne { who = 0, at = eye, ratio = hum.ratio, loud = hum.loud, since = hum.since });
                if (m.friend is { } f) crew.Add(new ThirdOne { who = 1, at = f, ratio = 1f, loud = 1f, since = Clock });
                kept.Step(Dt, Clock + t, 1, false, m.town < 0f ? null : m.town + t, true, crew);
                goes(12f - whole + t, Dt);
            }
        Console.Error.WriteLine($"{m.name}: {string.Join(", ", folk.three.Take(3).Select((p, i) => $"{kept.State(i)} lit {folk.sung.lit[i]:0.00} beats {p.beats.y:0.00}"))}, the net {folk.sung.up:0.0}, the town {folk.sung.takes:0.00}");
    }

    public IEnumerable<DeepPerson> Bodies()
    {
        if (m.self) yield return Body(eye - Vector3.ProjectOnPlane(look, Vector3.up).normalized * 0.17f, Mathf.Atan2(look.x, look.z));
        if (m.friend is { } f) yield return Body(f, Mathf.Atan2(eye.x - f.x, eye.z - f.z));
    }

    public static bool Own(DeepPerson p) => p.far < 0.6f && p.number > 0 && p.bare && p.keeps;

    DeepPerson Body(Vector3 at, float yaw)
    {
        var p = people.cast.third[ThirdKeeping.Three];
        p.Begins();
        p.now = new DeepLying { at = at - Vector3.up * 1.63f, yaw = yaw };
        p.far = Vector3.Distance(at, eye);
        p.bare = p.keeps = true;
        return p;
    }
}
