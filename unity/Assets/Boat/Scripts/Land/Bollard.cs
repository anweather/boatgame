using System.Collections.Generic;
using UnityEngine;

// A post on the dock a boat's painter can be made fast to (B03; GLOSSARY: bollard). The village builds
// them in the same order on every machine, so a post's place among the unnumbered ones is the same everywhere:
// that is how a session and a save name the post a boat is tied to. A great city's quay posts (C75) are laid
// with their city and carry a number of their own (FirstNumbered and up, the same on every machine that lays it),
// so a city laid or let go never moves the village's numbers.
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
