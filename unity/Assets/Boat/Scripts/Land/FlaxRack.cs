using UnityEngine;

// The village's rack for flax (GLOSSARY: flax rack): a frame of the kit's posts by the dock's foot with two bars lashed across them, a bundle of flax let go at it hanging over a bar, twelve to a bar; what it holds is seen by the bundles on it.
public class FlaxRack : MonoBehaviour
{
    public const int Slots = 24, ToABar = 12;
    public const float Long = 3.4f, High = 1.75f, Apart = 0.5f;

    public static FlaxRack Instance { get; private set; }

    public Vector3 Middle => transform.position + Vector3.up * (High - 0.4f);

    public static FlaxRack Make(Vector3 foot, Vector3 along)
    {
        var go = new GameObject("Flax rack");
        go.transform.SetPositionAndRotation(foot, Quaternion.LookRotation(Vector3.Cross(along, Vector3.up), Vector3.up));
        var rack = go.AddComponent<FlaxRack>();
        var t = go.transform;
        for (int end = -1; end <= 1; end += 2)
            for (int side = -1; side <= 1; side += 2)
            {
                var at = t.TransformPoint(new Vector3(end * Long * 0.5f, 0f, side * Apart * 0.5f));
                BuildingKit.Post(t, at, at + Vector3.up * (High + 0.15f), 0.09f);
                BuildingKit.Lashing(t, at + Vector3.up * High, Vector3.up, 0.09f);
            }
        for (int side = -1; side <= 1; side += 2)
            BuildingKit.Beam(t, t.TransformPoint(new Vector3(-Long * 0.5f - 0.1f, High, side * Apart * 0.5f)), t.TransformPoint(new Vector3(Long * 0.5f + 0.1f, High, side * Apart * 0.5f)), 0.07f, name: "Rack bar");
        return rack;
    }

    public Vector3 SlotAt(int slot)
    {
        int bar = slot / ToABar, along = slot % ToABar;
        float x = (along - (ToABar - 1) * 0.5f) * (Long - 0.3f) / (ToABar - 1);
        return transform.TransformPoint(new Vector3(x, High - Flax.BundleLength * 0.5f + 0.08f, (bar == 0 ? -0.5f : 0.5f) * Apart));
    }

    public Quaternion SlotTurn(int slot) => transform.rotation * Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(0f, 0f, slot * 37f);

    void OnEnable() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
