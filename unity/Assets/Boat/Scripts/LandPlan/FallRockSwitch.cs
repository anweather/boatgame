// Whether the valley's walls and the cliffs of sandstone and moor islands wear the great fall's rock (654, FallBeds): -fall-rock, off; it needs -broken-cliffs and -cliffs-in-layers. Without it neither its shape nor its paint is asked for, and no island moves by a bit.
public static class FallRockSwitch
{
    public const string Asked = "-fall-rock";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
