// Whether a run begins on the made cay (-cay-made, off): the starting island in its own shape with the wreck, the camp somebody left and the raft's parts laid by CayPlan; without it the sandbank of before. Read before the first island is made; every player in a crew must start with the same, for its ground and trunks are solid.
public static class CaySwitch
{
    public const string Flag = "-cay-made";

    public static bool On(string[] args) => args != null && System.Array.IndexOf(args, Flag) >= 0;
}
