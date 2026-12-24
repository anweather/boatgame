using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// A walk through a place heard by two ears with no Unity (PlacesByEar): every sixtieth of a second the ears move, three rays are cast and each sound is asked what it is to each ear, by the game's own sums (EarWants, EarPath, RoomEcho, SurfLine, Groves, RainOn), or as the game does with -ears off (Unity's plain pan, one point of surf, one rain, the hut's dulling), and written as a stereo 16-bit WAV at 44100.
public sealed class EarMix
{
    public const int Rate = 44100, Frame = Rate / 60;
    public const float Sea = 0.7f;

    public delegate (Vector3 ear, float facing) Walk(float t);

    public sealed class Shot
    {
        public float at, volume, pitch = 1f, near = 2f, far = 120f;
        public float[] clip;
        public Func<float, Vector3> where;
        public string group = "";
    }

    sealed class Read
    {
        public float[] clip;
        public double at;
        public bool loops;
        public readonly EarPath path;
        public readonly float[] mono = new float[Frame];
        public float left, right, low, high, pole = 1f;

        public Read(float[] clip, bool loops, bool speakers, double start = 0.0)
        {
            this.clip = clip;
            this.loops = loops;
            at = start;
            path = new EarPath(Rate, speakers);
        }

        public bool Next(float pitch)
        {
            double step = pitch * Noise.Rate / (double)Rate;
            for (int i = 0; i < Frame; i++)
            {
                if (at >= clip.Length)
                {
                    if (!loops)
                    {
                        mono[i] = 0f;
                        continue;
                    }
                    at -= clip.Length;
                }
                int k = (int)at;
                float f = (float)(at - k), next = k + 1 < clip.Length ? clip[k + 1] : loops ? clip[0] : 0f;
                mono[i] = clip[k] + (next - clip[k]) * f;
                at += step;
            }
            return loops || at < clip.Length;
        }
    }

    readonly EarScene scene;
    readonly PlaceClips clips;
    readonly bool ears, speakers;
    readonly float seconds;
    public readonly List<Shot> shots = new();
    public readonly List<(Vector3 at, float[] clip, float level, float near, float far)> loops = new();
    public readonly List<string> told = new();
    public float wind = 6f, gusty = 0.25f, waves = 0.8f, strength = 1.8f;
    public Func<float, float> rain = _ => 0f;
    public bool surfs = true;
    public float[] outs;
    public float[] Fire => clips.Fire;

    public EarMix(EarScene scene, PlaceClips clips, bool ears, bool speakers, float seconds)
    {
        this.scene = scene;
        this.clips = clips;
        this.ears = ears;
        this.speakers = speakers;
        this.seconds = seconds;
    }

