// A city kind (the user, 2026-12-03, "A city kind composes seven parts"; docs/design/studies/city-kind/): one short record naming the seven parts a great city is made of, each by its part's id, and holding only who and where the kind is and the keepsake it gives a crew's ship (ShipMade and the small thing that lies on its shore for a hand to take home (lying, FarFinds, where it has one).Keepsakes); each part keeps its own data in its own module, and the catalog (CityKinds) joins them.
public enum CityKindPart
{
    Plan,
    Kit,
    Ground,
    Hinterland,
    People,
    Night,
    Voice,
}

public sealed class CityKind
{
    public static readonly CityKindPart[] Parts = (CityKindPart[])System.Enum.GetValues(typeof(CityKindPart));

    public readonly string id, name, home, plan, kit, ground, hinterland, people, night, voice, keepsake, cloth, lying;

    public CityKind(string id, string name, string home, string plan, string kit, string ground, string hinterland, string people, string night, string voice, string keepsake, string cloth, string lying = null)
    {
        this.id = id;
        this.name = name;
        this.home = home;
        this.plan = plan;
        this.kit = kit;
        this.ground = ground;
        this.hinterland = hinterland;
        this.people = people;
        this.night = night;
        this.voice = voice;
        this.keepsake = keepsake;
        this.lying = lying;
        this.cloth = cloth;
    }

    public string Of(CityKindPart part) => part switch
    {
        CityKindPart.Plan => plan,
        CityKindPart.Kit => kit,
        CityKindPart.Ground => ground,
        CityKindPart.Hinterland => hinterland,
        CityKindPart.People => people,
        CityKindPart.Night => night,
        _ => voice,
    };

    public static bool Shareable(CityKindPart part) => part == CityKindPart.Plan || part == CityKindPart.Ground;
}
