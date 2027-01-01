// A stream with no stretch over land has no gravel at all: an empty map stopped its island from ever being raised, and the city on it from being laid (the stilt city of world 5).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public sealed class GravelOfNoStreamTests
{
    sealed class Banks : IStreamBanks
    {
        public List<StreamStation> stations = new();
        public bool Graveled => true;
        public IReadOnlyList<StreamStation> Stations => stations;
        public float OpenToGravel(Vector2 local) => 1f;
        public float InlandAt(Vector2 local) => 1f;
        public float PointsApart => 4f;
        public Color TurfAt(Vector2 local) => new Color(0.5f, 0.5f, 0.5f, 1f);
        public void Looks(out Color gravel, out Color stain) => gravel = stain = new Color(0.5f, 0.5f, 0.5f, 1f);
    }

    static StreamStation At(float x, float inland, bool first = false) => new() { at = new Vector2(x, 0f), half = 2f, left = 2f, right = 2f, top = 1f, inland = inland, along = x, first = first };

    static GravelFine Of(params StreamStation[] stations) => GravelFine.On(new Banks { stations = new(stations) }, _ => 1f, 64f);

    [Test]
    public void AStreamOfOnePointHasNone() => Assert.IsNull(Of(At(0f, 1f, true)));

    [Test]
    public void AStreamWhollyInTheSeaHasNone() => Assert.IsNull(Of(At(0f, 0f, true), At(8f, 0f), At(16f, 0f)));

    [Test]
    public void AStreamOverLandHasRowsToDraw() => Assert.Greater(Of(At(0f, 1f, true), At(8f, 1f)).rows, 0);
}
