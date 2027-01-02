// How big the picture is drawn for this session, in hundredths of each side: what the ladder's small first steps hold it at (PictureAim). Never saved.
public sealed class PictureAimed
{
    public static readonly PictureAimed Now = new();

    public int size = PictureSizes.Whole;
}
