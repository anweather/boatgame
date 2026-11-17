// Before a player is built, the Editor's sky puts back the realtime reflection probes its edit-mode probe turned on and clears the quality settings' changed mark, so the build does not rewrite QualitySettings.asset.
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
