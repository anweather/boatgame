using System.Collections.Generic;
using UnityEngine;

// The sea by ear in the game (-ears), Unity's thin side: each step the boat nearest the ears and the sea there are read into plain numbers (BoatFelt, SeaFelt), the rules say what is heard (SeaByEar), and its loops are turned and its sounds played where they come from (Voices); put on by SeaSound, whose own wind, wash, hull and creak are not made then.
public class SeaByEarSound : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float Volume = 0.7f, Often = 1f / 61f, Within = 60f, Leapt = 6f, Unheard = 0.0015f;
    static readonly string[] groups = { "Sea", "Sea", "Sea", "Sea", "Sea", "Wind", "Wind", "Wind", "Hull", "Hull", "Hull", "Hull", "Sail" };
    static readonly string[] shotGroups = { "Hull", "Hull", "Hull", "Hull", "Hull", "Creak", "Creak", "Creak", "Creak", "Creak", "Creak", "Creak", "Sail", "Sail", "Sea" };

    readonly SeaByEar ears = new();
    readonly BoatFelt felt = new();
    readonly Voice[,] voices = new Voice[System.Enum.GetValues(typeof(EarLoop)).Length, 2];
    SeaBanks banks;
    Boat boat;
    Vector3 boatWas;
    Quaternion turnedWas;
    Vector3 going, turning;
    float since, below, nextLook, lastSlam;
    List<Boat> boats = new();

    void OnEnable() => banks = new SeaBanks();

    void OnDisable()
    {
        foreach (var v in voices) Voices.Forget(v);
        System.Array.Clear(voices, 0, voices.Length);
        banks?.Forget();
        banks = null;
        boat = null;
    }

    void Update()
    {
        using var cost = Cost.Of("SeaByEarSound.Update");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (sea == null || cam == null || banks == null) return;
        if (!banks.Done) Read();
        since += GameClock.Step;
        if (since < Often) return;
        float dt = Mathf.Min(since, 0.1f);
        since = 0f;
        var eye = cam.transform.position;
        Near(eye, sea, dt);
        ears.Step(felt, Sea(eye, sea, dt), sea.BreakingMany, GameClock.TimeAsDouble, dt);
        for (int i = 0; i < SeaByEar.LoopCount; i++) Turn((EarLoop)i, dt);
        foreach (var shot in ears.shots.due)
        {
            var plan = SeaTakes.Of(shot.sound);
            Voices.Play(shotGroups[(int)shot.sound], banks.Take(shot.sound, shot.count), shot.at, shot.loud * plan.level * Volume, shot.pitch, plan.near, plan.far);
        }
    }

    void Read()
    {
        banks.Read();
        for (int i = 0; i < SeaByEar.LoopCount; i++)
        {
            var loop = (EarLoop)i;
            var clip = banks.Loop(loop);
            if (clip == null || voices[i, 0] != null) continue;
            bool wide = SeaTakes.Wide(loop);
            for (int side = 0; side < (wide ? 2 : 1); side++)
            {
                var v = Voices.Loop(groups[i], clip, transform, loop <= EarLoop.Tops, wide ? 0f : SeaTakes.NearOfALoop, wide ? 0f : SeaTakes.FarOfALoop);
                if (wide) v.source.panStereo = side == 0 ? -SeaTakes.Broad : SeaTakes.Broad;
                v.source.timeSamples = loop == EarLoop.Coming ? clip.samples / 3 : side * clip.samples / 2;
                voices[i, side] = v;
            }
        }
    }

    void Turn(EarLoop loop, float dt)
    {
        var heard = ears.loops[(int)loop];
        float loud = Mathf.Clamp01(heard.loud) * Volume, k = 1f - Mathf.Exp(-dt / 0.15f);
        if (loop <= EarLoop.Tops) loud *= HumsHeard.Room;
        if (SeaTakes.Wide(loop)) loud *= 0.7071f;
        for (int side = 0; side < 2; side++)
        {
            var v = voices[(int)loop, side];
            if (v == null) continue;
            var s = v.source;
            s.volume = Mathf.Lerp(s.volume, loud, k);
            if (v.placed) s.transform.position = heard.at;
            float pitch = s.pitch;
            LoopPitch.Ease(ref pitch, ref v.written, ref v.ownPitch, heard.pitch, dt, Voices.Lift);
            s.pitch = pitch;
            v.written = s.pitch;
            if (s.volume < Unheard && loud < Unheard)
            {
                s.volume = 0f;
                if (s.isPlaying) s.Pause();
            }
            else if (!s.isPlaying) s.UnPause();
        }
    }

    void Near(Vector3 eye, Sea sea, float dt)
    {
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            boats = Every<Boat>.All;
        }
        Boat near = null;
        float best = Within * Within;
        foreach (var b in boats)
        {
            if (b == null || b.Stowed || b.LashedTo != null) continue;
            float d = (b.transform.position - eye).sqrMagnitude;
            if (d < best) { best = d; near = b; }
        }
        felt.here = near != null;
        if (near == null)
        {
            boat = null;
            return;
        }
        var t = near.transform;
        if (near != boat || (t.position - boatWas).magnitude > Leapt)
        {
            boat = near;
            boatWas = t.position;
            turnedWas = t.rotation;
            going = turning = Vector3.zero;
            ears.hull.Forget();
            bool afloat = near.Hull != null && near.Hull.Water.Loaded && near.Body != null;
            felt.Shape(near.design.awash, near.design.length, near.design.beam, near.design.mastForward, afloat ? -near.Hull.Water.Afloat(near.Body.mass) : -0.5f * near.design.depth);
        }
        float k = 1f - Mathf.Exp(-dt / 0.1f);
        going = Vector3.Lerp(going, (t.position - boatWas) / dt, k);
        turning = Vector3.Lerp(turning, Turned(turnedWas, t.rotation) / dt, k);
        boatWas = t.position;
        turnedWas = t.rotation;
        felt.Water(sea.SampleMany, t.localToWorldMatrix, t.position, going, turning);
        var sky = theSky.InScene;
        float coming = sky != null && sky.GustWarning ? sky.GustComing : 0f;
        float strain = coming > 0f ? Mathf.Max(near.Rig.MastStrain, Mathf.Lerp(StrainSign.MastCreakFrom, StrainSign.MastCreakFull, coming)) : near.Rig.MastStrain;
        felt.Rig(near.Rig.MastBroken, strain, StrainSign.MastCreak(strain), near.Rudder != null ? near.Rudder.angle : 0f);
        if (near.Step != null)
            foreach (var s in near.Step.Sails) felt.Cloth(s.area, s.set, s.ApparentWind, s.Boom, s.Force, s.AngleOfAttack);
        if (near.Afloat.Slam > 0.8f && GameClock.Time - lastSlam > 0.6f)
        {
            lastSlam = GameClock.Time;
            ears.shots.Add(EarSound.Blow, t.TransformPoint(felt.places[HullHeard.Bow]), Mathf.Clamp01(near.Afloat.Slam / 5f), 0.8f, GameClock.TimeAsDouble);
        }
    }

    static Vector3 Turned(Quaternion from, Quaternion to)
    {
        var q = to * Quaternion.Inverse(from);
        return new Vector3(q.x, q.y, q.z) * (q.w < 0f ? -2f : 2f);
    }

    SeaFelt Sea(Vector3 eye, Sea sea, float dt)
    {
        var drift = WindGusts.Drift(sea.seed);
        var wind = sea.weather.Wind;
        var crest = sea.CrestVelocity;
        bool inside = boat != null && ShipWalk.Walks(boat.design) && !DeckVoice.InTheOpen(boat.transform.InverseTransformPoint(eye) - Vector3.up * EyeHigh);
        below = Mathf.Lerp(below, inside ? 1f : 0f, 1f - Mathf.Exp(-dt / 0.4f));
        return new SeaFelt
        {
            ear = eye, wind = wind, crestVelocity = crest, strength = sea.weather.windStrength, hs = sea.Waves.SignificantHeight,
            over = sea.HeightAt(eye) - sea.level, ahead = sea.HeightAt(eye - crest * OpenSeaHeard.ComingAhead) - sea.level,
            gustAtEar = sea.Gust(SeaByEar.GustAsked(eye, drift, SeaByEar.EarsLead)), gustAtRig = sea.Gust(SeaByEar.GustAsked(eye, drift, SeaByEar.EarsLead + SeaByEar.RigLead)),
            gustFar = sea.Gust(SeaByEar.FarGustAsked(eye, wind)), below = below > 0.002f ? below : 0f, sheltered = SeaSound.Sheltered, ashore = Ashore(eye, sea), flying = Flying(),
        };
    }

    const float EyeHigh = 1.55f;

    static float Ashore(Vector3 eye, Sea sea)
    {
        var isles = Islands.Instance;
        return SeaRecipes.Ashore(isles != null ? sea.level - isles.HeightAt(new Vector2(eye.x, eye.z)) : 100f);
    }

    static float Flying()
    {
        var me = Sailor.Mine;
        return me != null && me.Flying ? SeaRecipes.FlyingFloor + Flight.Wind(me.FlightSpeed) * SeaRecipes.FlyingTop : -1f;
    }
}
