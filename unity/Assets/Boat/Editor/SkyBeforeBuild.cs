// Before a player is built, the quality settings' changed mark left by the Editor's sky probe is cleared, so the build does not rewrite QualitySettings.asset.
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class SkyBeforeBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (Sky.Instance != null) Sky.Instance.BeforeBuild();
    }
}
