using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// The village's places to rest, worked out once for a world and the homes laid in it, on a worker: whoever asks while they are worked out hears the ones known of this world, or none yet, and never waits.
public sealed class RestingPlacesKept
{
    static readonly List<RestingPlaces.Place> None = new();

    readonly Func<int, List<RestingPlaces.Place>> of;
    readonly Action<Exception> failed;
    List<RestingPlaces.Place> known;
    Task<List<RestingPlaces.Place>> making;
    (int seed, object homes) knownFor, makingFor;

    public RestingPlacesKept(Func<int, List<RestingPlaces.Place>> of, Action<Exception> failed) => (this.of, this.failed) = (of, failed);

    public IReadOnlyList<RestingPlaces.Place> For(int seed, object homes)
    {
        var asked = (seed, homes);
        if (known != null && knownFor == asked) return known;
        if (making == null || makingFor != asked)
        {
            makingFor = asked;
            making = LowWork.Run(() => of(seed));
        }
        if (!making.IsCompleted) return known != null && knownFor.seed == seed ? known : None;
        known = making.Status == TaskStatus.RanToCompletion ? making.Result : new List<RestingPlaces.Place>();
        if (making.Exception != null) failed(making.Exception.InnerException);
        knownFor = asked;
        making = null;
        return known;
    }
}
