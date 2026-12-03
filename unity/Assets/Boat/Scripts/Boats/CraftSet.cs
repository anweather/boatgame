// A boat and every boat lashed to it (Boat.Craft), walked by foreach with no garbage (T84: the iterator it replaced made one each walk, several a physics step).
using System.Collections;
using System.Collections.Generic;

public readonly struct CraftSet : IEnumerable<Boat>
{
    readonly Boat root;

    public CraftSet(Boat root) { this.root = root; }

    public Enumerator GetEnumerator() => new Enumerator(root);
    IEnumerator<Boat> IEnumerable<Boat>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public struct Enumerator : IEnumerator<Boat>
    {
        readonly Boat root;
        int at;

        public Enumerator(Boat root) { this.root = root; at = -2; }

        public Boat Current => at < 0 ? root : root.Lashing.Lashed[at];
        object IEnumerator.Current => Current;
        public bool MoveNext() => ++at < root.Lashing.Lashed.Count;
        public void Reset() => at = -2;
        public void Dispose() { }
    }
}