    public EarMix Go(Walk walk)
    {
        int frames = (int)(seconds * 60f);
        outs = new float[frames * Frame * 2];
        var block = new float[Frame * 2];
        var send = new float[Frame];
        var room = new RoomEcho(Rate);
        RoomMade played = null;
        var gusts = new WindGusts();
        var drift = WindGusts.Drift(1);
        var windFrom = -drift.normalized;
        var hits = new EarHit[EarRays.Count];
        var place = EarPlace.Outdoors;
        var line = new SurfLine();
        var rainOn = new RainOn();
        var held = new Groves.Heard[Groves.Most];
        var stands = new Read[Groves.Most];
        var stoodAt = new Groves.Stand[Groves.Most];
        var bedWind = new Read(clips.Wind, true, speakers);
        var bedSea = new Read(clips.Sea, true, speakers, 30000);
        var bedLight = new Read(clips.RainLight, true, speakers);
        var bedHeavy = new Read(clips.RainHeavy, true, speakers);
        var surf = new Read[SurfLine.Parts];
        for (int i = 0; i < surf.Length; i++) surf[i] = new Read(clips.Surf, true, speakers, clips.Surf.Length * (double)i / surf.Length);
        var rains = new Read[RainOn.Count];
        for (int i = 0; i < rains.Length && ears; i++) rains[i] = new Read(clips.Rain((RainOn.On)i), true, speakers, 4000 * i);
        var fixedLoops = loops.ConvertAll(l => new Read(l.clip, true, speakers));
        var playing = new List<(Read read, Shot shot, EchoHeardBack? echo)>();
        var waiting = new List<Shot>(shots);
        waiting.Sort((a, b) => a.at.CompareTo(b.at));
        var later = new List<(float at, Shot shot, EchoHeardBack echo)>();
        float sheltered = 0f, breaking = SeaRecipes.Breaking(strength), leafy = 0f, lee = 0f, sea = 1f, over = 0f;
        var surfAt = Vector2.zero;
        bool surfFound = false;
        double from = 1000.0;
        const float dt = 1f / 60f;
        float level = SurfHeard.Far(waves);
        for (int f = 0; f < frames; f++)
        {
            float t = f * dt;
            var (ear, facing) = walk(t);
            var flat = new Vector2(ear.x, ear.z);
            var ahead = new Vector2(Mathf.Sin(facing * Mathf.Deg2Rad), Mathf.Cos(facing * Mathf.Deg2Rad));
            Array.Clear(block, 0, block.Length);
            Array.Clear(send, 0, send.Length);
            gusts.Set(1, from + t);
            float gust = gusts.At(SeaRecipes.GustHeardAt(ear, drift), gusty), air = wind * gust;
            if (ears)
            {
                for (int k = 0; k < (f == 0 ? EarRays.Count : EarRays.AFrame); k++)
                {
                    int i = EarRays.Next(f * EarRays.AFrame + k);
                    hits[i] = EarRays.Leafed(i, scene.Ray(ear, EarRays.Ways[i], EarRays.Reach), leafy);
                }
                if (f % 30 == 0)
                {
                    lee = LandRound.Lee(LandRound.Horizon(flat, ear.y, windFrom, scene.ground, 0f, out _, out _));
                    sea = 0f;
                    for (int b = 0; b < LandRound.Bearings; b++)
                    {
                        float a = b * Mathf.PI * 2f / LandRound.Bearings, horizon = LandRound.Horizon(flat, ear.y, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), scene.ground, 0f, out float shore, out _);
                        sea = Mathf.Max(sea, LandRound.SeaOver(horizon, shore));
                    }
                    over = LandRound.Over(flat, ear.y, scene.ground, 0f);
                    leafy = scene.groves.Leafy(flat);
                    scene.groves.Choose(flat, held);
                }
                var now = EarPlace.Of(hits, windFrom, leafy, lee, over, sea);
                place = EarPlace.Eased(place, now, f == 0 ? 1f : EarPlace.Share(dt));
                if (f % 18 == 0)
                {
                    var made = RoomMade.Of(hits).Turned(ahead);
                    if (!made.Like(played))
                    {
                        room.Now(made);
                        played = made;
                    }
                }
                if (f % 60 == 0) told.Add($"{t:0} s: open {place.open:0.00} roofed {place.roofed:0.00} inside {place.inside:0.00} door {place.throughDoor:0.00} walls {place.throughWalls:0.00} at {place.throughWallsHz:0} Hz, wind {place.wind:0.00} sea {place.sea:0.00} high {over:0}, room {played.taps} echoes, dies {(played.tail > 0f ? played.dies : 0f):0.00} s at {played.tail:0.00}, across {played.across:0} m");
            }
            else sheltered = Mathf.Lerp(sheltered, scene.hut(ear) ? 1f : 0f, 1f - Mathf.Exp(-dt / 0.4f));

            float deep = -scene.ground(flat), ashore = SeaRecipes.Ashore(deep), falling = rain(t);
            float windLoud = Mathf.Clamp01(ears ? place.WindHeard(air) : SeaRecipes.WindLoud(air)) * Sea, washLoud = SeaRecipes.WashLoud(waves, breaking, ears ? place.SeaHeard * EarWants.SeaShare : ashore) * SeaRecipes.GustShare(gust) * Sea;
            bedWind.Next(RecordedParts.Pitch(SeaRecipes.WindPitch(ears ? air * Mathf.Lerp(place.wind, 1f, place.inside) : air)));
            bedSea.Next(RecordedParts.Pitch(SeaRecipes.WashPitch(breaking)));
            float light = SeaRecipes.RainLightLoud(falling) * Sea, heavy = SeaRecipes.RainHeavyLoud(falling) * Sea;
            if (falling > 0f)
            {
                bedLight.Next(1f);
                bedHeavy.Next(1f);
            }
            if (ears)
            {
                Heard(bedWind, Times(EarWants.Of(AllRound.Wind, place, ahead, air), windLoud));
                Heard(bedSea, Times(EarWants.Of(AllRound.Sea, place, ahead, air), washLoud));
                Heard(bedLight, Times(EarWants.Of(AllRound.Rain, place, ahead, air), light));
                Heard(bedHeavy, Times(EarWants.Of(AllRound.Rain, place, ahead, air), heavy));
                rainOn.Hear(hits, place, falling, dt);
                for (int k = 0; k < RainOn.Count; k++)
                {
                    if (rainOn.loud[k] <= 0f && rains[k].left <= 0f) continue;
                    rains[k].Next(RainOn.PitchOf((RainOn.On)k));
                    rains[k].left = rainOn.loud[k];
                    Heard(rains[k], EarWants.OnThings(rainOn.from[k], ahead, rainOn.loud[k], RainOn.Around, RainOn.HzOf((RainOn.On)k)));
                }
            }
            else
            {
                float shelter = Muffle.Gain(sheltered), pole = sheltered > 0.01f ? Muffle.Pole(Muffle.Cutoff(sheltered), Rate) : 1f;
                Plain(bedWind, windLoud * shelter, 0f, pole);
                Plain(bedSea, washLoud, 0f, 1f);
                Plain(bedLight, light * shelter, 0f, pole);
                if (SeaRecipes.TwoRains) Plain(bedHeavy, heavy * shelter, 0f, pole);
            }

            if (surfs && ears)
            {
                if (f % 6 == 0 || f == 0)
                    for (int k = 0; k < (f == 0 ? SurfLine.Parts : 1); k++) line.Look(flat, SurfHeard.Reach(waves), scene.breaks);
                line.Move(flat, level, f == 0 ? 1f : dt);
                for (int i = 0; i < SurfLine.Parts; i++)
                {
                    surf[i].Next(RecordedParts.Pitch(SurfHeard.Pitch(waves)));
                    var at = new Vector3(line.points[i].at.x, 0.5f, line.points[i].at.y);
                    float share = line.points[i].share * WorldRecipes.SurfLevel * SurfHeard.Steady;
                    if (share <= 0f && surf[i].left <= 0f) continue;
                    surf[i].left = share;
                    Heard(surf[i], EarWants.Placed(place, ear, ahead, at, share, Farness.Longer(ear, at, scene.ground), scene.Walled(ear, at)));
                }
            }
            else if (surfs)
            {
                if (f % 30 == 0) surfFound = SurfHeard.Nearest(flat, level, scene.breaks, out surfAt);
                float behind = (float)(t / 9.0 % 1.0) - 0.3f;
                surf[0].Next(RecordedParts.Pitch(SurfHeard.Pitch(waves)));
                var to = new Vector3(surfAt.x, 0.5f, surfAt.y) - ear;
                Plain(surf[0], surfFound ? Farness.Fall(SurfHeard.Near, level, to.magnitude, SurfHeard.Steep) * SurfHeard.Heard(SurfHeard.Crash(behind), NewSounds.Recorded) : 0f, EarWants.Turned(to, ahead).x, 1f);
            }

            if (ears)
            {
                Groves.Blow(held, p => wind * gusts.At(new Vector3(p.x, 0f, p.y), gusty), f == 0 ? 1f : dt);
                for (int i = 0; i < held.Length; i++)
                {
                    if (held[i].stand != stoodAt[i])
                    {
                        stoodAt[i] = held[i].stand;
                        stands[i] = held[i].stand == null ? null : new Read(clips.Grove(held[i].stand.kind), true, speakers, 60000 * i);
                    }
                    if (stands[i] == null) continue;
                    var at = new Vector3(held[i].stand.at.x, scene.ground(held[i].stand.at) + Groves.High, held[i].stand.at.y);
                    stands[i].Next(Groves.Pitch(held[i].worked));
                    Heard(stands[i], EarWants.Placed(place, ear, ahead, at, Groves.Level * held[i].worked * Groves.Fall((at - ear).magnitude), Farness.Longer(ear, at, scene.ground), scene.Walled(ear, at)));
                }
            }

            for (int i = 0; i < loops.Count; i++)
            {
                fixedLoops[i].Next(1f);
                One(fixedLoops[i], loops[i].at, loops[i].level, loops[i].near, loops[i].far, null);
            }
            while (waiting.Count > 0 && waiting[0].at <= t)
            {
                var s = waiting[0];
                waiting.RemoveAt(0);
                playing.Add((new Read(s.clip, false, speakers), s, null));
                if (!ears || s.where == null || !EchoBack.Answers(s.group)) continue;
                var source = s.where(t);
                foreach (var e in EchoBack.Of(source, ear, (p, way) => Face(p, way)))
                {
                    later.Add((t + e.late, s, e));
                    told.Add($"{t:0.0} s: {s.group} comes back after {e.late:0.00} s from {e.far:0} m, {20f * Mathf.Log10(EchoBack.Loud(e, s.volume) / s.volume):0} dB, {e.hz:0} Hz");
                }
            }
            for (int i = later.Count - 1; i >= 0; i--)
                if (later[i].at <= t)
                {
                    playing.Add((new Read(later[i].shot.clip, false, speakers), later[i].shot, later[i].echo));
                    later.RemoveAt(i);
                }
            for (int i = playing.Count - 1; i >= 0; i--)
            {
                var (read, shot, echo) = playing[i];
                bool goes = read.Next(shot.pitch);
                if (echo is { } e)
                {
                    Heard(read, Times(EarWants.Echo(e, ear, ahead), EchoBack.Loud(e, shot.volume)));
                }
                else One(read, shot.where?.Invoke(t), shot.volume, shot.near, shot.far, shot);
                if (!goes) playing.RemoveAt(i);
            }
            if (ears) room.Run(send, Frame, block, 2);
            for (int i = 0; i < block.Length; i++) outs[f * Frame * 2 + i] = block[i] * Master;

            void Heard(Read read, EarWant want) => read.path.Add(read.mono, Frame, block, 2, want, send);

            void One(Read read, Vector3? at, float volume, float near, float far, Shot shot)
            {
                if (at is not { } p)
                {
                    if (ears) Heard(read, EarWants.Own(volume));
                    else Plain(read, volume, 0f, 1f);
                    return;
                }
                float fall = volume * Farness.Fall(near, far, (p - ear).magnitude);
                if (ears) Heard(read, EarWants.Placed(place, ear, ahead, p, fall, Farness.Longer(ear, p, scene.ground), scene.Walled(ear, p)));
                else Plain(read, fall, EarWants.Turned(p - ear, ahead).x, 1f);
            }

            void Plain(Read read, float gain, float across, float pole)
            {
                float l = gain * Mathf.Sqrt(0.5f - 0.5f * across), r = gain * Mathf.Sqrt(0.5f + 0.5f * across);
                for (int i = 0; i < Frame; i++)
                {
                    read.left += (l - read.left) * 0.005f;
                    read.right += (r - read.right) * 0.005f;
                    float x = read.mono[i];
                    read.low += (x - read.low) * pole;
                    read.high += (read.low - read.high) * pole;
                    if (pole < 1f) x = read.high;
                    block[2 * i] += x * read.left;
                    block[2 * i + 1] += x * read.right;
                }
            }
        }
        return this;
    }

    static EarWant Times(EarWant want, float loud)
    {
        want.point *= loud;
        want.wide *= loud;
        return want;
    }

    const float Master = 0.7f;

    EchoBack.Face Face(Vector3 from, Vector2 way)
    {
        var land = EchoBack.Look(from, way, scene.ground);
        var hit = scene.boxes.Count == 0 ? default : scene.Ray(from, new Vector3(way.x, 0.02f, way.y).normalized, EchoBack.Within);
        if (hit.stuff is not (Stuff.Stone or Stuff.Wood) || land.gives > 0f && land.far < hit.far) return land;
        return EchoBack.Wall(hit.stuff, hit.far, 6f, from + new Vector3(way.x, 0f, way.y) * hit.far);
    }

    public void Write(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using var w = new BinaryWriter(File.Create(path));
        int bytes = outs.Length * 2;
        w.Write(Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + bytes);
        w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);
        w.Write((short)2);
        w.Write(Rate);
        w.Write(Rate * 4);
        w.Write((short)4);
        w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data"));
        w.Write(bytes);
        foreach (float v in outs) w.Write((short)Math.Round(Math.Clamp(v, -1f, 1f) * 32767f));
    }
}
