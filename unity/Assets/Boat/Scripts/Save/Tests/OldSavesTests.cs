using System.IO;
using NUnit.Framework;

// The game's own place for its saves (B45) without a build: the old folder is DefaultCompany's beside the new company's; a save there is carried over, with the pace and the notes, into a new folder that has none, never over one that has a save, and the old folder is left as it was.
public class OldSavesTests
{
    string root;

    void Make()
    {
        root = Path.Combine(Path.GetTempPath(), "boat-old-saves-" + System.Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "DefaultCompany", "Boat", "notes"));
        File.WriteAllText(Path.Combine(root, "DefaultCompany", "Boat", "save.json"), "old save");
        File.WriteAllText(Path.Combine(root, "DefaultCompany", "Boat", "pace.json"), "old pace");
        File.WriteAllText(Path.Combine(root, "DefaultCompany", "Boat", "notes", "note.txt"), "a note");
    }

    void Clear()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }

    string Now => Path.Combine(root, "anweather", "Boat");

    [Test]
    public void TheOldFolderIsDefaultCompanysBesideTheNew()
    {
        Make();
        try
        {
            Assert.AreEqual(Path.Combine(root, "DefaultCompany", "Boat"), OldSaves.OldFolder(Now, "Boat"));
        }
        finally
        {
            Clear();
        }
    }

    [Test]
    public void ASaveIsCarriedOverIntoAFolderWithNone()
    {
        Make();
        try
        {
            Assert.IsTrue(OldSaves.CarryOver(OldSaves.OldFolder(Now, "Boat"), Now));
            Assert.AreEqual("old save", File.ReadAllText(Path.Combine(Now, "save.json")));
            Assert.AreEqual("old pace", File.ReadAllText(Path.Combine(Now, "pace.json")));
            Assert.AreEqual("a note", File.ReadAllText(Path.Combine(Now, "notes", "note.txt")));
            Assert.IsTrue(File.Exists(Path.Combine(root, "DefaultCompany", "Boat", "save.json")));
            Assert.IsFalse(OldSaves.CarryOver(OldSaves.OldFolder(Now, "Boat"), Now));
        }
        finally
        {
            Clear();
        }
    }

    [Test]
    public void NeverOverASaveOfItsOwn()
    {
        Make();
        try
        {
            Directory.CreateDirectory(Now);
            File.WriteAllText(Path.Combine(Now, "save.json"), "new save");
            Assert.IsFalse(OldSaves.CarryOver(OldSaves.OldFolder(Now, "Boat"), Now));
            Assert.AreEqual("new save", File.ReadAllText(Path.Combine(Now, "save.json")));
            Assert.IsFalse(File.Exists(Path.Combine(Now, "pace.json")));
        }
        finally
        {
            Clear();
        }
    }
}
