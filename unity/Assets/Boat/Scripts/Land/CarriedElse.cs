// What the player has in both hands that is none of the loose things (the old one's chair in the hollow, -the-chair; and one's own breastbone in the city under the sea, -the-third-note, where nothing is in the hand): whoever keeps such a thing says here that this player's hands are full of it, how many metres a second one goes with it, and where each player's hands are on it, their own and a friend's; the sailor and the loose things ask. It may also pull at one's feet (Steps), sit one down and keep one sitting, put one's feet where no ground is (stands), move the eyes a little (eyes), and tie a thread round a wrist (Wears): the rope of the city above the clouds does (-hold-the-rope). A thing of this kind may also be in one hand only (Fills: the coal of -between-two). Nobody having said anything, nothing is asked.
using UnityEngine;

public sealed class CarriedElse
{
    public readonly struct Grip
    {
        public readonly Vector3 on, along;
        public readonly float round;

        public Grip(Vector3 on, Vector3 along, float round)
        {
            this.on = on;
            this.along = along;
            this.round = round;
        }
    }

    public static readonly CarriedElse Now = new();

    public bool Both { get; private set; }

    readonly bool[] one = new bool[2];

    public bool In(int hand) => Both || one[hand];

    public bool Any => Both || one[0] || one[1];

    public void Fills(int hand, bool full) => one[hand] = full;

    float goes;

    public float Share(float walks) => Both ? Mathf.Min(1f, goes / Mathf.Max(walks, 0.01f)) : 1f;

    readonly System.Collections.Generic.List<System.Func<int, int, Grip?>> all = new();

    public void Holds(System.Func<int, int, Grip?> says) => all.Add(says);

    public void Lets(System.Func<int, int, Grip?> says) => all.Remove(says);

    public Grip? Of(int who, int hand)
    {
        foreach (var says in all) if (says(who, hand) is { } grip) return grip;
        return null;
    }

    public System.Func<Vector3, float, Vector3> Steps;

    public System.Func<int, float> Wears;

    public Vector3? stands;

    public Vector3 eyes, wants;

    public bool sitsDown, staysSeated;

    public Vector3 Stepped(Vector3 step, float dt) => Both && Steps != null ? Steps(step, dt) : step;

    public bool Sits(bool pressed, bool seated) => pressed || sitsDown && !seated;

    public bool Walks(bool walking) => walking && !sitsDown && !staysSeated;

    public void Carries(bool both, float metresASecond) => (Both, goes) = (both, metresASecond);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Forget()
    {
        Now.all.Clear();
        Now.one[0] = Now.one[1] = false;
        Now.Unties();
    }

    public void Unties()
    {
        Steps = null;
        Wears = null;
        stands = null;
        eyes = wants = Vector3.zero;
        sitsDown = staysSeated = false;
        Carries(false, 0f);
    }
}
