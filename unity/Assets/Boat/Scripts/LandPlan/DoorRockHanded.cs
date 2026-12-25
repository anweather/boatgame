// The Evening Door's broken rock handed to whoever raises its island (#1660, -evening-door-rock): the rock read from its file and the ground it belongs to, set as the Door itself is handed in (MadeIslands/EveningDoorHanded); an island whose ground is another's is answered with nothing.
public static class DoorRockHanded
{
    sealed class Held
    {
        public IMadeGround ground;
        public DoorRock rock;
    }

    static Held held;

    public static void HandIn(IMadeGround ground, DoorRock rock) => System.Threading.Volatile.Write(ref held, rock == null ? null : new Held { ground = ground, rock = rock });

    public static DoorRock Of(IslandPlan plan) => System.Threading.Volatile.Read(ref held) is { } h && plan.made != null && ReferenceEquals(plan.made, h.ground) ? h.rock : null;
}
