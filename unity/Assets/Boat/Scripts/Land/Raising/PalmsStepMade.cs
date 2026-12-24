using System.Collections.Generic;

// An island's palms (the palm groves), the half the core holds: where they stand, placed from the island's plan and the world's seed, and the shade they cast; their shapes, solid trunks and drawing are PalmsStep.cs.
public sealed partial class PalmsStep : RaisingStep
{
    public sealed partial class Made
    {
        public List<PalmGroves.Palm> palms;
        readonly object placing = new();
        List<PalmGroves.Palm> placed;

        internal List<PalmGroves.Palm> Placed(RaisedIsland island)
        {
            lock (placing) return placed ??= Laid(island.plan, island.worldSeed);
        }

        static List<PalmGroves.Palm> Laid(IslandPlan plan, int worldSeed)
        {
            if (!WorkKept.On || plan.Grown == null) return PalmGroves.Place(plan, worldSeed);
            var print = WorkKept.Print("home's palms", plan);
            print.Add(worldSeed);
            string said = print.Said();
            PalmGroves.Palm[] all = null;
            if (WorkKept.Read(said, r => all = r.Take<PalmGroves.Palm>())) return new List<PalmGroves.Palm>(all);
            all = PalmGroves.Place(plan, worldSeed).ToArray();
            WorkKept.Write(said, w => w.Put(all));
            return new List<PalmGroves.Palm>(all);
        }
    }

    public const int PalmsAFrame = 40;

    public const int SolidPalms = 1;

    public override int MakeOrder => 10;
    public override bool MadeFromThePlanAlone => true;
    public override int RaiseOrder => 90;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        var palms = new List<PalmGroves.Palm>(island.Of<Made>().Placed(island));
        island.Of<Made>().palms = palms;
        foreach (var p in palms) island.standing.Add(p.Foot);
        HomePlaces.OffThePlaces(island.plan, palms, p => p.Foot, _ => 0f);
        if (IslandPlantsStep.Home(island.plan)) HomePlanted.Thinned(island.plan, palms);
        island.shade = PalmPlan.Map(PalmGroves.Shade(palms));
    }
}
