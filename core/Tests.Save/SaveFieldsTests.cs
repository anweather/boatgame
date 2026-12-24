// Every field the save holds is written and read back by the core (B470): a save of today's version with every field set (EverySaveField) goes through SaveJson with nothing left at its default, and every field the core writes is one Unity's JsonUtility writes too, so a field the game would silently drop (a class not marked serializable, a dictionary, a list of lists, a kind of number neither side writes alike) fails here and not only in the Editor's SaveTests.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class SaveFieldsTests
{
    static readonly ISaveFormat Json = new SaveJson();

    static readonly Type[] Leaves = { typeof(bool), typeof(int), typeof(long), typeof(float), typeof(double), typeof(string) };

    [Test]
    public void EveryFieldOfTheFilledSaveIsSet()
    {
        var save = EverySaveField.Filled();
        Assert.That(EverySaveField.AtDefault(save), Is.Empty, "the filled save leaves nothing at its default");
        Assert.That(save.version, Is.EqualTo(SaveGame.Version));
    }

    [Test]
    public void TheCoreWritesAndReadsEveryField()
    {
        var save = EverySaveField.Filled();
        string text = Json.Write(save);
        var read = SaveGame.Parse(text, Json, out string problem);
        Assert.That(problem, Is.Null);
        Assert.That(EverySaveField.AtDefault(read), Is.Empty, "read back, nothing is lost");
        Assert.That(Json.Write(read), Is.EqualTo(text), "read back, it writes the same");
    }

    public static List<string> NotWrittenByUnity(Type root)
    {
        var faults = new List<string>();
        var seen = new HashSet<Type>();
        void Walk(Type type, string path)
        {
            if (!seen.Add(type)) return;
            foreach (var f in EverySaveField.Written(type)) Field(f.FieldType, $"{path}.{f.Name}");
        }
        void Field(Type type, string path)
        {
            if (Leaves.Contains(type)) return;
            if (EverySaveField.ItemOf(type) is Type item)
            {
                if (EverySaveField.ItemOf(item) != null) faults.Add($"{path}: a list of lists, which Unity does not write");
                else Field(item, path + "[]");
                return;
            }
            if (type.Namespace == "UnityEngine") return;
            if (type.IsPrimitive || type.IsEnum) { faults.Add($"{path}: a {type.Name}, which the core's save does not write as Unity does"); return; }
            if (type.IsInterface || type.IsAbstract || type.IsGenericType) { faults.Add($"{path}: a {type.Name}, which Unity does not write"); return; }
            if (!Attribute.IsDefined(type, typeof(SerializableAttribute))) { faults.Add($"{path}: {type.Name} is not marked [System.Serializable], so Unity drops it"); return; }
            Walk(type, path);
        }
        Walk(root, root.Name);
        return faults;
    }

    [Test]
    public void EveryFieldTheCoreWritesUnityWritesToo()
    {
        Assert.That(NotWrittenByUnity(typeof(SaveGame)), Is.Empty);
    }

    [Test]
    public void AnOlderSavesPlayerKnowsTheirHandsOnceALogHasBeenLaid()
    {
        SaveGame Old(SaveGame.Beginning began, int version = 36) => new() { version = version, castaway = began };
        Assert.AreEqual(0, Old(new() { begun = true, logs = 2 }).HandsKnown, "still at the first log");
        Assert.AreEqual(SaveGame.BothHands, Old(new() { begun = true, logs = 3 }).HandsKnown);
        Assert.AreEqual(SaveGame.BothHands, Old(new() { begun = true, done = true, logs = 6 }).HandsKnown);
        Assert.AreEqual(SaveGame.BothHands, Old(null).HandsKnown);
        Assert.AreEqual(0, Old(new() { begun = true, done = true, logs = 6 }, 37).HandsKnown, "today's says it itself");
    }
}
