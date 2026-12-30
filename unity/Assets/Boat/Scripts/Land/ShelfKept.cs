using UnityEngine;

// What the parts of the game that may not name each other hand on of the crew's wall at home (-our-shelf): where it stands, for the hands (wall, LooseThings), what is known of it, for the day of home's people (book, ShelfVisits), where the hand and the head of one of them are (hand), where that hand is asked to go and what the eyes are on (asks), who of home is back from a voyage with the crew and from which shore, said by whoever took them along (cameHome), and what a save holds of it beside the things on it, each of which has its own line (says, ShelfBook.Saved; loaded, the text of a save that was opened, until the wall takes it). Empty with no wall, and then a save has no line of it.
public sealed class ShelfKept
{
    public readonly struct InHand
    {
        public readonly Vector3 palm, head;
        public readonly float turn;

        public InHand(Vector3 palm, Vector3 head, float turn) => (this.palm, this.head, this.turn) = (palm, head, turn);
    }

    public struct Asked
    {
        public Vector3 reaches;
        public Vector3? looks;
        public float much, hops;
        public bool empty;
    }

    public static readonly ShelfKept Now = new();

    public (Vector3 foot, Quaternion turn)? wall;
    public System.Func<ShelfBook> book;
    public System.Func<int, InHand?> hand;
    public System.Func<int, Vector3, bool, Asked?> asks;
    public System.Action<int, Vector2> cameHome;
    public System.Func<string> says;
    public string loaded;

    public string Saved => loaded ?? says?.Invoke() ?? "";

    public void Forget() => (wall, book, hand, asks, cameHome, says) = (null, null, null, null, null, null);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        Now.Forget();
        Now.loaded = null;
    }
}
