// What lies on the way as the things half way are drawn: which of the six it is, that it has been used already so that no hand takes anything from it, whether its rock is bare and whether birds keep over it; and which of the few different shapes it wears, by its number.
public static class LaidLook
{
    public const int Shapes = 4, OwnFrom = 100;

    public static int ShapeOf(int number) => number % Shapes;

    public static int OwnOf(int number) => OwnFrom + 16 * ShapeOf(number);

    public static ThingMet Of(SeaOnTheWay.Laid l) => new()
    {
        thing = System.Array.IndexOf(HalfWay.Things, l.what switch { LaidThing.Gulls => HalfWay.Gulls, LaidThing.Mast => HalfWay.Mast, LaidThing.Fisher => HalfWay.Canoe, _ => HalfWay.Seals }),
        stage = ThingMet.Used,
        laid = l.number,
        bare = l.what is LaidThing.Rock or LaidThing.Arch,
        arch = l.what == LaidThing.Arch,
        fisher = l.what == LaidThing.Fisher,
        birds = l.birds,
        large = l.large,
        at = l.at,
        turn = l.turn,
    };
}
