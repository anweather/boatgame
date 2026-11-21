using System.Collections.Generic;
using UnityEngine;

// The sounds of what is done (B05): this machine's player's footsteps by the way walked, on sand (quieter), on boards (the dock, a deck: a soft wooden thump, every fourth step with a creak, B190), and wading in the shallows a low swish and slosh, deeper the deeper the water (B80), a heavier one landing from a jump; going into the water and coming out of it (not each time a wave lifts a wader off its feet), a swimming stroke by the way swum, and under water a low hum and one's own breath going out in bubbles, on the clock (B104); and from the boat nearest the ears, placed where each comes from, its sail flapping while it luffs and a thump as it fills, the line as the sail is hauled up or let down (rope through hands, hand over hand, and the cloth), the oars' dip and pull each stroke (a soft splash and a wash, B190), the anchor's splash and its line running out; and the raft's logs and mast thudding on sand, knocking on each other and splashing in. Each a sound made from numbers (Sound/Noise).
public class DeedSound : MonoBehaviour
{
    public const float HalyardShare = 0.5f, SandShare = 0.7f, CreakShare = 0.35f;
    public const float StepLevel = 0.24f, WaterLevel = 0.5f, StrokeLevel = 0.3f, UnderLevel = 0.2f, BubbleLevel = 0.4f, SailLevel = 0.45f, OarLevel = 0.28f, AnchorLevel = 0.55f, LogLevel = 0.6f;
    public const float WadeShallow = 0.32f, WadeDeep = 0.6f, WadeKnee = 0.3f, WadeWaist = 0.7f, WadeAgain = 1.5f;
    public const float HumShare = 0.03f;
    public const float Stride = 0.75f, RunStride = 1f, SwimStroke = 1.1f;

    AudioClip[] sand, boards, creak;
    AudioClip[][] wade;
    AudioClip[] bubbles;
    AudioClip into, outOf, stroke, fill, dip, pull, plunge, thud, knock, splash;
    Voice under, flap, halyard, line;

