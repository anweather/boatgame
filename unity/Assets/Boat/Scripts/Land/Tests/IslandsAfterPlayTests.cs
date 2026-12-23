using NUnit.Framework;

// What a game set on the shared islands' world is not left there in the Editor after it (IslandsAfterPlay): leaving Play mode reloads no scripts, so its return puts a fresh world back.
public class IslandsAfterPlayTests
{
    [Test]
    public void LeavingPlayModeLeavesTheIslandsAsAfterAReload()
    {
        var was = IslandWorld.Use(new IslandWorld());
        try
        {
            IslandWorld.Current.Options = IslandWorld.Current.Options.WithEveningDoor(true);
            IslandsAfterPlay.AfterPlay(UnityEditor.PlayModeStateChange.ExitingPlayMode);
            Assert.IsTrue(IslandWorld.Current.Options.eveningDoor, "as the game set it while the game ends");
            IslandsAfterPlay.AfterPlay(UnityEditor.PlayModeStateChange.EnteredEditMode);
            Assert.IsFalse(IslandWorld.Current.Options.eveningDoor, "back in the Editor, a fresh world");
        }
        finally
        {
            IslandWorld.Use(was);
        }
    }
}
