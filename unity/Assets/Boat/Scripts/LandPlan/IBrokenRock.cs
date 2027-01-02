// What raising, streaming and drawing ask of a broken rock (#1660), whichever it is: an island's cliffs laid from walls (IslandCliffs) or the Evening Door's ring read from its file (DoorCliffs). Its chunks and each one as drawn and as met; what is solid whether or not anyone is near; which squares of the island's grid it takes the place of; where its top is, and where a plant that stood on ground it changed stands now.
using System.Collections.Generic;
using UnityEngine;

public interface IBrokenRock
{
    RockChunks Chunks { get; }
    CliffPiece Piece(CliffKey key, out CliffSolid solid);
    IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing();
    LooseStones Stones { get; }
    IReadOnlyList<FreshScar> Scars { get; }
    bool Hole(int i, int j);
    bool InHole(float x, float z);
    bool Changed(float x, float z);
    float Drawn(float x, float z);
    float TopAt(float x, float z, float from = float.MaxValue);
    float StandsAt(float x, float z);
    bool Seated(ref Vector3 at);
}

public static class RockFell
{
    public const float By = 0.3f;

    public static bool FellFrom(this IBrokenRock rock, Vector2 at, float ground) => rock.InHole(at.x, at.y) && rock.TopAt(at.x, at.y, ground + By) < ground - By;
}

public interface ILooksAgain
{
    void LookAgain();

    System.Action Aside();
}

public sealed class IslandCliffs : IBrokenRock, ILooksAgain, IGivesBack
{
    public const float FlatEnough = 0.45f, Rough = 0.4f;

    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];

    public readonly BrokenCliffs cliffs;
    public CliffOpen open { get; private set; }

    public IslandCliffs(BrokenCliffs cliffs, int[] chunks = null)
    {
        this.cliffs = cliffs;
        open = new CliffOpen(cliffs);
        Chunks = chunks == null ? new CliffChunks(cliffs) : new CliffChunks(cliffs, chunks);
    }

    public RockChunks Chunks { get; }

    public System.Func<StandsOnRock> Stands { private get; set; }

    public System.Action Aside() => cliffs.Aside();

    public void LookAgain()
    {
        cliffs.LookAgain(Stands);
        Stands = null;
        Chunks.Add(cliffs.BlocksSinceStonesFell(Chunks));
        open = new CliffOpen(cliffs);
    }

    public CliffPiece Piece(CliffKey key, out CliffSolid solid)
    {
        var skin = CliffPiece.Skin(cliffs, key, out int raw, out var stood);
        solid = key.level is CliffKey.Feet or CliffKey.Near ? CliffSolid.Of(cliffs, key, stood?.at ?? skin.at, stood?.tris ?? skin.tris) : null;
        var piece = CliffPiece.Made(cliffs, open, key, skin, raw);
        if (key.level == CliffKey.Coarsest) piece.core = CliffPiece.Core(cliffs, stood?.at ?? skin.at, stood?.tris ?? skin.tris);
        return piece;
    }

    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;

    public LooseStones Stones => null;

    public IReadOnlyList<FreshScar> Scars => cliffs.scars.all;

    public bool About(int i, int j, float within) => cliffs.About(i, j, within);

    public bool WholeAlong(Vector2 from, Vector2 to) => cliffs.WholeAlong(from, to);

    public void CutBed(System.Func<Vector2, float, float> by) => cliffs.CutBed(by);

    public void GiveBack(IReadOnlyCollection<(int i, int j)> squares) => cliffs.GiveBack(squares);

    public bool Hole(int i, int j) => cliffs.hole[j * (cliffs.n - 1) + i];

    public bool InHole(float x, float z) => cliffs.InHole(x, z);

    public bool Changed(float x, float z) => cliffs.Changed(x, z);

    public float Drawn(float x, float z) => cliffs.Drawn(x, z);

    public float TopAt(float x, float z, float from = float.MaxValue) => from == float.MaxValue ? cliffs.TopAt(x, z) : cliffs.TopAt(x, z, from);

    public float StandsAt(float x, float z) => cliffs.TopAt(x, z);

    public bool Seated(ref Vector3 at)
    {
        if (cliffs.scars.Heaped(at.x, at.z) || cliffs.scars.Cut(at)) return false;
        if (!cliffs.InHole(at.x, at.z)) return true;
        float up = cliffs.TopAt(at.x, at.z), by = up - cliffs.Drawn(at.x, at.z);
        if (Mathf.Abs(by) < BrokenCliffs.ChangedBy) return !cliffs.Slender(at.x, at.z);
        for (int k = 0; k < 4; k++)
            if (Mathf.Abs(cliffs.TopAt(at.x + (k == 0 ? FlatEnough : k == 1 ? -FlatEnough : 0f), at.z + (k == 2 ? FlatEnough : k == 3 ? -FlatEnough : 0f)) - up) > Rough) return false;
        at.y += by;
        return true;
    }
}
