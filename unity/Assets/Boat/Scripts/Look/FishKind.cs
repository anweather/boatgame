using UnityEngine;

// A kind of fish (D14): its size, how many swim together and how fast, its colours, and whether it hunts; the shoals (Life/Shoal.cs) and the fish's shapes (FishShape) read it.
public sealed class FishKind
{
    public string name;
    public bool hunter;
    [Tooltip("Nose to tail (m), how many swim together, and how far apart they keep (m).")]
    public float length;
    public int count;
    public float apart;
    [Tooltip("Cruising and fleeing (or striking) speeds (m/s).")]
    public float cruise, burst;
    [Tooltip("Whether its school streams as one body (Schooling), and how strongly each fish matches its neighbours' heading (1/s); a kind that does not stream hovers about its patch.")]
    public bool streams;
    public float align;
    public Color back, belly;

    public static readonly FishKind Bait = new()
    {
        name = "baitfish",
        length = 0.14f,
        count = 90,
        apart = 0.3f,
        cruise = 0.9f,
        burst = 4.5f,
        streams = true,
        align = 1.5f,
        back = new Color(0.16f, 0.3f, 0.36f),
        belly = new Color(0.82f, 0.88f, 0.9f),
    };
    public static readonly FishKind Reef = new()
    {
        name = "reef fish",
        length = 0.22f,
        count = 36,
        apart = 0.55f,
        cruise = 0.5f,
        burst = 3.2f,
        streams = true,
        align = 0.7f,
        back = new Color(0.75f, 0.6f, 0.12f),
        belly = new Color(0.95f, 0.9f, 0.6f),
    };
    public static readonly FishKind Damsel = new()
    {
        name = "damselfish",
        length = 0.09f,
        count = 16,
        apart = 0.22f,
        cruise = 0.35f,
        burst = 2.6f,
        back = new Color(0.1f, 0.35f, 0.85f),
        belly = new Color(0.45f, 0.75f, 0.95f),
    };
    public static readonly FishKind Parrot = new()
    {
        name = "parrotfish",
        length = 0.42f,
        count = 5,
        apart = 1.1f,
        cruise = 0.45f,
        burst = 3f,
        streams = true,
        align = 0.3f,
        back = new Color(0.1f, 0.55f, 0.5f),
        belly = new Color(0.85f, 0.55f, 0.6f),
    };
    public static readonly FishKind Jack = new()
    {
        name = "jack",
        hunter = true,
        length = 0.8f,
        count = 4,
        apart = 1.6f,
        cruise = 1.4f,
        burst = 7f,
        back = new Color(0.2f, 0.26f, 0.3f),
        belly = new Color(0.7f, 0.74f, 0.72f),
    };
    public static readonly FishKind Shark = new()
    {
        name = "shark",
        hunter = true,
        length = 2.4f,
        count = 1,
        apart = 4f,
        cruise = 1.1f,
        burst = 6f,
        back = new Color(0.27f, 0.3f, 0.32f),
        belly = new Color(0.78f, 0.8f, 0.8f),
    };

    public static readonly FishKind[] All = { Bait, Reef, Damsel, Parrot, Jack, Shark };
}
