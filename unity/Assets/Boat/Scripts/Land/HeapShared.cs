using UnityEngine;

// A sandcastle's heap as the host shares it (B99, R47, from Sandcastles): its id, place, height, turn, how far it has sunk, and whether it is a castle and was poured; equal to the bit, made from and into the book's Heap.
public struct HeapShared : System.IEquatable<HeapShared>
{
    public int id;
    public Vector3 at;
    public float height, yaw, sunk;
    public bool castle, poured;

    public bool Equals(HeapShared o) => id == o.id && at == o.at && height == o.height && yaw == o.yaw && sunk == o.sunk && castle == o.castle && poured == o.poured;

    public static HeapShared Of(in Heap h) => new() { id = h.id, at = h.at, height = h.height, yaw = h.yaw, sunk = h.sunk, castle = h.castle, poured = h.poured };

    public Heap Heap => new() { id = id, at = at, height = height, yaw = yaw, sunk = sunk, castle = castle, poured = poured };
}
