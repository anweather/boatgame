// Which of home's evenings is whose (brief 598; -first-evening, -last-boat, -somebody-comes): the hens, old Neth's late boat and somebody put ashore by the raft all want the first evenings a crew is at home, and none is to hold two or stand empty while one still waits. The hens have the first, the boat the next, and after that whichever has had none yet or had its own longer ago. Somebody who comes ashore at home by dusk has that evening with whoever they came to see, and so has somebody still on the way home, until Others. From Others on whoever is not in turn may begin in the place of one that has not come, for a crew by the fire hears nothing of the hen pole and one by the pole sees no boat. What is under way by day is no evening's.
public enum EveningOf { Nobodys, Hens, Boat, Ashore }

public static class WhoseEvening
{
    public const float Dusk = 18f, Others = 20.6f;

    public static bool HensWait(HensOutSaid hens) => hens.evening == HensEvening.Not || hens.evening == HensEvening.Over && hens.brought == 0;

    public static bool May(EveningOf who, int day, float hour, double hoursAWorldSecond, double world, HensOutSaid hens, LastBoatSaid boat, PassengerTold along)
    {
        var whose = Taken(day, hour, hoursAWorldSecond, world, hens, boat, along);
        if (whose != EveningOf.Nobodys) return whose == who;
        var turn = Turn(day, hens, boat);
        return turn == who || hour >= Others && Waits(who, day, hens, boat);
    }

    public static bool May(EveningOf who, int day, float hour, double world) =>
        May(who, day, hour, 24.0 / Pace.Settings.DaySeconds, world, FirstEvening.On ? HensKept.Now.said : null, LastBoatSwitch.On ? LastBoatKept.Now.said : null, PassengersKept.Now.on ? PassengersKept.Now.told : null);

    public static double? OthersSince(int day, float hour, double hoursAWorldSecond, double world, HensOutSaid hens, LastBoatSaid boat, PassengerTold along)
    {
        if (hour < Dusk) return null;
        switch (Taken(day, hour, hoursAWorldSecond, world, hens, boat, along))
        {
            case EveningOf.Hens: return hens.since;
            case EveningOf.Ashore: return Landed(day, hour, hoursAWorldSecond, world, along);
            default: return null;
        }
    }

    public static double? OthersSince(int day, float hour, double world) =>
        OthersSince(day, hour, 24.0 / Pace.Settings.DaySeconds, world, FirstEvening.On ? HensKept.Now.said : null, LastBoatSwitch.On ? LastBoatKept.Now.said : null, PassengersKept.Now.on ? PassengersKept.Now.told : null);

    public static bool Boats(int day, HensOutSaid hens, LastBoatSaid boat) => (hens == null || hens.evening == HensEvening.Not || hens.day != day) && Turn(day, hens, boat) == EveningOf.Boat;

    public static bool Boats(int day, LastBoatSaid boat) => Boats(day, FirstEvening.On ? HensOutSaid.Read(HensKept.Now.Saved) : null, boat);

    public static bool UnderWay => HensKept.Now.said.Shown || LastBoatKept.Now.said.Out;

    static bool Waits(EveningOf who, int day, HensOutSaid hens, LastBoatSaid boat) => who switch
    {
        EveningOf.Hens => hens != null && HensWait(hens),
        EveningOf.Boat => boat != null && LastBoat.Due(boat, day),
        _ => false,
    };

    public static EveningOf Taken(int day, float hour, double hoursAWorldSecond, double world, HensOutSaid hens, LastBoatSaid boat, PassengerTold along)
    {
        if (hens != null && hens.evening != HensEvening.Not && hens.day == day) return EveningOf.Hens;
        if (boat != null && boat.evening != LastEvening.Not && boat.day == day) return EveningOf.Boat;
        return along != null && SomebodyLands(day, hour, hoursAWorldSecond, world, along) ? EveningOf.Ashore : EveningOf.Nobodys;
    }

    static bool SomebodyLands(int day, float hour, double hoursAWorldSecond, double world, PassengerTold along)
    {
        for (int who = 0; who < along.all.Length; who++)
            if (along.all[who].Along && along.Toward(who) == PassengerShores.Home && hour < Others) return true;
        return Landed(day, hour, hoursAWorldSecond, world, along) != null;
    }

    static double? Landed(int day, float hour, double hoursAWorldSecond, double world, PassengerTold along)
    {
        double? first = null;
        for (int who = 0; who < along.all.Length; who++)
        {
            var one = along.all[who];
            if (one.shore != PassengerShores.Home || one.cameOn != day) continue;
            if (one.at != PassengerIs.ComesAshore && (one.at != along.Rests(who) || hour - (world - one.since) * hoursAWorldSecond < Dusk)) continue;
            first = first is { } known ? System.Math.Min(known, one.since) : one.since;
        }
        return first;
    }

    public static EveningOf Turn(int day, HensOutSaid hens, LastBoatSaid boat)
    {
        bool pole = Waits(EveningOf.Hens, day, hens, boat), late = Waits(EveningOf.Boat, day, hens, boat);
        if (!pole || !late) return pole ? EveningOf.Hens : late ? EveningOf.Boat : EveningOf.Nobodys;
        return hens.evening == HensEvening.Not ? EveningOf.Hens : boat.evening == LastEvening.Not || boat.day < hens.day ? EveningOf.Boat : EveningOf.Hens;
    }
}
