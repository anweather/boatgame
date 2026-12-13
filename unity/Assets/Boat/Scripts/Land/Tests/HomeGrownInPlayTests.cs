using NUnit.Framework;

// The home island grown for a game is not left grown in the Editor after it (the Mac, 2026-12-13): Play mode grows the shared islands' world's home and leaving Play mode reloads no scripts, so FlaxTests, PathTests, RockTests and WashUpTests run after a game saw the grown home and failed; the Editor's return from Play mode puts a fresh world back.
public class HomeGrownInPlayTests
{
    [Test]
    public void LeavingPlayModeLeavesTheHomeAsAfterAReload()
    {
        var was = IslandWorld.Use(new IslandWorld());
        try
        {
            IslandWorld.Current.GrowHome(true);
            Assert.IsTrue(IslandWorld.Current.Options.homeGrown, "a game grows the home");
            HomeGrownInPlay.AfterPlay(UnityEditor.PlayModeStateChange.ExitingPlayMode);
            Assert.IsTrue(IslandWorld.Current.Options.homeGrown, "still grown while the game ends");
            HomeGrownInPlay.AfterPlay(UnityEditor.PlayModeStateChange.EnteredEditMode);
            Assert.IsFalse(IslandWorld.Current.Options.homeGrown, "back in the Editor the home is not grown, as after a reload");
        }
        finally
        {
            IslandWorld.Use(was);
        }
    }
}
