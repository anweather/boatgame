// Which boat lives in which sea (B288): every boat in every sea for three minutes (the ship twelve, B307), the sails down, the crew bailing, the ports shut, held beam-on and head to sea (by its sea anchor where it has one), each cell held as the kept table has it (docs/backlog/pictures/B288/table.md): a change to the water that moves a cell fails here.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class WhichSeaTests
{
    static readonly Dictionary<(int boat, bool head), string[]> Kept = new()
    {
        [(0, false)] = new[] { "lived", "lived", "lived", "lived" },
        [(0, true)] = new[] { "lived", "lived", "lived", "lived" },
        [(1, false)] = new[] { "lived", "over", "over", "over" },
        [(1, true)] = new[] { "lived", "lived", "lived", "over" },
        [(2, false)] = new[] { "lived", "lived", "over", "over" },
        [(2, true)] = new[] { "lived", "lived", "lived", "over" },
        [(3, false)] = new[] { "lived", "lived", "lived", "lived" },
        [(3, true)] = new[] { "lived", "lived", "lived", "lived" },
    };

    [Test, Category("Long")]
    public void EveryCellIsAsTheKeptTableHasIt()
    {
        var jobs = new List<System.Threading.Tasks.Task<QuickRun.Cell>>();
        foreach (var key in Kept.Keys)
            for (int sea = 0; sea < QuickRun.Seas.Length; sea++)
            {
                var (b, h) = key;
                int s = sea;
                jobs.Add(System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.InTheSea(b, s, h), System.Threading.Tasks.TaskCreationOptions.LongRunning));
            }
        var cells = jobs.Select(j => j.Result).ToList();
        TestContext.Out?.WriteLine(QuickRun.Table(cells));
        var moved = new List<string>();
        int i = 0;
        foreach (var key in Kept.Keys)
            for (int sea = 0; sea < QuickRun.Seas.Length; sea++, i++)
                if (cells[i].outcome != Kept[key][sea]) moved.Add($"{cells[i].boat} {cells[i].how} in {cells[i].sea}: {cells[i].Said}, kept {Kept[key][sea]}");
        Assert.IsEmpty(moved, string.Join("; ", moved));
    }

    [Test]
    public void TheRaftNeverFillsAndTheBoatsWithAConeAreTheCanoesAndTheShip()
    {
        Assert.AreEqual(0f, new Bilge(BoatDesign.Raft, new HullWater()).Hold);
        Assert.IsFalse(QuickRun.HasCone(0));
        Assert.IsTrue(QuickRun.HasCone(2) && QuickRun.HasCone(3));
        Assert.Greater(BoatDesign.Canoe.seaAnchorArea, 0f);
        Assert.Greater(BoatDesign.Ship.seaAnchorArea, 0f);
        Assert.AreEqual(0f, BoatDesign.Raft.seaAnchorArea);
    }
}
