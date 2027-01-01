// Where whoever goes on from a save was, told out of the save alone: at sea, on an island, in a village, aboard the ship, in a great city, inside a house, on a friend's boat; and which saves cannot tell it, so that the start goes the old way with them. The save itself is read and never changed.
using NUnit.Framework;
using UnityEngine;

public class WhereOneWasTests
{
    const string Canoe = "Village canoe";
    static readonly ISaveFormat Json = new SaveJson();
    static readonly Quaternion EastWard = Quaternion.Euler(0f, 90f, 0f);

    static SaveGame Save(System.Action<SaveGame> with = null)
    {
        var save = new SaveGame { islandsSeed = 1, standing = new Vector3(3f, 2f, 5f), yaw = 40f };
        with?.Invoke(save);
        return save;
    }

    static WhereOneWas Was(SaveGame save, out string why) => WhereOneWas.Of(SaveGame.Parse(Json.Write(save), Json, out _), 1, Canoe, out why);

    static void Is(Vector3 at, bool aboard, SaveGame save)
    {
        var was = Was(save, out string why);
        Assert.IsNull(why);
        Assert.Less((was.at - at).magnitude, 0.01f, $"{was.at} and not {at}");
        Assert.AreEqual((aboard, save.yaw, save.cityLaid), (was.aboard, was.yaw, was.city));
    }

    [Test, Category("Smoke")]
    public void AtSeaOnTheRaft() => Is(new Vector3(9001f, 0.7f, -4002f), true, Save(s => (s.aboard, s.raftThere, s.raftAt, s.raftTurn, s.feet) = (true, true, new Vector3(9000f, 0.2f, -4000f), EastWard, new Vector3(2f, 0.5f, 1f))));

    [Test]
    public void OnAnIslandAndInAVillageAndInAHouse()
    {
        foreach (var at in new[] { new Vector3(5400f, 31f, -5200f), new Vector3(40f, 3.1f, 210f), new Vector3(52f, 3.9f, 224f) })
            Is(at, false, Save(s => s.standing = at));
    }

    [Test]
    public void AshoreWithTheRaftFarAwayItIsWhereTheFeetWere() => Is(new Vector3(3f, 2f, 5f), false, Save(s => (s.raftThere, s.raftAt, s.shipLaid, s.shipAt) = (true, new Vector3(9000f, 0f, 0f), true, new Vector3(-9000f, 0f, 0f))));

    [Test, Category("Smoke")]
    public void AboardTheShip() => Is(new Vector3(-7000f, 4f, 2010f), true, Save(s => (s.aboardShip, s.shipLaid, s.shipAt, s.shipTurn, s.feet) = (true, true, new Vector3(-7000f, 0f, 2000f), Quaternion.identity, new Vector3(0f, 4f, 10f))));

    [Test]
    public void InAGreatCity() => Is(new Vector3(30000f, 6f, 8000f), false, Save(s => (s.cityLaid, s.standing) = (true, new Vector3(30000f, 6f, 8000f))));

    [Test]
    public void OnAFriendsBoat() => Is(new Vector3(500f, 0.5f, 601f), true, Save(s =>
    {
        s.ownRafts.Add(new SaveGame.OwnRaft { owner = "me", raft = 0, at = Vector3.one, turn = Quaternion.identity });
        s.ownRafts.Add(new SaveGame.OwnRaft { owner = "a friend", raft = 2, at = new Vector3(500f, 0f, 600f), turn = Quaternion.identity });
        (s.aboardOwn, s.feet) = (2, new Vector3(0f, 0.5f, 1f));
    }));

    [Test]
    public void InTheCanoeAndInABoatWhosePlaceIsNotKept()
    {
        Is(new Vector3(100f, 0.3f, 50f), true, Save(s => (s.aboardBoat, s.canoeLaid, s.canoeAt, s.canoeTurn, s.feet) = (Canoe, true, new Vector3(100f, 0f, 50f), Quaternion.identity, new Vector3(0f, 0.3f, 0f))));
        Is(new Vector3(3f, 2f, 5f), false, Save(s => s.aboardBoat = "Another boat"));
    }

    [Test, Category("Smoke")]
    public void ASaveThatCannotTellGoesTheOldWayAndSaysWhy()
    {
        void Not(string why, SaveGame save)
        {
            Assert.IsNull(WhereOneWas.Of(save, 1, Canoe, out string said));
            Assert.AreEqual(why, said);
        }
        Not(WhereOneWas.NothingSaved, null);
        Not(WhereOneWas.AnotherWorld, Save(s => s.islandsSeed = 7));
        Not(WhereOneWas.OlderIslands, Save(s => s.islandsSeed = 0));
        Not(WhereOneWas.NoPlace, Save(s => s.standing = Vector3.zero));
        Not(WhereOneWas.NoSuchPlace, Save(s => s.standing = new Vector3(float.NaN, 1f, 1f)));
        Not(WhereOneWas.NoSuchPlace, Save(s => s.standing = new Vector3(1f, float.PositiveInfinity, 1f)));
        Not(WhereOneWas.NoSuchPlace, Save(s => s.yaw = float.NaN));
    }

    [Test]
    public void EveryVersionTellsItOrGoesTheOldWayAndNoneIsChangedByBeingAsked()
    {
        for (int version = 1; version <= SaveGame.Version; version++)
        {
            var save = SaveGame.Parse(Json.Write(Save(s => s.version = version)), Json, out string problem);
            Assert.IsNull(problem);
            string before = Json.Write(save);
            var was = WhereOneWas.Of(save, 1, Canoe, out string why);
            Assert.AreEqual(before, Json.Write(save), $"version {version}");
            Assert.AreEqual(version < 24 ? WhereOneWas.OlderIslands : null, why, $"version {version}");
            if (version >= 24) Assert.AreEqual(save.standing, was.at, $"version {version}");
        }
    }
}
