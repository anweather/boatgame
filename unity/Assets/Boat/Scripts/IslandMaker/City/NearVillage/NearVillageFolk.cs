using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The near village's twelve by name: whose home, what each does and who of theirs lives in the home village; and where each is and at what at three times of a day, in the village's own frame (as HomeVillageFolk). At noon a raft is coming in: the children are at the water already, two gleaners wave it through the gap. At dusk they are round the fire under the web, and two see a crew off.
public readonly struct NearPerson
{
    public readonly int hut;
    public readonly string name, trade, kin, cloth;
    public readonly float tall;
    public readonly bool old;

    public NearPerson(int hut, string name, float tall, string cloth, string trade, string kin, bool old = false)
    {
        this.hut = hut;
        this.name = name;
        this.tall = tall;
        this.cloth = cloth;
        this.trade = trade;
        this.kin = kin;
        this.old = old;
    }
}

public readonly struct NearPlace
{
    public readonly int who;
    public readonly Vector2 at;
    public readonly float up, turn;
    public readonly PersonPose pose;
    public readonly bool wades;
    public readonly string what;

    public NearPlace(int who, float u, float v, float up, float turn, PersonPose pose, string what, bool wades = false)
    {
        this.who = who;
        at = new Vector2(u, v);
        this.up = up;
        this.turn = turn;
        this.pose = pose;
        this.what = what;
        this.wades = wades;
    }
}

public static class NearVillageFolk
{
    public const int Vaea = 0, Tovi = 1, Lise = 2, Pono = 3, Hano = 4, Meri = 5, Keo = 6, Ruma = 7, Isako = 8, Sina = 9, Fetu = 10, Maru = 11;

    public static readonly NearPerson[] People =
    {
        new(NearVillage.Salters, "Vaea", 1.66f, CityLooks.SaltWhite, "rakes the salt and says when a pan is ready", "the home village's weaver is Vaea's sister, and the weaver's mother the mother of both"),
        new(NearVillage.Salters, "Tovi", 1.72f, CityLooks.FlaxBlue, "lifts the sea into the pans with the dip", "none at home"),
        new(NearVillage.Salters, "Lise", 1.24f, CityLooks.Saffron, "nine; keeps the birds off the white pans and hangs salt crystals in the light", "a grandmother and an aunt at home, by Vaea"),
        new(NearVillage.Salters, "Pono", 1.0f, CityLooks.Linen, "five; helps", "as Lise"),
        new(NearVillage.FlaxGrowers, "Hano", 1.74f, CityLooks.LeafDeep, "sows, pulls and stooks the flax", "the elder of the two young fishers at home is Hano's younger sibling"),
        new(NearVillage.FlaxGrowers, "Meri", 1.63f, CityLooks.FlaxBlue, "dries, breaks and combs it, and grows the food", "none at home"),
        new(NearVillage.FlaxGrowers, "Keo", 1.16f, CityLooks.FlameDeep, "seven; wants to be a raft's crew", "an uncle or aunt at home among the young fishers, by Hano"),
        new(NearVillage.RopeMaker, "Ruma", 1.7f, CityLooks.FlameDeep, "makes the rope, walking backward sixty metres at a time", "the old net-mender at home is Ruma's uncle"),
        new(NearVillage.RopeMaker, "Isako", 1.6f, CityLooks.Pandanus, "Ruma's father; turns the wheel and ties the knots nobody else can", "the old net-mender at home is Isako's brother; neither can make the crossing now", true),
        new(NearVillage.Gleaners, "Sina", 1.62f, CityLooks.Coral, "walks the reef for crabs and shellfish; first to see a sail", "grew up in the reef fishers' hut at home, a sister of the family there"),
        new(NearVillage.Gleaners, "Fetu", 1.76f, CityLooks.Indigo, "walks the reef; lights the fish's lamp at dusk", "none at home"),
        new(NearVillage.StallKeeper, "Maru", 1.68f, CityLooks.Saffron, "keeps the stall, the board and the hammock house", "none anywhere anyone has heard of: came in through the gap alone on a raft nobody here had built"),
    };

