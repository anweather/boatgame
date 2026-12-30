using System.Collections.Generic;
using UnityEngine;

// The streams of an island with a farmstead, a hamlet or a village on it, for the gravel along them (#1819, -gravel-streams): its own ground's (MadeGroundStreams), but that no gravel lies where the homes worked the land.
public sealed partial class HomesLand : IStreamBanks
{
    public bool Graveled => ground.Graveled;

    public IReadOnlyList<StreamStation> Stations => ground.Stations;

    public float OpenToGravel(Vector2 local) => Bare(local) ? 0f : ground.OpenToGravel(local);

    public float InlandAt(Vector2 local) => ground.InlandAt(local);

    public float PointsApart => ground.PointsApart;

    public Color TurfAt(Vector2 local) => ground.TurfAt(local);

    public void Looks(out Color gravel, out Color stain) => ground.Looks(out gravel, out stain);
}
