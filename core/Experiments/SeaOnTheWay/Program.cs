// What a crew has to look at and to choose about on every passage of its first three hours (docs/work/reviews/sea-on-the-way). `sea-on-the-way sail <folder> <world> <crew>` plays one crew by the first hour's own program (Walk) and writes each of its passages down, ten seconds of the world at a time; `sea-on-the-way whales <folder> <whales> <world>` finds the whales they meet; `sea-on-the-way strips <folder> <whales> <out>` reads both and prints a strip a passage, before and after, with the longest empty stretches; `sea-on-the-way shown <whales> <out>` writes the map and the views the pictures are drawn from; `sea-on-the-way cost` counts what lies near a boat and how long the making takes; `sea-on-the-way white <world>` counts the waves the white water sums; `sea-on-the-way fisher <the repository>` writes the fisher's file (SeaFolk) from the people's.
using System;

public static class Program
{
    public static int Main(string[] args)
    {
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        SeaInPlay.Begins();
        switch (args[0])
        {
            case "sail": Sailings.Write(args[1], int.Parse(args[2]), args[3]); return 0;
            case "whales": WhalesMet.Write(args[1], args[2], int.Parse(args[3])); return 0;
            case "strips": Strips.Print(args[1], args[2], args[3]); return 0;
            case "shown": Shown.Print(args[1], args[2]); return 0;
            case "cost": SeaCost.Print(); return 0;
            case "make": SeaCost.Make(int.Parse(args[1])); return 0;
            case "white": SeaCost.White(int.Parse(args[1])); return 0;
            case "fisher": FisherPacked.Write(args[1]); return 0;
            default: return 1;
        }
    }
}
