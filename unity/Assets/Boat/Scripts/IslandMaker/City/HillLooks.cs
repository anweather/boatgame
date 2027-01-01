// What ties a city to the hill it stands on (707, -city-on-its-hill, off): the walls either side of its great stair, the walls that hold its terraces, the yards between its houses, what stands on its roofs and on its long walls, and the trodden ground by its quay. A kit that names its HillLooks (KitCity.hill, the bird cliffs' alone) is tied; without the switch nothing of this is asked. The looks are few, and those the city's houses are drawn in already, so that no tile of the city is drawn more often for it.
public sealed class HillLooks
{
    public const string Flag = "-city-on-its-hill";

    public string cheek, cap, worn, tread, pole, board, cloth, rope;
    public string[] walls;

    public static bool On => CommandLine.Has(Flag);

    public static HillLooks Of(CityPlan plan) => On && plan?.theme != null && plan.rock ? CityThemes.KitOf(plan.theme)?.hill : null;

    public System.Func<HillThing, int, (KitRecipe piece, UnityEngine.Vector3 stops)> thing;
    public System.Func<string, bool> longWalled = _ => false, openBefore = _ => false;
}

public enum HillThing { Hut, Rack, Frame, Sacks, Cistern, Nets, Boulders, Coils, Boat, BoatOver }
