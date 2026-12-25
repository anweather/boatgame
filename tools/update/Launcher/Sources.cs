// Update sources that show Velopack only some versions of another source's feed (T87): one kept version to go back to, or the newest before this one.
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Logging;
using Velopack.Sources;

namespace BoatLauncher
{
    public abstract class Filtered : IUpdateSource
    {
        readonly IUpdateSource inner;

        protected Filtered(IUpdateSource inner) { this.inner = inner; }

        protected abstract bool Shown(VelopackAsset asset);

        public async Task<VelopackAssetFeed> GetReleaseFeed(IVelopackLogger logger, string appId, string channel, Guid? stagingId = null, VelopackAsset latestLocalRelease = null)
        {
            var feed = await inner.GetReleaseFeed(logger, appId, channel, stagingId, latestLocalRelease).ConfigureAwait(false);
            var shown = feed.Assets.Where(a => a.Type == VelopackAssetType.Full && Shown(a)).ToArray();
            var newest = shown.OrderByDescending(a => a.Version).FirstOrDefault();
            return new VelopackAssetFeed { Assets = newest == null ? Array.Empty<VelopackAsset>() : new[] { newest } };
        }

        public Task DownloadReleaseEntry(IVelopackLogger logger, VelopackAsset releaseEntry, string localFile, Action<int> progress, CancellationToken cancelToken)
            => inner.DownloadReleaseEntry(logger, releaseEntry, localFile, progress, cancelToken);
    }

    public sealed class OnlyVersion : Filtered
    {
        readonly string version;

        public OnlyVersion(IUpdateSource inner, string version) : base(inner) { this.version = version; }

        protected override bool Shown(VelopackAsset asset) => asset.Version.ToString() == version;
    }

    public sealed class OnlyBefore : Filtered
    {
        readonly SemanticVersion current;

        public OnlyBefore(IUpdateSource inner, string current) : base(inner) { this.current = SemanticVersion.Parse(current); }

        protected override bool Shown(VelopackAsset asset) => asset.Version < current;
    }
}
