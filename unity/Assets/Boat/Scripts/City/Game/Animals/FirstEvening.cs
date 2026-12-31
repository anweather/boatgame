// The first evening for two (-first-evening, off; docs/work/reviews/first-evening-for-two): once it is dark at home and a crew is about, the boatwrights' hen pole slips and their three hens are out in the dark (HensOut). It wants the home village's people and animals (-people, -village-animals). Every player in a crew must start with the same.
public static class FirstEvening
{
    public const string Flag = "-first-evening";

    public static readonly bool On = CommandLine.Has(Flag);
}
