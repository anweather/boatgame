using UnityEngine;

// One thing of a place that moves in the wind or is moved by people, said by the place (MadePlace.stirs) for whoever draws it: the piece of the plan by its name, how it moves (a bridge that sways, a net that bellies between its poles, a cloth hung from its upper edge, a kite with its line, a line slung over a gap, a ferry chair that goes to and fro), the two points it is held between, how much, and how high or long it is.
public readonly struct PlaceStir
{
    public readonly string piece, kind;
    public readonly Vector3 from, to;
    public readonly float much, high;

    public PlaceStir(string piece, string kind, Vector3 from, Vector3 to, float much, float high)
    {
        this.piece = piece;
        this.kind = kind;
        this.from = from;
        this.to = to;
        this.much = much;
        this.high = high;
    }
}
