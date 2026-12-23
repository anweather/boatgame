using UnityEngine;

// A sail heard (-ears): quiet while it is full; as the boat points too high the wind meets the cloth ever more edge on and its luff begins to flutter, small at first and well before it stops pulling, then the whole sail cracks at the pace the wind flogs it; when it fills again it thumps. One trims by it with the eyes shut.
public sealed class SailHeard
{
    public const float FlutterFrom = 15f, FlogsUnder = 4f, FillsAt = 9f, FullAir = 14f, LeastSet = 0.05f, LeastAir = 1.2f;

    public float Flutter { get; private set; }
    public float FlutterPitch { get; private set; } = 1f;

    float beat, lifted;
    bool emptied;

    public static float Lift(float angle) => Mathf.Clamp01((FlutterFrom - angle) / (FlutterFrom - FlogsUnder));

    public static float Beats(float air) => 0.7f + 0.11f * air;

    public void Step(float air, float angle, float set, bool rigged, Vector3 at, double now, float dt, EarShots shots)
    {
        bool flying = rigged && set > LeastSet && air > LeastAir;
        float lift = flying ? Lift(angle) : 0f, blows = Mathf.Clamp01(air / FullAir);
        lifted = Mathf.Lerp(lifted, lift, 1f - Mathf.Exp(-dt / 0.12f));
        Flutter = flying ? Mathf.Clamp01(1.25f * Mathf.Pow(lifted, 1.2f) * Mathf.Pow(blows, 0.85f) * set) : 0f;
        FlutterPitch = 0.8f + 0.45f * blows;
        if (!flying)
        {
            emptied = false;
            return;
        }
        if (lifted > 0.72f)
        {
            emptied = true;
            beat += Beats(air) * (0.75f + 0.5f * lifted) * dt;
            if (beat >= 1f)
            {
                beat -= 1f + 0.55f * (Seeded.Unit(2221, shots.Heard(EarSound.Crack)) - 0.5f);
                shots.Add(EarSound.Crack, at, 0.75f * Mathf.Pow(blows, 1.4f) * set * (0.55f + 0.45f * Seeded.Unit(2222, shots.Heard(EarSound.Crack))), 1.08f - 0.2f * blows, now);
            }
        }
        else if (emptied && angle > FillsAt)
        {
            emptied = false;
            beat = 0f;
            shots.Add(EarSound.Fill, at, 0.85f * Mathf.Pow(blows, 0.9f) * set, 1.1f - 0.25f * blows, now);
        }
    }
}
