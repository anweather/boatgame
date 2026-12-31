// Whether the heaps under an island's broken cliffs are real blocks on a slope of grit and soil (692): -real-heaps beside -broken-cliffs, off by default. Asked once as an island's rock is made (BrokenCliffs.stoned); the blocks are HeapBlocks. Without it the heap is the faceted ground it was and no block is asked for.
using System;

public static class HeapsSwitch
{
    public const string Asked = "-real-heaps";

    public static bool On => OnIn(CommandLine.Given);

    public static bool OnIn(string[] args) => args != null && Array.IndexOf(args, Asked) >= 0;
}
