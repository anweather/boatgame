// What a save keeps of the raft: where she lies, her sail, mast, cloth and rudder, her spare, her tie and her anchor, the water in her and the sand she lies on. Whoever writes the save hands it here; a load lays her first (the start's or the sea's to say where) and then has her fitted out as she was.
public static class RaftSaved
{
    public static void Into(SaveGame save, Boat raft)
    {
        save.raftThere = !raft.Stowed;
        (save.raftAt, save.raftTurn) = (raft.transform.position, raft.transform.rotation);
        if (raft.Sail != null) (save.sailSet, save.sheet) = (raft.Sail.set, raft.Sail.sheet);
        if (raft.Rudder != null) save.rudder = raft.Rudder.set;
        (save.mastBroken, save.raftCloth, save.spareGone) = (raft.Rig.NeedsAMast, (int)raft.Rig.Cloth, !raft.Gear.HasSpare);
        (save.tiedTo, save.tieLength) = (OwnRafts.PostNumber(raft.Afloat.TiedTo), raft.Afloat.TieLength);
        save.raftSand = raft.OnSand.Told;
        if (raft.Bilge != null) save.raftWater = raft.Bilge.Water;
        if (raft.Anchor != null) (save.anchorOut, save.anchorStone, save.anchorOnBed) = (raft.Anchor.Out, raft.Anchor.Stone, raft.Anchor.OnBed);
    }

    public static void FitsOut(SaveGame save, Boat raft)
    {
        raft.Sharing.ShowMast(save.mastBroken);
        raft.Rig.Fit((SailCloth)save.raftCloth);
        raft.Gear.Spare(!save.spareGone);
        if (raft.Sail != null) (raft.Sail.set, raft.Sail.sheet) = (save.sailSet, save.sheet);
        if (raft.Rudder != null) raft.Rudder.set = raft.Rudder.angle = save.rudder;
        if (raft.Anchor != null && save.anchorOut > 0f) raft.Anchor.Restore(save.anchorStone, save.anchorOut, save.anchorOnBed);
        raft.Afloat.Flood(save.raftWater);
        raft.Afloat.ShowTie(save.tiedTo == OwnRafts.TiedToHerMooring ? null : OwnRafts.PostNumbered(save.tiedTo), save.tieLength);
        raft.OnSand.LayAsSaved(save.raftSand, save.raftAt, save.raftTurn);
    }
}
