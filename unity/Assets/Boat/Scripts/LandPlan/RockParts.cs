using System.Collections.Generic;
using System.IO;
using UnityEngine;

// What was asked of an island's broken rock and what it was worked out to be, as parts of the island's land (#1708, brief 572, LandKept), read by as many cores as there are.
public static class RockParts
{
    public const string Foot = "rock foot", Blocks = "rock blocks", Fell = "rock fell", Wedged = "rock wedged";
    const string AskedPart = "rock asked";

    public static bool Asked(LandKept land, out CliffsAsked asked, out RockWorked worked, out int[] chunks, out bool[] noGrass)
    {
        var rock = new RockWorked();
        CliffsAsked forIt = null;
        int[] listed = null;
        bool[] bare = null;
        bool read = land.Read(AskedPart, r =>
        {
            forIt = AskedOf(r);
            (rock.bare, rock.hollow, rock.filled, rock.fills) = (r.Take<bool>(), r.Take<bool>(), r.Take<int>(), r.Take<float>());
            (listed, bare) = (r.Take<int>(), r.Take<bool>());
            (rock.left, rock.opened, rock.fallen, rock.shut, rock.choked) = (r.Take<bool>(), r.Take<int>(), r.Take<int>(), r.ReadBoolean(), r.Take<Vector4>());
            (rock.pockets, rock.stone) = (r.Take<int>(), r.Take<float>());
        });
        (asked, worked, chunks, noGrass) = (forIt, rock, listed, bare);
        return read && rock.filled != null && rock.fills != null;
    }

    static CliffsAsked AskedOf(BinaryReader r)
    {
        var asked = new CliffsAsked { rock = r.ReadString(), page = LayerPage.Of(r.ReadString()), wet = r.ReadBoolean(), seed = r.ReadInt32(), lee = r.ReadSingle() };
        var colours = r.Take<Color>();
        (asked.cliff, asked.turf) = (colours[0], colours[1]);
        if (r.Take<Vector4>() is { } rounds) asked.aslant = new RockAslant(rounds);
        if (r.Take<KeptRound>() is { } kept) asked.kept = new List<KeptRound>(kept);
        return asked;
    }

    public static void BlocksOf(BinaryReader r, RockWorked into) => (into.blockAt, into.blocks) = (r.TakeSteps(), r.TakeBlocks(BrokenCliffs.BlockSide));

    public static void FellOf(BinaryReader r, RockWorked into) => (into.fellAt, into.fell) = (r.Take<int>(), r.Take<uint>());

    public static void FootOf(BinaryReader r, RockWorked into)
    {
        RareGrid Grid() => r.ReadBoolean() ? new RareGrid(r.ReadInt32(), r.ReadSingle(), r.Take<int>(), r.TakeNear()) : null;
        var feet = into.feet = new RockFeet { much = Grid(), crest = Grid(), brow = Grid(), brinks = Grid(), under = Grid() };
        feet.heap = r.TakeNear();
        (feet.hole, feet.rests, feet.footAt) = (r.Take<bool>(), r.Take<int>(), r.Take<int>());
        feet.foot = r.TakeNear();
    }

    public static void WedgedOf(BinaryReader r, RockWorked into) => (into.wedged, into.wedges) = (r.Take<int>(), r.Take<float>());

    public static void KeepWedged(LandKept land, RockWorked worked) => land.Keep(Wedged, w =>
    {
        w.Put(worked.wedged);
        w.Put(worked.wedges);
    });

    static void Put(BinaryWriter w, RockFeet feet)
    {
        foreach (var grid in new[] { feet.much, feet.crest, feet.brow, feet.brinks, feet.under })
        {
            w.Write(grid != null);
            if (grid == null) continue;
            var at = grid.Told(out var all);
            w.Write(grid.Cells);
            w.Write(grid.Quiet);
            w.Put(at);
            w.PutNear(all, RareGrid.Row);
        }
        w.PutNear(feet.heap, Mathf.RoundToInt(Mathf.Sqrt(feet.heap.Length)));
        w.Put(feet.hole);
        w.Put(feet.rests);
        w.Put(feet.footAt);
        w.PutNear(feet.foot, CliffFoot.Wide + 1);
    }

    public static void Keep(LandKept land, CliffsAsked asked, RockWorked worked, int[] chunks, bool[] noGrass)
    {
        land.Keep(AskedPart, w =>
        {
            w.Write(asked.rock);
            w.Write(asked.page?.name ?? "");
            w.Write(asked.wet);
            w.Write(asked.seed);
            w.Write(asked.lee);
            w.Put(new[] { asked.cliff, asked.turf });
            w.Put(asked.aslant?.rounds);
            w.Put(asked.kept?.ToArray());
            w.Put(worked.bare);
            w.Put(worked.hollow);
            w.Put(worked.filled);
            w.Put(worked.fills);
            w.Put(chunks);
            w.Put(noGrass);
            w.Put(worked.left);
            w.Put(worked.opened);
            w.Put(worked.fallen);
            w.Write(worked.shut);
            w.Put(worked.choked);
            w.Put(worked.pockets);
            w.Put(worked.stone);
        });
        land.Keep(Blocks, w =>
        {
            w.PutSteps(worked.blockAt);
            w.PutBlocks(worked.blocks, BrokenCliffs.BlockSide);
        });
        land.Keep(Fell, w =>
        {
            w.Put(worked.fellAt);
            w.Put(worked.fell);
        });
        land.Keep(Foot, w => Put(w, worked.feet));
    }
}
