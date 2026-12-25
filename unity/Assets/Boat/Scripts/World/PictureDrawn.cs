// What share of each side of the screen the picture is drawn at before it is spread over it (#1647, SettingsApplied.Picture): one unless a slow card or the player made it smaller. Whatever must be so many of the picture's own pixels wide asks this, since a camera's pixelHeight is the screen's.
public static class PictureDrawn
{
    public static float Share = 1f;

    public static float Rows(UnityEngine.Camera camera) => camera.pixelHeight * Share;
}
