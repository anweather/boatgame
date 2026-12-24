// Who a parcel between the two villages goes between (#1728): one of the four who have family over the water, and theirs, the weaver and her sister who rakes the salt, the old net-mender and his brother who ties the knots, the young fisher who sings and his brother who grows the flax, the reef fisher and her sister on the other reef. Which of them it is on a day is a sum of the seed, the village that sends it and the day it was hung (D2), so every machine and every load names the same two.
public static class ParcelKin
{
    const int Salt = 1728;

    static readonly (int home, int near)[] Families =
    {
        (HomeCast.Nek, NearVillageFolk.Vaea), (HomeCast.Famer, NearVillageFolk.Isako), (HomeCast.Rar, NearVillageFolk.Hano), (HomeCast.Zenogok, NearVillageFolk.Sina),
    };

    public static (int from, int to) Of(int worldSeed, Ask ask)
    {
        var (home, near) = Families[(int)(Seeded.Unit(worldSeed, ask.giver, GameDayOf(ask), Salt) * Families.Length) % Families.Length];
        return ask.giver == HomeSea.Home ? (home, near) : (near, home);
    }

    static int GameDayOf(Ask ask) => (int)System.Math.Floor(GameDay.Of(ask.offered) + 0.5);

    public static int VillageOf(int place) => place == HomeSea.Home ? LiveVillage.HomeNumber : LiveVillage.NearNumber;
}
