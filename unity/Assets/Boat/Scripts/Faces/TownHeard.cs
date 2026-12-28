using System.Collections.Generic;
using UnityEngine;

// A town that has sounds of its own, handed over by whoever lays it (CapTownInWorld) to the sound module that plays them (-town-sound), in the town's own metres: which town, where its corner stands in the world, its rooms (floor's middle, half its width and depth with its whole height between, its turn in degrees, its doors) and the great caps over it (the top's place and, last, how far each reaches). A place whose sounds come with more than the hour says so too: how far it is from a point along a way to anything solid (reach, from which its wind is worked out), how thick a cloud lies round a place (grey), how much of its hour of daylight there is and where that light lies (lit, light), how long ago its lift set off (gone) and how fast it goes (stirred); a cave says how a sound comes to the ears by its open ways (listens is told where they are, comes answers for a place: metres, dullness, what is left of it, and whence), how close its rock stands (close) and how its air goes (draught); a place under the sea says how much of the water's dulling lies on each ear (ears), for one clears before the other; what is not said is not asked. High over the sea or shut in the rock it says how much of the sea, of the wind all round and of the sky (rain, thunder) reaches the ears (outside), and what a step there falls on (under): rock, boards that lie on something, or boards with nothing under them, which answer hollow.
public sealed class TownHeard
{
    public sealed class Room
    {
        public Vector3 at, size;
        public float turn;
        public readonly List<Vector3> doors = new();
    }

    public enum Footing { Unsaid, Rock, Boards, OverNothing }

    public readonly struct Reaching
    {
        public readonly float sea, wind, sky;

        public Reaching(float sea, float wind, float sky)
        {
            this.sea = sea;
            this.wind = wind;
            this.sky = sky;
        }

        public static Reaching All => new(1f, 1f, 1f);
    }

    public static TownHeard Here { get; set; }

    public static Reaching Outside(Vector3 ear) => Here?.outside?.Invoke(ear) ?? Reaching.All;

    public static Footing Under(Vector3 feet) => Here?.under?.Invoke(feet) ?? Footing.Unsaid;

    public string town, list;
    public Vector3 corner, middle;
    public float within;
    public System.Func<Vector3, Vector3, float, float> reach;
    public System.Func<Vector3, float> grey, wind, close;
    public System.Func<Vector3, Vector3> draught;
    public System.Action<Vector3> listens;
    public System.Func<double[], double[]> comes;
    public System.Func<(float first, float second)?> ears;
    public System.Func<Vector3, Reaching?> outside;
    public System.Func<Vector3, Footing> under;
    public System.Func<float> lit, stirred;
    public System.Func<float?> gone;
    public System.Func<Vector3?> light;
    public System.Func<float> hour;
    public readonly List<Room> rooms = new();
    public readonly List<Vector4> canopies = new();
}
