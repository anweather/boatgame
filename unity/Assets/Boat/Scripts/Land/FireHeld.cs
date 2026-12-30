// Whose common fire lights the ground now: the ground knows one great fire at a time (FireLights.VillageFire), the home village's own unless another place has taken it. Each place says for itself, every frame, whether its fire may have it and how far it is from the eye, and is told whether it has it: the nearest one's. A place that wants it no more says nothing of the others, so that two islands standing at once do not put out each other's fire.
public static class FireHeld
{
    sealed class Now
    {
        public object by;
        public float away;
    }

    static readonly Now now = new();

    public static bool Elsewhere => now.by != null;

    public static bool By(object place, bool wants, float metres = 0f)
    {
        bool mine = now.by == place;
        if (!wants)
        {
            if (mine) now.by = null;
            return false;
        }
        if (!mine && now.by != null && metres >= now.away) return false;
        (now.by, now.away) = (place, metres);
        return true;
    }

    public static void Forget() => now.by = null;
}
