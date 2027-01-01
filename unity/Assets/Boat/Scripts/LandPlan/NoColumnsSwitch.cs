// Whether the islands' cliffs stand without columns (618, the user: "too much vertical symmetry"): -no-columns beside -broken-cliffs and -cliffs-in-layers, off by default; each kind's page of layers then gives way to the same rock broken in leaning masses (LayerPage.WithoutColumns, RockMasses). With the word somewhere after it one island in Seldom of the kind that was all organ pipes keeps them, leaning and broken (LayerPage.LeaningPipes): a proposal. Without the switch nothing of it is asked or compiled in.
using System;

public static class NoColumnsSwitch
{
    public const string Asked = "-no-columns", Somewhere = "somewhere";
    public const int Seldom = 12;

    public static bool OnIn(string[] args) => args != null && Array.IndexOf(args, Asked) >= 0;

    static bool SomewhereIn(string[] args) => Array.IndexOf(args, Asked) is var at && at >= 0 && at + 1 < args.Length && args[at + 1] == Somewhere;

    public static LayerPage PageFor(LayerPage page, int seed, string[] args) => page == null || !OnIn(args) ? page : page == LayerPage.OrganPipes && SomewhereIn(args) && Keeps(seed) ? LayerPage.LeaningPipes : page.WithoutColumns;

    public static bool Keeps(int seed) => StoneLayers.Hash(seed, 618, 0) % Seldom == 0;
}
