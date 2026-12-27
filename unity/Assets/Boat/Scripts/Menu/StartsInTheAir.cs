using UnityEngine;

// A start file that begins flying (-in-the-air, for a look at the islands from above): once the save is laid and the picture has cleared, the player flies from where the save has them, as by both sticks clicked together, which also ends it.
public sealed class StartsInTheAir : MonoBehaviour
{
    public const string Flag = "-in-the-air";

    PauseMenu menu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (CommandLine.Has(Flag)) new GameObject("Starts in the air").AddComponent<StartsInTheAir>();
    }

    void Update()
    {
        using var cost = Cost.Of("StartsInTheAir.Update");
        if (menu == null) menu = FindFirstObjectByType<PauseMenu>();
        var s = Sailor.Mine;
        if (menu == null || menu.LoadingSave || s == null || s.Flying) return;
        s.Fly(true);
        Destroy(gameObject);
    }
}
