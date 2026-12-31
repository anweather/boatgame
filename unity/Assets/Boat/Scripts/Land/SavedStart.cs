using UnityEngine;

// The save this start goes on from, read before the scene is there (HomeAhead), so that the islands are raised round where one was (StartPlace.Eye) and not round the island a new game wakes on; let go once the load has put everybody back, or nobody goes on from it after all.
public static class SavedStart
{
    public static OpensAtTheSave Now { get; private set; }

    public static OpensAtTheSave Read()
    {
        Now = null;
        if (!OpensAtTheSave.Asked(CommandLine.Given, Castaway.StartsWrecked, StartPlace.Away)) return null;
        try
        {
            var store = new FileSaveStore(GameFolder.Path);
            if (!KeptSaves.Any(store, KeptSaves.Own)) return null;
            var was = WhereOneWas.Of(KeptSaves.Read(store, KeptSaves.Own, new UnitySaveJson(), out _), GroundHere.FirstSeed, CanoeYard.CanoeName, out string why);
            if (was == null)
            {
                Debug.Log("SAVE not opened where one was, " + why + ": the start goes the old way, the island one wakes on first and home, then the load");
                return null;
            }
            Now = new OpensAtTheSave(was.at, was.yaw, was.aboard, was.city);
            StartPlace.Opens(was.Flat);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAVE opens where one was: ({0:0}, {1:0.0}, {2:0}), {3}{4}", was.at.x, was.at.y, was.at.z, was.aboard ? "aboard" : "on foot", was.city ? ", at a city" : ""));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("SAVE not opened where one was: the start goes the old way: " + e.Message);
        }
        return Now;
    }

    public static void Over()
    {
        if (Now == null) return;
        Now = null;
        StartPlace.Opens(null);
    }
}
