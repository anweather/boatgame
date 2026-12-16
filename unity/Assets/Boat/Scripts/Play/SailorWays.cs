using System.Linq;
using UnityEngine;

public partial class Sailor
{
    readonly struct Frame
    {
        public readonly Vector2 move;
        public readonly bool[] hand;
        public readonly bool took, jump, rest, up, down;

        public Frame(Vector2 move, bool[] hand, bool took, bool jump, bool rest, bool up, bool down)
        {
            this.move = move;
            this.hand = hand;
            this.took = took;
            this.jump = jump;
            this.rest = rest;
            this.up = up;
            this.down = down;
        }
    }

    abstract class WayOfBeing
    {
        public readonly string CostName;
        protected WayOfBeing() => CostName = "Sailor." + GetType().Name;
        public abstract int Order { get; }
        public abstract bool Takes(Sailor s, in Frame f);
        public virtual bool Places(Sailor s, Vector3 headBack) => false;
    }

    static readonly WayOfBeing[] Ways = typeof(Sailor).GetNestedTypes(System.Reflection.BindingFlags.NonPublic)
        .Where(t => t.IsSubclassOf(typeof(WayOfBeing)) && !t.IsAbstract)
        .Select(t => (WayOfBeing)System.Activator.CreateInstance(t, true))
        .OrderBy(w => w.Order)
        .ToArray();
}
