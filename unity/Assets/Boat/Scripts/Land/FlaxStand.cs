using System.Collections.Generic;
using UnityEngine;

// A stand of flax (GLOSSARY: flax) on an island, as Islands raises it with the island's ground: a clump of tall leaves, shorter for each bundle pulled from it, growing back by the world's clock (Flax.Left).
public class FlaxStand : MonoBehaviour
{
    public static readonly List<FlaxStand> All = new();

    public long Island { get; private set; }
    public int Index { get; private set; }
    public int Left { get; private set; } = Flax.Bundles;
    public Vector3 Look => transform.position + Vector3.up * (0.9f * Height(Left));

    MeshRenderer drawn;

    public static float Height(int left) => 0.3f + 0.7f * left / Flax.Bundles;

    public static FlaxStand Make(Transform island, long key, int index, Vector3 at, Material leaf)
    {
        var go = new GameObject("Flax stand") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        go.transform.SetParent(island, false);
        go.transform.position = at - Vector3.up * 0.05f;
        go.transform.rotation = Quaternion.Euler(0f, Islands.Unit((int)key, index) * 360f, 0f);
        go.AddComponent<MeshFilter>().sharedMesh = Flax.Shape();
        var stand = go.AddComponent<FlaxStand>();
        stand.drawn = go.AddComponent<MeshRenderer>();
        stand.drawn.sharedMaterial = leaf;
        stand.Island = key;
        stand.Index = index;
        stand.Show();
        return stand;
    }

    void OnEnable() => All.Add(this);

    void OnDisable() => All.Remove(this);

    void Update()
    {
        using var cost = Cost.Of("FlaxStand.Update");
        Show();
    }

    void Show()
    {
        Left = Flax.Left(Island, Index);
        if (drawn != null && drawn.enabled == Flax.Hidden) drawn.enabled = !Flax.Hidden;
        float tall = Height(Left);
        if (!Mathf.Approximately(transform.localScale.y, tall)) transform.localScale = new Vector3(1f, tall, 1f);
    }
}
