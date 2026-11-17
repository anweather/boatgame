using System.Collections.Generic;
using UnityEngine;

// The sounds of what is done (B05): this machine's player's footsteps by the way walked, on sand, on boards (the dock, a deck) and in the shallows, a heavier one landing from a jump; going into the water and coming out of it, a swimming stroke by the way swum, and a low rumble under water; and from the boat nearest the ears, placed where each comes from, its sail flapping while it luffs and a thump as it fills, the line as the sail is hauled up or let down, the oars' dip and pull each stroke, the anchor's splash and its line running out; and the raft's logs and mast thudding on sand, knocking on each other and splashing in. Each a sound made from numbers (Sound/Noise).
public class DeedSound : MonoBehaviour
{
    public const float StepLevel = 0.24f, WaterLevel = 0.5f, StrokeLevel = 0.3f, UnderLevel = 0.3f, SailLevel = 0.45f, OarLevel = 0.4f, AnchorLevel = 0.55f, LogLevel = 0.6f;
    public const float ShallowsShare = 0.5f;
    public const float Stride = 0.75f, RunStride = 1f, SwimStroke = 1.1f;

    AudioClip[] sand, boards, shallows;
    AudioClip into, outOf, stroke, fill, dip, pull, plunge, thud, knock, splash;
    Voice under, flap, halyard, line;

    Vector3 stepFrom;
    Boat stepOn;
    float walked, swum;
    int steps;
    bool wasSwimming, wasInAir, wasAboard, known;

    Boat boat;
    bool wasLuffing;
    float setBefore, strokeBefore, outBefore, stoneBefore;
    float nextBoats;
    Boat[] boats = new Boat[0];

    readonly Dictionary<Loose, (Vector3 at, Vector3 speed, bool wet, float said)> parts = new();
    readonly List<Loose> gone = new();

