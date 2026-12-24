using UnityEngine;
using UnityEngine.Rendering;

// Where the clouds' trace is a compute job and not drawn (#1647, Resources/Sky/CloudTrace.compute, LowSunRays.compute): on Metal, for an Apple card gives each drawn tile of 32 by 32 dots to one core, and the few
// with cloud in them kept the rest waiting. The picture is the same. The jobs hold the two forms of the sky a game is drawn in (SkyLooks All, Mixed); one look alone, or none, is drawn, as -clouds-drawn draws
// every form, to measure one way against the other.
public sealed class CloudsComputed
{
    public const string Flag = "-clouds-drawn";
    public const int GroupWide = 8, GroupHigh = 4;

    static readonly bool drawn = CommandLine.Has(Flag);

    public readonly ComputeShader trace, rays;

    CloudsComputed(ComputeShader trace, ComputeShader rays)
    {
        this.trace = trace;
        this.rays = rays;
    }

    public static CloudsComputed Load()
    {
        if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Metal || !SystemInfo.supportsComputeShaders) return null;
        var trace = Resources.Load<ComputeShader>("Sky/CloudTrace");
        var rays = Resources.Load<ComputeShader>("Sky/LowSunRays");
        return trace != null && rays != null ? new CloudsComputed(trace, rays) : null;
    }

    public static bool Holds(string form) => !drawn && (form == SkyLooks.All || form == SkyLooks.Mixed);

    public static (int across, int down) Groups(int width, int height) => ((width + GroupWide - 1) / GroupWide, (height + GroupHigh - 1) / GroupHigh);
}
