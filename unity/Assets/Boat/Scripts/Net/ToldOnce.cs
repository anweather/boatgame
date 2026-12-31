// Whether a thing the host tells whole (the ship's name and dress, whose islands these are) is to be shown: when it has changed, not at every frame; and once more after a join, when what stands here may be one's own save's and not what was shown the last time.
public sealed class ToldOnce
{
    bool shown;

    public void Joined() => shown = false;

    public bool New(bool changed)
    {
        if (shown && !changed) return false;
        shown = true;
        return true;
    }
}
