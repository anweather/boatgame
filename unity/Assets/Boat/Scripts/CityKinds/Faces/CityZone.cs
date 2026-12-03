// Where in a great city a building stands by what it is for (C30; C104 moved it here, the city kind's words, from the plan's CityThemes): a kit names each type's zone in its needs (IKit), the plan lays plots by it and the people read it; a type's zone is its role's (CityZones.ByRole) unless its kit says otherwise.
public enum CityZone
{
    Waterfront,
    Market,
    Craft,
    Dwelling,
    Civic,
    Store,
    Garden,
}

public static class CityZones
{
    public static CityZone ByRole(BuildingRole role) => role switch
    {
        BuildingRole.House or BuildingRole.PoorHouse => CityZone.Dwelling,
        BuildingRole.Great or BuildingRole.Sacred => CityZone.Civic,
        BuildingRole.Shop => CityZone.Market,
        BuildingRole.Store => CityZone.Store,
        BuildingRole.Shipyard => CityZone.Waterfront,
        _ => CityZone.Craft,
    };
}