    static readonly NearPlace[] Dawn =
    {
        new(Vaea, -32.6f, -6.4f, 0f, 160f, PersonPose.Work, "raking the night's salt"),
        new(Tovi, -36.4f, 22.6f, 0f, 55f, PersonPose.Reach, "at the dip"),
        new(Lise, -36.4f, 6f, 0f, 200f, PersonPose.Carry, "carrying a basket of salt down the middle way"),
        new(Pono, -21.4f, 6.3f, 0f, 130f, PersonPose.Squat, "at the foot of the steps"),
        new(Hano, 42.6f, -14.6f, 0f, 80f, PersonPose.Work, "pulling flax before the sun is on it"),
        new(Meri, 9.7f, 1f, 0f, 190f, PersonPose.Reach, "drawing water"),
        new(Keo, 24.2f, -3f, 0f, 120f, PersonPose.Carry, "carrying hanks to the rack"),
        new(Ruma, -4f, WalkV, 0f, 90f, PersonPose.Carry, "setting the strands on their posts"),
        new(Isako, 2.05f, -1.6f, 0.42f, 310f, PersonPose.Sit, "waking the fire"),
        new(Sina, 21.6f, 30.4f, 0f, 20f, PersonPose.Work, "pushing the canoe down"),
        new(Fetu, 19.6f, 29f, 0f, 30f, PersonPose.Carry, "with the pots"),
        new(Maru, 6.4f, 12.9f, 0f, 270f, PersonPose.Stand, "opening the stall"),
    };

    const float WalkV = NearVillageMade.WalkV;

    static readonly NearPlace[] Noon =
    {
        new(Vaea, -32.2f, -6.6f, 0f, 20f, PersonPose.Wave, "looking up from the white pans"),
        new(Tovi, -36.4f, 22.6f, 0f, 55f, PersonPose.Reach, "at the dip"),
        new(Lise, 3.3f, 40.6f, 0f, 350f, PersonPose.Wave, "first at the water"),
        new(Pono, 1.6f, 38.2f, 0f, 10f, PersonPose.Run, "after Lise"),
        new(Hano, 47.6f, -9.4f, 0f, 320f, PersonPose.Carry, "with a sheaf, in the far flax"),
        new(Meri, 24.2f, -6.4f, 0f, 90f, PersonPose.Reach, "hanging hanks on the rack"),
        new(Keo, -3.4f, 41.2f, 0.0f, 15f, PersonPose.Wave, "up to the ankles, wanting to take the rope"),
        new(Ruma, -10.6f, WalkV - 0.7f, 0f, 90f, PersonPose.Work, "walking backward down the rope walk, paying out flax"),
        new(Isako, 20.6f, -31f, 0.42f, 270f, PersonPose.Sit, "turning the wheel"),
        new(Sina, 25.5f, 145.5f, 0f, 20f, PersonPose.Wave, "knee deep on the reef by the gap", true),
        new(Fetu, -27.6f, 147f, 0f, 200f, PersonPose.Work, "bent over a pool of the reef by the reef raft", true),
        new(Maru, 0.7f, 33.4f, 0f, 0f, PersonPose.Walk, "coming down under the fish to meet whoever it is"),
    };

    static readonly NearPlace[] Dusk =
    {
        new(Vaea, -1.75f, -1.95f, 0.4f, 45f, PersonPose.Sit, "on a log"),
        new(Tovi, 0.9f, -2.6f, 0f, 340f, PersonPose.Squat, "turning crabs on the fire's edge"),
        new(Lise, 2.5f, 39.6f, 0f, 0f, PersonPose.Wave, "seeing a crew off"),
        new(Pono, 1.5f, 38.6f, 0f, 5f, PersonPose.Wave, "with Lise"),
        new(Hano, 2.0f, 1.65f, 0.4f, 225f, PersonPose.Sit, "on a log"),
        new(Meri, 1.55f, 2.1f, 0.4f, 215f, PersonPose.Sit, "beside Hano"),
        new(Keo, -2.9f, 0.6f, 0f, 100f, PersonPose.Floor, "on a mat, not listening"),
        new(Ruma, 2.1f, -1.6f, 0.4f, 315f, PersonPose.Sit, "on a log, splicing"),
        new(Isako, -1.95f, 1.75f, 0.4f, 135f, PersonPose.Sit, "telling it again"),
        new(Sina, -2.4f, -1.3f, 0.4f, 50f, PersonPose.Sit, "on a log"),
        new(Fetu, 1.1f, 35.2f, 0f, 350f, PersonPose.Reach, "seeing to the fish's lamp"),
        new(Maru, 4.2f, 17.6f, 0f, 60f, PersonPose.Give, "showing the way to the hammocks"),
    };

    public static IReadOnlyList<NearPlace> At(PlaceHour hour) => hour switch { PlaceHour.Dawn => Dawn, PlaceHour.Noon => Noon, _ => Dusk };

    public static IEnumerable<PlacePerson> Placed(HomeVillagePlan plan, PlaceHour hour) => At(hour).Select(p =>
    {
        var who = People[p.who];
        var foot = plan.site.At(p.at.x, p.at.y);
        float ground = plan.Ground(foot);
        return new PlacePerson(new Vector3(foot.x, (p.wades ? ground : Mathf.Max(0f, ground)) + p.up, foot.y), p.turn + plan.site.Facing, p.pose, p.who, who.tall, KitMesh.ColourOf(who.cloth), who.old);
    });
}
