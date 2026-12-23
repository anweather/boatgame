using UnityEngine;

// The great creatures of the open sea as a thrown thing meets them (#1502): a harpoon's flight asks, each step, whether it struck one; the whales answer (Life/Whales) and are gone, the point shaken off, so the asker need name no whale. Unanswered, nothing is ever struck.
public static class GreatBacks
{
    public static System.Func<Vector3, Vector3, bool> Struck;

    public static bool Strikes(Vector3 from, Vector3 to) => Struck != null && Struck(from, to);
}
