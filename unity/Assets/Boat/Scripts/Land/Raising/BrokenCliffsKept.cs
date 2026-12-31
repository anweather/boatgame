using System.IO;
using UnityEngine;

// An island's broken rock in its own file (#1708, brief 572): what was asked of it and worked out (RockParts) and its pieces as they are drawn far off, each a part of the island's land (LandKept) read by as many cores as there are. All of it is read, or the rock is made.
public sealed partial class BrokenCliffsStep
{
    const string PiecesPart = "rock pieces";

    static bool RockRead(LandKept land, out CliffsAsked asked, out RockWorked worked, out int[] chunks, out Handed[] kept, out bool[] noGrass)
    {
        Handed[] pieces = null;
        chunks = null;
        kept = null;
        if (!RockParts.Asked(land, out asked, out worked, out var listed, out noGrass)) return false;
        var rock = worked;
        var parts = new (string part, System.Action<BinaryReader> read)[]
        {
            (PiecesPart, r => pieces = PiecesOf(r)),
            (RockParts.Blocks, r => RockParts.BlocksOf(r, rock)),
            (RockParts.Foot, r => RockParts.FootOf(r, rock)),
            (RockParts.Fell, r => RockParts.FellOf(r, rock)),
            (RockParts.Wedged, r => RockParts.WedgedOf(r, rock)),
        };
        int whole = 0;
        LowWork.For(0, parts.Length, k =>
        {
            if (land.Read(parts[k].part, parts[k].read)) System.Threading.Interlocked.Increment(ref whole);
        });
        if (whole < parts.Length) return false;
        (kept, chunks) = (pieces, listed);
        return true;
    }

    static void RockKeep(LandKept land, CliffsAsked asked, IslandCliffs rock, bool[] noGrass, Handed[] kept)
    {
        var worked = rock.cliffs.Worked();
        int[] chunks = ((CliffChunks)rock.Chunks).Told();
        RockParts.Keep(land, asked, worked, chunks, noGrass);
        land.Keep(PiecesPart, w =>
        {
            w.Write(kept.Length);
            foreach (var one in kept)
            {
                foreach (int v in new[] { one.key.level, one.key.x, one.key.y, one.key.z }) w.Write(v);
                w.Put(one.rock.corners);
                w.PutSteps(one.rock.tris);
                w.PutApart(one.core.corners);
                w.PutSteps(one.core.tris);
                w.Put(new[] { one.lo, one.hi });
                w.Put(one.turf);
                w.Put(one.madeTurf);
                w.PutSteps(one.turfTris);
            }
        });
    }

    static Handed[] PiecesOf(BinaryReader r)
    {
        var pieces = new Handed[r.ReadInt32()];
        for (int k = 0; k < pieces.Length; k++)
        {
            var one = pieces[k] = new Handed { key = new CliffKey(r.ReadInt32(), r.ReadInt32(), r.ReadInt32(), r.ReadInt32()) };
            one.rock = new CliffPacked(r.Take<CliffPiece.Corner>(), r.TakeShortSteps());
            one.core = new CliffPacked(r.TakeApart<CliffPiece.Corner>(), r.TakeShortSteps());
            var ends = r.Take<Vector3>();
            (one.lo, one.hi) = (ends[0], ends[1]);
            (one.turf, one.madeTurf, one.turfTris) = (r.Take<GroundStep.Packed>(), r.Take<GroundStep.PackedLooks>(), r.TakeShortSteps());
        }
        return pieces;
    }
}
