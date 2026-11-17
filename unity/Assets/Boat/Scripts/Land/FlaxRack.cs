using UnityEngine;

// The village's rack for flax (GLOSSARY: flax rack): a frame of poles by the dock's foot with two bars, a bundle of flax let go at it hanging over a bar, twelve to a bar; what it holds is seen by the bundles on it.
public class FlaxRack : MonoBehaviour
{
    public const int Slots = 24, ToABar = 12;
    public const float Long = 3.4f, High = 1.75f, Apart = 0.5f;

    public static FlaxRack Instance { get; private set; }

    public Vector3 Middle => transform.position + Vector3.up * (High - 0.4f);

    public static FlaxRack Make(Vector3 foot, Vector3 along, Material bark)
    {
        var go = new GameObject("Flax rack");
        go.transform.SetPositionAndRotation(foot, Quaternion.LookRotation(Vector3.Cross(along, Vector3.up), Vector3.up));
        var rack = go.AddComponent<FlaxRack>();
        for (int end = -1; end <= 1; end += 2)
            for (int side = -1; side <= 1; side += 2)
                Pole(go.transform, bark, new Vector3(end * Long * 0.5f, (High + 0.15f) * 0.5f, side * Apart * 0.5f), new Vector3(0.09f, (High + 0.15f) * 0.5f, 0.09f), Quaternion.identity);
        for (int side = -1; side <= 1; side += 2)
            Pole(go.transform, bark, new Vector3(0f, High, side * Apart * 0.5f), new Vector3(0.07f, Long * 0.5f + 0.1f, 0.07f), Quaternion.Euler(0f, 0f, 90f));
        return rack;
    }

    static void Pole(Transform rack, Material bark, Vector3 local, Vector3 size, Quaternion turn)
    {
        var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Rack pole";
        DestroyImmediate(pole.GetComponent<Collider>());
        pole.transform.SetParent(rack, false);
        pole.transform.localPosition = local;
        pole.transform.localRotation = turn;
        pole.transform.localScale = size;
        pole.GetComponent<MeshRenderer>().sharedMaterial = bark;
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
