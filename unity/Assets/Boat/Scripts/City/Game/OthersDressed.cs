using System.Collections.Generic;
using UnityEngine;

// The last plain figures of the game in clothes of their own (-city-clothes, #566): the yard's people round the ship on her slip in their city's (SlipFolk), and the ship's own hands at her lines in home's (ShipLook.HandsDrawn), all drawn with the towns' people (TownDressed), whose weather, rain and hour are said here too.
public static class OthersDressed
{
    const string Home = "home";
    const int YardFrom = 40000, ShipFrom = 50000;

    public static bool On => CityWardrobe.On;

    static readonly WeatherOnFolk weather = new();
    static readonly List<FolkAsked> nobody = new();
    static readonly PersonAct hauls = PersonActs.Of("hauling"), hammers = PersonActs.Of("hammering"), picks = PersonActs.Of("picking fruit, standing"), waves = PersonActs.Of("greeting, standing"), talks = PersonActs.Of("talking, standing"), listens = PersonActs.Of("listening, standing");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Fill()
    {
        ShipLook.HandsDrawn.by = On ? AtTheLines : null;
        TownDressed.Weather.felt = at => HollowInWorld.Instance != null && HollowInWorld.Within(at) ? default : weather.Felt(at);
        TownDressed.Weather.wind = () => weather.Wind;
        TownDressed.Weather.rains = at => HollowInWorld.Instance != null && HollowInWorld.Within(at) ? RainOver.None : RainWatch.Over(at);
        TownDressed.Weather.hour = at => SkyInScene.Handed is { Here: true } sky ? sky.HourAt(GameClock.World, new Vector2(at.x, at.z)) : TalkSettings.Default.HourAt(GameClock.World, World.Of(new Vector2(at.x, at.z)));
        TownDressed.Weather.seconds = hour => WalkedTime.Clock(hour) * (float)(TalkSettings.Default.daySeconds / 24.0);
    }

    static float Tall(int who) => Mathf.Lerp(1.58f, 1.8f, Seeded.Unit(who, 5668));

    static FolkAsked One(int who, string trade, Vector3 at, Quaternion turn, PersonAct act)
    {
        var ahead = turn * Vector3.forward;
        return new FolkAsked { who = who, at = at, heading = new Vector2(ahead.x, ahead.z), tall = Tall(who), age = PersonAge.Grown, stance = CityStance.Standing, trade = trade, act = act, keeps = true };
    }

    public static PersonAct Does(SlipDeed deed) => deed switch { SlipDeed.Work => hammers, SlipDeed.Reach => picks, SlipDeed.Give or SlipDeed.Wave => waves, _ => null };

    public static void AtTheSlip(string city, Transform yard, List<SlipHand> hands, bool speaks)
    {
        var drawn = TownDressed.For(city, yard, nobody);
        for (int i = 0; i < hands.Count; i++)
        {
            var hand = hands[i];
            bool wright = hand.trade == SlipFolk.Wright;
            var one = One(YardFrom + i, hand.trade, yard.TransformPoint(hand.at), yard.rotation * Quaternion.Euler(0f, hand.facing, 0f), wright && speaks ? talks : Does(hand.deed));
            if (hand.deed == SlipDeed.Carry) one.act = ActsInTown.On(TownHold.BeforeStanding, PersonThing.Bale);
            drawn.Ask(one, null);
        }
    }

    static void AtTheLines(ShipLook ship, int mast, Transform figure, ShipLineHands.Hand hand, float walked)
    {
        var one = One(ShipFrom + mast, "fisher", figure.position, figure.rotation, hand.doing switch { ShipLineHands.Doing.Hauling or ShipLineHands.Doing.Trimming => hauls, ShipLineHands.Doing.Walking => null, _ => listens });
        if (hand.doing == ShipLineHands.Doing.Walking) (one.stance, one.pace, one.gone) = (CityStance.Walking, ShipLineHands.WalkSpeed, walked);
        one.tipped = figure.rotation;
        TownDressed.For(Home, ship, nobody).Ask(one, null);
    }
}