    Vector3 stepFrom;
    Boat stepOn;
    float walked, swum, sloshed = -10f, nextBreath;
    int steps, breaths;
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
            m.a += (m.White() - m.a) * 0.12f;
            float soft = 1f - Noise.Decay(m.t, 0.004f);
            float thump = Mathf.Sin(m.t * Mathf.PI * 2f * (95f + 12f * m.e)) * Noise.Decay(m.t, 0.05f) + 0.35f * Mathf.Sin(m.t * Mathf.PI * 2f * (240f + 15f * m.e)) * Noise.Decay(m.t, 0.025f);
            return soft * thump + m.a * 0.6f * (1f - Noise.Decay(m.t, 0.002f)) * Noise.Decay(m.t, 0.02f);
        });
        creak = Three("Step: creak", 315u, (ref Maker m) =>
        {
            m.c += (32f + 8f * m.e + 10f * Mathf.Sin(m.t * 9f)) / Noise.Rate;
            if (m.c >= 1f) { m.c -= 1f; m.d = 0.6f + 0.4f * m.Unit(); }
            m.d *= 1f - 1f / (0.012f * Noise.Rate);
            float along = Mathf.Clamp01(m.t / 0.35f), swell = Mathf.Pow(Mathf.Sin(along * Mathf.PI), 1.5f);
            return m.d * Mathf.Sin(m.t * Mathf.PI * 2f * (520f + 60f * m.e)) * swell;
        }, 0.35f);
        wade = new[] { Wade(0.45f, 0.11f, 321u), Wade(0.6f, 0.075f, 324u), Wade(0.8f, 0.05f, 327u) };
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
            m.a += (m.White() - m.a) * 0.04f;
            m.b += (m.White() - m.b) * 0.2f;
            return m.a * 3f * (1f - Noise.Decay(m.t, 0.03f)) * Noise.Decay(m.t, 0.12f) + m.b * 0.15f * (1f - Noise.Decay(m.t, 0.02f)) * Noise.Decay(m.t, 0.25f);
        });
        dip = Noise.Once("Oar: dip", 0.4f, 371u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.25f;
            m.b += (m.a - m.b) * 0.08f;
            if (m.Unit() < 0.0015f * Noise.Decay(m.t - 0.05f, 0.15f)) { m.c = 0.25f; m.d = 900f + 900f * m.Unit(); }
            m.e += m.d / Noise.Rate;
            m.c *= 0.996f;
            float body = (m.a * 0.5f + m.b * 2f) * (1f - Noise.Decay(m.t, 0.012f)) * Noise.Decay(m.t, 0.09f);
            return body + 0.5f * m.c * Mathf.Sin(m.e * Mathf.PI * 2f);
        });
        pull = Noise.Once("Oar: pull", 0.9f, 381u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.12f;
            m.b += (m.a - m.b) * 0.02f;
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 0.9f) * Mathf.PI);
            return (m.a - m.b) * swell * swell * (0.8f + 0.2f * Mathf.Sin(m.t * Mathf.PI * 2f * 3f));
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
            float hum = Mathf.Sin(m.t * Mathf.PI * 2f * 70f) + 0.35f * Mathf.Sin(m.t * Mathf.PI * 2f * 140f + 0.6f);
            return m.b * (0.8f + 0.2f * Mathf.Sin(m.t * 1.3f)) + HumShare * hum * (0.85f + 0.15f * Mathf.Sin(m.t * Mathf.PI * 2f / 3f));
        }), transform, false);
        bubbles = Three("Bubbles", 471u, (ref Maker m) =>
        {
            if (m.t >= m.c)
            {
                m.d = m.t;
                m.b = (240f + 380f * m.Unit()) * (1f + 0.08f * m.e);
                m.c = m.t + 0.025f + 0.1f * m.Unit() * m.Unit();
            }
            float age = m.t - m.d;
            m.a += m.b * (1f + 2.2f * age) / Noise.Rate;
            if (m.a >= 1f) m.a -= 1f;
            float trail = Mathf.Clamp01(1.15f - m.t / 0.8f);
            return Mathf.Sin(m.a * Mathf.PI * 2f) * (1f - Noise.Decay(age, 0.002f)) * Noise.Decay(age, 0.03f) * trail;
        }, 0.9f);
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
            m.a += (m.White() - m.a) * 0.35f;
            m.b += (m.a - m.b) * 0.08f;
            m.c += (m.White() - m.c) * 0.03f;
            float hand = Mathf.Repeat(m.t, 1f);
            float slide = hand < 0.6f ? Mathf.Pow(Mathf.Sin(hand / 0.6f * Mathf.PI), 0.7f) : 0f;
            float grain = 0.7f + 0.3f * Mathf.Sin(m.t * Mathf.PI * 2f * 55f);
            float grab = hand >= 0.65f ? Noise.Knock(hand - 0.65f, 180f, 0.02f) * 0.3f : 0f;
            float cloth = m.c * 2.5f * (0.5f + 0.5f * Mathf.Sin(m.t * Mathf.PI * 2f * 1.3f + 0.7f));
            return (m.a - m.b) * slide * grain + grab + cloth;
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

    public static bool Creaks(int step) => step % 4 == 2;

    AudioClip[] Wade(float seconds, float body, uint seed) => Three("Wade", seed, (ref Maker m) =>
    {
        float along = Mathf.Clamp01(m.t / seconds);
        m.a += (m.White() - m.a) * body;
        m.d += (m.a - m.d) * body;
        m.b += (m.d - m.b) * 0.012f;
        m.c += (m.White() - m.c) * body * 0.5f;
        float swish = Mathf.Pow(Mathf.Sin(Mathf.Pow(along, 0.7f) * Mathf.PI), 1.5f);
        float settle = along < 0.45f ? 0f : Mathf.Sin((along - 0.45f) / 0.55f * Mathf.PI);
        float wobble = 0.6f + 0.4f * Mathf.Sin(m.t * Mathf.PI * 2f * (6f + m.e));
        return (m.d - m.b) * swish + m.c * 1.2f * settle * settle * wobble;
    }, seconds);

    AudioClip[] Three(string name, uint seed, Sample make, float seconds = 0.3f)
    {
        var clips = new AudioClip[3];
        for (int i = 0; i < 3; i++)
        {
            float e = i - 1f;
            clips[i] = Noise.Once(name, seconds, seed + (uint)i, (ref Maker m) =>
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
        foreach (var set in new[] { sand, boards, creak, bubbles }) if (set != null) all.AddRange(set);
        if (wade != null) foreach (var set in wade) all.AddRange(set);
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
        var ears = UnderEar.Now;
        Fade(under, UnderLevel * ears.Amount, dt);
        Breathe(ears);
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
        bool fromOwnFeet = !wasAboard && !wasInAir && !s.Diving;
        if (swimming && !wasSwimming)
        {
            if (!fromOwnFeet) Voices.Play("Water", into, null, WaterLevel);
            else Slosh(1.2f);
        }
        if (!swimming && wasSwimming)
        {
            if (aboard) Voices.Play("Water", outOf, null, WaterLevel * 0.7f);
            else Slosh(1.2f);
        }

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
                Voices.Play(ears.Under ? "Under" : "Water", stroke, null, StrokeLevel * (ears.Under ? 0.6f : 1f), 0.9f + 0.1f * (steps++ % 3));
            }
            walked = 0f;
        }
        else if (!inAir && s.HangingOn == null)
        {
            float depth = sea.HeightAt(feet) - feet.y;
            var isles = Islands.Instance;
            float ground = isles != null ? isles.HeightAt(new Vector2(feet.x, feet.z)) : -100f;
            bool wading = depth > 0.05f && !aboard;
            var kind = wading ? WadeAt(depth) : aboard || feet.y > ground + 0.2f ? boards : sand;
            float level = StepLevel * (wading ? Mathf.Lerp(WadeShallow, WadeDeep, Mathf.InverseLerp(0.05f, 1.1f, depth)) : kind == sand ? SandShare : 1f);
            float pitch = wading ? 1.05f - 0.15f * Mathf.InverseLerp(0.05f, 1.1f, depth) : 1f;
            if (wasInAir) Voices.Play("Steps", kind[steps++ % 3], null, level * 1.4f, 0.8f * pitch);
            walked += way;
            if (walked > (s.Running ? RunStride : Stride))
            {
                walked = 0f;
                if (kind == boards && Creaks(steps)) Voices.Play("Steps", creak[steps % 3], null, level * CreakShare, pitch);
                Voices.Play("Steps", kind[steps++ % 3], null, level * (s.Running ? 1.2f : 1f), pitch * (0.95f + 0.05f * (steps % 2)));
            }
            swum = 0f;
        }
        wasSwimming = swimming;
        wasAboard = aboard;
        wasInAir = inAir;
    }

    void Breathe(Muffle ears)
    {
        if (!ears.Under)
        {
            nextBreath = GameClock.Time + Muffle.FirstBreath;
            return;
        }
        if (GameClock.Time < nextBreath) return;
        nextBreath = GameClock.Time + Muffle.BreathAfter(breaths);
        Voices.Play("Under", bubbles[breaths % 3], null, BubbleLevel, 0.92f + 0.08f * (breaths % 4));
        breaths++;
    }

    AudioClip[] WadeAt(float depth) => wade[depth < WadeKnee ? 0 : depth < WadeWaist ? 1 : 2];

    void Slosh(float louder)
    {
        if (GameClock.Time - sloshed < WadeAgain) return;
        sloshed = GameClock.Time;
        Voices.Play("Steps", wade[2][steps++ % 3], null, StepLevel * WadeDeep * louder, 0.85f);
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
            Fade(flap, luffing ? SailLevel * Mathf.Clamp01(air / 8f) * sail.set : 0f, dt);
            flap.source.pitch = 0.8f + Mathf.Clamp01(air / 12f) * 0.5f;
            if (wasLuffing && !luffing && sail.set > 0.3f && air > 2f)
                Voices.Play("Sail", fill, mast, SailLevel * Mathf.Clamp01(air / 7f), 1f, 2f, 80f);
            wasLuffing = luffing;
            float hauled = Mathf.Abs(sail.set - setBefore) / dt;
            setBefore = sail.set;
            halyard.source.transform.position = t.TransformPoint(new Vector3(0f, 0.8f, boat.design.mastForward));
            Fade(halyard, hauled > 0.05f ? SailLevel * HalyardShare : 0f, dt);
            halyard.source.pitch = 0.9f + Mathf.Clamp01(hauled) * 0.2f;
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
