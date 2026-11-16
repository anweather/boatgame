using System.Collections.Generic;
using UnityEngine;

// A post on the dock a boat's painter can be made fast to (B03; GLOSSARY: bollard). The village builds
// them in the same order on every machine, so a post's place in All is the same everywhere: that is how a
// session and a save name the post a boat is tied to.
public class Bollard : MonoBehaviour
{
    public static readonly List<Bollard> All = new();

    /// <summary>Where a line is made fast on it (world), its head.</summary>
    public Vector3 Top => transform.position + Vector3.up * above;
    [Tooltip("How far above the post's own place its head is (m).")]
    public float above;

    /// <summary>This post's number (-1: not in the world).</summary>
    public int Index => All.IndexOf(this);

    /// <summary>The post with this number, or none.</summary>
    public static Bollard At(int index) => index >= 0 && index < All.Count ? All[index] : null;

    void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    void OnDisable() => All.Remove(this);
}
