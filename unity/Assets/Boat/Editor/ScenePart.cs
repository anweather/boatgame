// A scene part (R02, D22): what one module adds to the sailing test scene, found by SailingTestBuilder itself and laid in the order of Order (then by name), so a module adds a file to put a thing in the scene and never edits the builder. Wanted false leaves it out (a test's own part).
public abstract class ScenePart
{
    public abstract int Order { get; }

    public virtual bool Wanted => true;

    public abstract void Lay(SceneBuild scene);
}
