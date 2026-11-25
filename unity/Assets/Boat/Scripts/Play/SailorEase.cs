using UnityEngine;

// The view eased over a step that would snap it (B312): taking a rope ladder from the deck or the nest, stepping off it into the crow's nest or onto the main deck, and stepping onto and off the gangway; where the eyes were is kept, carried with the boat one stands on, and the view slides from there to where the eyes now are over EaseFor.
public partial class Sailor
{
    public const float EaseFor = 0.3f;

    public static bool Eases = true;

    Vector3 easeFrom, easeBy;
    Boat easeOn;
    bool easeAsked;
    float easeSince = float.MaxValue;

    void EaseTheView()
    {
        if (view == null || !Eases) return;
        easeFrom = view.transform.position;
        easeAsked = true;
    }

    void EaseView()
    {
        var eye = view.transform;
        if (easeAsked)
        {
            easeAsked = false;
            var by = easeFrom - eye.position;
            easeOn = boat;
            easeBy = boat != null ? boat.transform.InverseTransformVector(by) : by;
            easeSince = 0f;
        }
        if (easeSince >= EaseFor) return;
        easeSince += GameClock.FrameTookSeconds;
        float left = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(easeSince / EaseFor));
        var offset = easeOn != null && easeOn == boat ? easeOn.transform.TransformVector(easeBy) : easeBy;
        eye.position += offset * left;
    }
}
