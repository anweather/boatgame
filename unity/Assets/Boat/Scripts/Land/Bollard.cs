using System.Collections.Generic;
using UnityEngine;

// A post on the dock a boat's painter can be made fast to (B03; GLOSSARY: bollard). The village builds
// them in the same order on every machine, so a post's place among the unnumbered ones is the same everywhere:
// that is how a session and a save name the post a boat is tied to. A great city's quay posts (C75) are laid
// with their city and carry a number of their own (FirstNumbered and up, the same on every machine that lays it),
// so a city laid or let go never moves the village's numbers. Every city's posts count from FirstNumbered, so a numbered
// post asked over the network is found by its number and its place (At(index, top), B452); where its city is not laid,
// a stand-in post is kept at that place, so a tie is neither dropped nor made to another city's post.
public class Bollard : MonoBehaviour
{
    public static readonly List<Bollard> All = new();
    static readonly List<Bollard> unnumbered = new();

    public const int FirstNumbered = 10000;

    public Vector3 Top => transform.position + Vector3.up * above;
    [Tooltip("How far above the post's own place its head is (m).")]
    public float above;

    public int numbered = -1;

    public int Index => numbered >= 0 ? numbered : unnumbered.IndexOf(this);

    public const float SamePostWithin = 2f;

    public bool standIn;

    public static Bollard At(int index, Vector3 top)
    {
        if (index < FirstNumbered) return At(index);
        if (top == Vector3.zero) return null;
        Bollard laid = null, kept = null;
        foreach (var b in All)
        {
            if (b == null || b.numbered != index || (b.Top - top).sqrMagnitude > SamePostWithin * SamePostWithin) continue;
            if (b.standIn) kept ??= b;
            else laid ??= b;
        }
        if (laid != null || kept != null || !Application.isPlaying) return laid ?? kept;
        var go = new GameObject("Quay post " + index + " kept by its place");
        go.SetActive(false);
        go.transform.position = top;
        kept = go.AddComponent<Bollard>();
        kept.numbered = index;
        kept.standIn = true;
        go.SetActive(true);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "POST {0} kept by its place ({1:0.0}, {2:0.0}, {3:0.0}): its city is not laid here", index, top.x, top.y, top.z));
        return kept;
    }

    public static Bollard At(int index)
    {
        if (index >= FirstNumbered) return All.Find(b => b.numbered == index);
        return index >= 0 && index < unnumbered.Count ? unnumbered[index] : null;
    }

    void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
        if (numbered < 0 && !unnumbered.Contains(this)) unnumbered.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
        unnumbered.Remove(this);
    }
}