    void OnEnable()
    {
        sand = Three("Step: sand", 301u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.35f;
            if (m.Unit() < 0.02f) m.b = m.White();
            m.b *= 0.9f;
            float shape = (1f - Noise.Decay(m.t, 0.004f)) * Noise.Decay(m.t - 0.01f, 0.05f) + 0.5f * Noise.Decay(m.t - 0.08f, 0.04f) * (m.t > 0.08f ? 1f : 0f);
            return (m.a * 0.6f + m.b) * shape;
        });
        boards = Three("Step: boards", 311u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.2f;
            float knock = Noise.Knock(m.t, 150f + 20f * m.e, 0.035f) + 0.5f * Noise.Knock(m.t, 410f, 0.015f);
            return knock + m.a * Noise.Decay(m.t, 0.01f);
        });
        shallows = Three("Step: shallows", 321u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.5f;
            m.b += (m.a - m.b) * 0.08f;
            float shape = (1f - Noise.Decay(m.t, 0.01f)) * Noise.Decay(m.t, 0.12f);
            if (m.Unit() < 0.004f * Noise.Decay(m.t, 0.15f)) m.c = 0.7f;
            m.c *= 0.995f;
            return (m.a - m.b) * shape + m.c * Mathf.Sin(m.t * 9000f);
        });
        into = Noise.Once("Into the water", 1.2f, 331u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.4f;
            m.b += (m.a - m.b) * 0.03f;
            float burst = (1f - Noise.Decay(m.t, 0.008f)) * Noise.Decay(m.t, 0.18f);
            if (m.Unit() < 0.003f * Noise.Decay(m.t - 0.1f, 0.4f)) { m.c = 0.6f; m.d = 400f + 900f * m.Unit(); m.e = 0f; }
            m.e += m.d / Noise.Rate;
            m.c *= 0.9975f;
            return m.a * burst + m.b * 4f * Noise.Decay(m.t, 0.3f) + m.c * Mathf.Sin(m.e * Mathf.PI * 2f);
        });
        outOf = Noise.Once("Out of the water", 1.4f, 341u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.3f;
            if (m.Unit() < 0.0012f) { m.c = 0.5f + 0.5f * m.Unit(); m.d = 1200f + 1800f * m.Unit(); m.e = 0f; }
            m.e += m.d / Noise.Rate;
            m.c *= 0.997f;
            return m.a * 0.5f * Noise.Decay(m.t, 0.25f) + m.c * Mathf.Sin(m.e * Mathf.PI * 2f);
        });
        stroke = Noise.Once("Stroke", 0.7f, 351u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.15f;
            m.b += (m.a - m.b) * 0.05f;
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 0.7f) * Mathf.PI);
            return (m.a - m.b) * swell * swell;
        });
        fill = Noise.Once("Sail: fill", 0.6f, 361u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.06f;
            m.b += (m.White() - m.b) * 0.4f;
            return m.a * 3f * (1f - Noise.Decay(m.t, 0.01f)) * Noise.Decay(m.t, 0.09f) + m.b * 0.3f * Noise.Decay(m.t, 0.2f);
        });
        dip = Noise.Once("Oar: dip", 0.35f, 371u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.3f;
            float plop = Mathf.Sin(m.t * Mathf.PI * 2f * (300f + 700f * Noise.Decay(m.t, 0.03f))) * Noise.Decay(m.t, 0.04f);
            return plop * 0.8f + m.a * Noise.Decay(m.t, 0.08f);
        });
        pull = Noise.Once("Oar: pull", 0.9f, 381u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.08f;
            m.b += (m.a - m.b) * 0.1f;
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 0.9f) * Mathf.PI);
            return (m.a - m.b) * 2f * swell * (0.7f + 0.3f * Mathf.Sin(m.t * 40f));
        });
        plunge = Noise.Once("Anchor: splash", 1.2f, 391u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.3f;
            m.b += (m.a - m.b) * 0.02f;
            float knock = Mathf.Sin(m.t * Mathf.PI * 2f * (160f + 300f * Noise.Decay(m.t, 0.05f))) * Noise.Decay(m.t, 0.08f);
            return knock + m.a * (1f - Noise.Decay(m.t, 0.005f)) * Noise.Decay(m.t, 0.2f) + m.b * 3f * Noise.Decay(m.t, 0.4f);
        });
        thud = Noise.Once("Log: thud", 0.4f, 401u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.1f;
            return Noise.Knock(m.t, 75f, 0.06f) + m.a * 1.5f * Noise.Decay(m.t, 0.03f);
        });
        knock = Noise.Once("Log: knock", 0.5f, 411u, (ref Maker m) =>
            Noise.Knock(m.t, 230f, 0.07f) + 0.7f * Noise.Knock(m.t, 355f, 0.05f) + 0.4f * Noise.Knock(m.t, 610f, 0.02f) + 0.2f * m.White() * Noise.Decay(m.t, 0.003f));
        splash = Noise.Once("Log: splash", 0.8f, 421u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.45f;
            m.b += (m.a - m.b) * 0.04f;
            return m.a * (1f - Noise.Decay(m.t, 0.006f)) * Noise.Decay(m.t, 0.12f) + m.b * 3f * Noise.Decay(m.t, 0.25f);
        });
        under = Voices.Loop("Under", Noise.Loop("Under", 6f, 431u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.01f;
            m.b += (m.a - m.b) * 0.01f;
            return m.b * (0.8f + 0.2f * Mathf.Sin(m.t * 1.3f));
        }), transform, false);
        flap = Voices.Loop("Sail", Noise.Loop("Sail: flap", 3f, 441u, (ref Maker m) =>
        {
            m.c += (5.5f + 1.5f * Mathf.Sin(m.t * 2.1f)) / Noise.Rate;
            if (m.c >= 1f) { m.c -= 1f; m.d = 0.6f + 0.4f * m.Unit(); }
            m.d *= 0.9993f;
            m.a += (m.White() - m.a) * 0.25f;
            float snap = m.d * m.d * m.d;
            return m.a * (0.15f + snap);
        }), transform, true, 2f, 80f);
        halyard = Voices.Loop("Sail", Noise.Loop("Sail: halyard", 2f, 451u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.5f;
            float rasp = 0.5f + 0.5f * Mathf.Sin(m.t * Mathf.PI * 2f * 17f);
            return (m.White() - m.a) * rasp * rasp;
        }), transform, false, 1.5f, 50f);
        line = Voices.Loop("Anchor", Noise.Loop("Anchor: line", 1.5f, 461u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.4f;
            m.c += 28f / Noise.Rate;
            if (m.c >= 1f) { m.c -= 1f; m.d = 1f; }
            m.d *= 0.993f;
            return (m.White() - m.a) * (0.3f + m.d);
        }), transform, false, 1.5f, 50f);
        known = false;
    }

    AudioClip[] Three(string name, uint seed, Sample make)
    {
        var clips = new AudioClip[3];
        for (int i = 0; i < 3; i++)
        {
            float e = i - 1f;
            clips[i] = Noise.Once(name, 0.3f, seed + (uint)i, (ref Maker m) =>
            {
                m.e = e;
                return make(ref m);
            });
        }
        return clips;
    }

    void OnDisable()
    {
        foreach (var v in new[] { under, flap, halyard, line })
            if (v != null)
            {
                if (v.source != null && v.source.clip != null) Destroy(v.source.clip);
                Voices.Forget(v);
            }
        var all = new List<AudioClip> { into, outOf, stroke, fill, dip, pull, plunge, thud, knock, splash };
        foreach (var set in new[] { sand, boards, shallows }) if (set != null) all.AddRange(set);
        foreach (var c in all) if (c != null) Destroy(c);
        parts.Clear();
    }

    void Update()
    {
        using var cost = Cost.Of("DeedSound.Update");
        var cam = Camera.main;
        if (cam == null || under == null) return;
        var ear = cam.transform.position;
        float dt = Mathf.Max(GameClock.Step, 1e-4f);
        Feet(dt);
        Boats(ear, dt);
        Logs(dt);
    }

    void Feet(float dt)
    {
        var s = Sailor.Mine;
        var sea = Sea.Instance;
        if (s == null || sea == null)
        {
            Fade(under, 0f, dt);
            return;
        }
        var feet = s.transform.position;
        bool swimming = s.Swimming && !s.Aboard, aboard = s.Aboard, inAir = s.InAir;
        Fade(under, s.Under > 0.05f ? UnderLevel : 0f, dt);
        if (!known)
        {
            known = true;
            wasSwimming = swimming;
            wasAboard = aboard;
            wasInAir = inAir;
            stepFrom = feet;
            stepOn = s.boat;
            return;
        }
        if (swimming && !wasSwimming) Voices.Play("Water", into, null, WaterLevel * (wasAboard || wasInAir || s.Diving ? 1f : 0.45f));
        if (!swimming && wasSwimming) Voices.Play("Water", outOf, null, WaterLevel * 0.7f);

        Vector3 here = s.boat != null ? s.boat.transform.InverseTransformPoint(feet) : feet;
        if (s.boat != stepOn) stepFrom = here;
        stepOn = s.boat;
        var moved = here - stepFrom;
        moved.y = 0f;
        stepFrom = here;
        float way = Mathf.Min(moved.magnitude, 2f);

        if (swimming)
        {
            if (s.HangingOn == null) swum += way;
            if (swum > SwimStroke)
            {
                swum = 0f;
                Voices.Play("Water", stroke, null, StrokeLevel * (s.Under > 0.05f ? 0.6f : 1f), 0.9f + 0.1f * (steps++ % 3));
            }
            walked = 0f;
        }
        else if (!inAir && s.HangingOn == null)
        {
            float depth = sea.HeightAt(feet) - feet.y;
            var isles = Islands.Instance;
            float ground = isles != null ? isles.HeightAt(new Vector2(feet.x, feet.z)) : -100f;
            var kind = depth > 0.05f ? shallows : aboard || feet.y > ground + 0.2f ? boards : sand;
            float level = StepLevel * (kind == shallows ? ShallowsShare : 1f);
            if (wasInAir) Voices.Play("Steps", kind[steps++ % 3], null, level * 1.4f, 0.8f);
            walked += way;
            if (walked > (s.Running ? RunStride : Stride))
            {
                walked = 0f;
                Voices.Play("Steps", kind[steps++ % 3], null, level * (s.Running ? 1.2f : 1f), 0.95f + 0.05f * (steps % 2));
            }
            swum = 0f;
        }
        wasSwimming = swimming;
        wasAboard = aboard;
        wasInAir = inAir;
    }

    void Boats(Vector3 ear, float dt)
    {
        if (GameClock.Reached(nextBoats))
        {
            nextBoats = GameClock.Next(1f);
            boats = FindObjectsByType<Boat>(FindObjectsSortMode.None);
        }
        Boat near = null;
        float best = 60f * 60f;
        foreach (var b in boats)
        {
            if (b == null || b.Stowed || b.LashedTo != null) continue;
            float d = (b.transform.position - ear).sqrMagnitude;
            if (d < best) { best = d; near = b; }
        }
        if (near != boat)
        {
            boat = near;
            if (boat != null)
            {
                wasLuffing = boat.Sail != null && boat.Sail.Luffing;
                setBefore = boat.Sail != null ? boat.Sail.set : 0f;
                strokeBefore = boat.Oars != null ? boat.Oars.Stroke : 0f;
                outBefore = boat.Anchor != null ? boat.Anchor.Out : 0f;
                stoneBefore = boat.Anchor != null ? boat.Anchor.Stone.y : 0f;
            }
        }
        if (boat == null)
        {
            Fade(flap, 0f, dt);
            Fade(halyard, 0f, dt);
            Fade(line, 0f, dt);
            return;
        }
        var t = boat.transform;
        var sail = boat.Sail;
        bool rigged = sail != null && sail.area > 0f && !boat.MastBroken;
        if (rigged)
        {
            var mast = t.TransformPoint(new Vector3(0f, 1.6f, boat.design.mastForward));
            flap.source.transform.position = mast;
            float air = sail.ApparentWind.magnitude;
            bool luffing = sail.Luffing;
            Fade(flap, luffing ? SailLevel * Mathf.Clamp01(air / 8f) * sail.set * Voices.Weather : 0f, dt);
            flap.source.pitch = 0.8f + Mathf.Clamp01(air / 12f) * 0.5f;
            if (wasLuffing && !luffing && sail.set > 0.3f && air > 2f)
                Voices.Play("Sail", fill, mast, SailLevel * Mathf.Clamp01(air / 7f), 1f, 2f, 80f);
            wasLuffing = luffing;
            float hauled = Mathf.Abs(sail.set - setBefore) / dt;
            setBefore = sail.set;
            halyard.source.transform.position = t.TransformPoint(new Vector3(0f, 0.8f, boat.design.mastForward));
            Fade(halyard, hauled > 0.05f ? SailLevel * 0.7f : 0f, dt);
            halyard.source.pitch = 0.8f + Mathf.Clamp01(hauled) * 0.4f;
        }
        else
        {
            Fade(flap, 0f, dt);
            Fade(halyard, 0f, dt);
        }

        var oars = boat.Oars;
        if (oars != null && oars.rowers > 0)
        {
            float now = oars.Stroke;
            bool rowing = Mathf.Abs(oars.port) > 0.01f || Mathf.Abs(oars.starboard) > 0.01f;
            if (rowing)
            {
                float wide = oars.beam + 0.9f;
                for (int side = 0; side < 2; side++)
                {
                    float effort = Mathf.Abs(side == 0 ? oars.port : oars.starboard);
                    if (effort < 0.01f) continue;
                    var at = t.TransformPoint(new Vector3(side == 0 ? -wide : wide, 0f, oars.forward));
                    at.y = Sea.Instance != null ? Sea.Instance.level : at.y;
                    if (now < strokeBefore - 0.5f || strokeBefore == 0f && now > 0f)
                        Voices.Play("Oars", dip, at, OarLevel * Mathf.Lerp(0.6f, 1f, effort), 0.95f + 0.1f * side, 1.5f, 60f);
                    if (strokeBefore < 0.12f && now >= 0.12f)
                        Voices.Play("Oars", pull, at, OarLevel * 0.7f * Mathf.Lerp(0.6f, 1f, effort), 0.95f + 0.1f * side, 1.5f, 60f);
                }
            }
            strokeBefore = now;
        }

        var anchor = boat.Anchor;
        if (anchor != null)
        {
            float level = Sea.Instance != null ? Sea.Instance.HeightAt(anchor.Stone) : 0f;
            float stone = anchor.Stone.y;
            if (anchor.Out > 0f && outBefore > 0f && stoneBefore > level && stone <= level)
                Voices.Play("Anchor", plunge, anchor.Stone, AnchorLevel, 1f, 2f, 90f);
            float running = Mathf.Abs(anchor.Out - outBefore) / dt;
            line.source.transform.position = t.TransformPoint(anchor.cleat);
            Fade(line, running > 0.3f ? AnchorLevel * 0.6f * Mathf.Clamp01(running / 3f) : 0f, dt);
            line.source.pitch = 0.8f + Mathf.Clamp01(running / 5f) * 0.4f;
            outBefore = anchor.Out;
            stoneBefore = stone;
        }
        else Fade(line, 0f, dt);
    }

    void Logs(float dt)
    {
        var things = LooseThings.Instance;
        var sea = Sea.Instance;
        if (things == null || sea == null) return;
        gone.Clear();
        foreach (var k in parts.Keys) if (k == null || !k.Part || k.State != LooseState.Free) gone.Add(k);
        foreach (var k in gone) parts.Remove(k);
        float now = GameClock.Time;
        foreach (var x in things.All)
        {
            if (x == null || !x.Part || x.State != LooseState.Free) continue;
            var at = x.transform.position;
            bool wet = sea.HeightAt(at) > at.y - 0.05f;
            if (!parts.TryGetValue(x, out var was))
            {
                parts[x] = (at, Vector3.zero, wet, now);
                continue;
            }
            var speed = (at - was.at) / dt;
            float lost = was.speed.magnitude - speed.magnitude;
            float said = was.said;
            if (now - said > 0.25f)
            {
                if (wet && !was.wet && was.speed.y < -0.8f)
                {
                    Voices.Play("Logs", splash, at, LogLevel * Mathf.Clamp01(-was.speed.y / 4f), 1f, 2f, 80f);
                    said = now;
                }
                else if (!wet && lost > 1.2f && was.speed.magnitude > 1.5f)
                {
                    bool onAnother = false;
                    foreach (var y in things.All)
                        if (y != null && y != x && y.Part && (y.transform.position - at).magnitude < 0.8f) onAnother = true;
                    Voices.Play("Logs", onAnother ? knock : thud, at, LogLevel * Mathf.Clamp01(lost / 4f), 0.9f + 0.1f * (x.Id % 3), 2f, 80f);
                    said = now;
                }
            }
            parts[x] = (at, speed, wet, said);
        }
    }

    static void Fade(Voice v, float to, float dt)
    {
        float k = 1f - Mathf.Exp(-dt / 0.12f);
        v.source.volume = Mathf.Lerp(v.source.volume, Mathf.Clamp01(to), k);
    }
}
