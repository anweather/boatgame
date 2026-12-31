using System.Collections.Generic;
using UnityEngine;

// A great city of ships as its CityPlan carries it (#1794): where its pack is moored and how it was laid, which is all that is kept with the island; and the ships, the sections of deck and what hangs between them as bodies (ShipsMade), made again from that by whoever holds the recipe (ILandFirst.Ships). Every body keeps its own place and turn, and its parts are told in the body's own frame, so that it can be lifted and tilted alone; today each lies as on a calm. A body between two others (a plank, a brow, a line of lanterns) holds their names.
public sealed class ShipsAt
{
    public string kind;
    public int seed, smoke;
    public Vector2 at, east, south;
    public float swell, length;
    public Vector2[] ashore;
    public float[] ashoreUp;
}

public enum ShipBodyKind { Ship, Deck, Boat, Between, Dock }

public readonly struct ShipPart
{
    public readonly KitRecipe recipe;
    public readonly Vector3 corner;
    public readonly Quaternion turn;
    public readonly bool mirrored;

    public ShipPart(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored) => (this.recipe, this.corner, this.turn, this.mirrored) = (recipe, corner, turn, mirrored);
}

public sealed class ShipBody
{
    public string name, from, to;
    public ShipBodyKind kind;
    public Vector3 at;
    public Quaternion turn = Quaternion.identity;
    public CityPlot plot;
    public readonly List<ShipPart> parts = new();

    public bool GrownOver => kind == ShipBodyKind.Ship && plot == null;
}

public readonly struct ShipDeck
{
    public readonly Vector2 from, to;
    public readonly float half, up, upTo;

    public ShipDeck(Vector2 from, Vector2 to, float half, float up, float upTo) => (this.from, this.to, this.half, this.up, this.upTo) = (from, to, half, up, upTo);
}

public sealed class ShipsMade
{
    public System.Func<string, bool> met = _ => true;
    public System.Func<ShipBody, Vector3[], int[], bool> stepped = (_, _, _) => false;
    public string glows;
    public readonly List<ShipBody> bodies = new();
    public readonly List<ShipDeck> walked = new();
    public readonly List<(Vector3 at, bool great)> lamps = new();
    public readonly List<Vector3> bollards = new(), fires = new();
}
