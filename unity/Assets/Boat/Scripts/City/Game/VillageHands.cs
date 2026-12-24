using System.Collections.Generic;
using UnityEngine;

// What the home village's people have in their hands for the crew (#1567), between the talk, which poses them, and the trade, which knows what they ask and draws it: who asks what (Asked, filled by the trade), the palms held out this frame on this machine with where they are and which way is up (Out), where somebody stands who could be handed a thing or a coin (Stands), and what came of a hand's deed, for the talk to say (Told). Folk is the village's people of the day once they are made.
public static class VillageHands
{
    public readonly struct Palm
    {
        public readonly Vector3 at, up, ahead;
        public readonly bool pays;

        public Palm(Vector3 at, Vector3 up, Vector3 ahead, bool pays)
        {
            this.at = at;
            this.up = up;
            this.ahead = ahead;
            this.pays = pays;
        }
    }

    public const float HandUp = 1.02f, HandAhead = 0.3f;

    public static System.Func<int, Ask> Asked;
    public static System.Func<int, Vector3?> Stands;
    public static Folk Folk;
    public static readonly Dictionary<int, Palm> Out = new();
    public static readonly Queue<(int person, int to, TalkKind kind)> Told = new();

    public static void Tell(int person, int to, TalkKind kind)
    {
        if (Told.Count < 64) Told.Enqueue((person, to, kind));
    }

    public static void Forgotten()
    {
        Folk = null;
        Stands = null;
        Out.Clear();
        Told.Clear();
    }
}
