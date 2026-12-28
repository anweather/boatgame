// A city's recipe (#1794): every recipe kept in the game is read, every value says what it is, a mistake is told in plain words with its line, and a recipe says only what differs from the defaults.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

public class CityRecipeTests
{
    static string Folder
    {
        get
        {
            for (var up = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); up != null; up = up.Parent)
                if (Directory.Exists(Path.Combine(up.FullName, "unity/Assets/Resources", CityRecipes.Folder))) return Path.Combine(up.FullName, "unity/Assets/Resources", CityRecipes.Folder);
            throw new DirectoryNotFoundException(CityRecipes.Folder);
        }
    }

    static IEnumerable<string> Kept => Directory.GetFiles(Folder, "*.json").Select(Path.GetFileNameWithoutExtension);

    static string Chalk => File.ReadAllText(Path.Combine(Folder, "chalk.json"));

    static string Wrong(string text) => Assert.Throws<RecipeMistake>(() => RecipeRead.Of(text)).Message;

    [TestCaseSource(nameof(Kept))]
    public void EveryKeptRecipeIsReadAndIsCalledByItsFile(string kind) => Assert.That(CityRecipes.Kept(kind).kind, Is.EqualTo(kind));

    [Test]
    public void EveryValueOfARecipeSaysWhatItIs()
    {
        var seen = new HashSet<Type>();
        void Asked(Type type)
        {
            if (!seen.Add(type)) return;
            foreach (var f in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                var held = f.GetCustomAttribute<HeldAttribute>();
                Assert.That(held?.what, Is.Not.Null.And.Not.Empty, $"{type.Name}.{f.Name}");
                if (f.FieldType == typeof(float) || f.FieldType == typeof(int)) Assert.That(held.most, Is.LessThan(float.MaxValue), $"{type.Name}.{f.Name} has no bounds");
                var inner = f.FieldType.IsArray ? f.FieldType.GetElementType() : f.FieldType;
                if (inner.IsClass && inner != typeof(string)) Asked(inner);
            }
        }
        Asked(typeof(CityRecipe));
        Assert.That(seen.Count, Is.GreaterThan(10));
    }

    [Test]
    public void WhatIsNotSaidIsTheDefault()
    {
        var plain = new CityRecipe();
        var chalk = RecipeRead.Of(Chalk);
        Assert.That(chalk.ground.wallHigh, Is.EqualTo(plain.ground.wallHigh));
        Assert.That(RecipeRead.Of(Chalk.Replace("\"seed\": 18,", "\"seed\": 18, \"ground\": { \"wallHigh\": 4 },")).ground.wallHigh, Is.EqualTo(4f));
        Assert.That(RecipeRead.Of(Chalk.Replace("\"seed\": 18,", "\"seed\": 18, \"ground\": { \"wallHigh\": 4 },")).ground.houseDeep, Is.EqualTo(plain.ground.houseDeep));
    }

    [Test]
    public void AMistakeIsToldInPlainWordsWithItsLine()
    {
        Assert.That(Wrong(Chalk.Replace("\"seed\": 18,", "\"sead\": 18,")), Does.Contain("line 5").And.Contain("is it \"seed\"?"));
        Assert.That(Wrong(Chalk.Replace("\"leastPeak\": 50", "\"leastPeak\": \"high\"")), Does.Contain("line 6").And.Contain("a number, not \"high\""));
        Assert.That(Wrong(Chalk.Replace("\"leastPeak\": 50", "\"leastPeak\": 5000")), Does.Contain("from 0 to 400, not 5000"));
        Assert.That(Wrong(Chalk.Replace("\"rolling\"", "\"wavy\"")), Does.Contain("one of dome, ridge"));
        Assert.That(Wrong(Chalk.Replace("\"seed\": 18,", "\"seed\": 18")), Does.Contain("line 6").And.Contain("comma"));
        Assert.That(Wrong(Chalk.Replace("\"seed\": 18,", "\"seed\": 18, \"name\": \"Other\",")), Does.Contain("said twice"));
    }

    [Test]
    public void WhatARecipeNamesMustBeThere()
    {
        Assert.That(Wrong(Chalk.Replace("\"tithe barn\"", "\"tythe barn\"")), Does.Contain("no building called \"tythe barn\"; is it \"tithe barn\"?"));
        Assert.That(Wrong(Chalk.Replace("\"near\": \"gardens\"", "\"near\": \"orchard\"")), Does.Contain("the tithe barn is to lie by \"orchard\""));
        Assert.That(Wrong(Chalk.Replace("\"to\": \"ford\"", "\"to\": \"font\"")), Does.Contain("Bridge Street goes by \"font\""));
        Assert.That(Wrong(Chalk.Replace("\"biome\": \"downs\"", "\"biome\": \"downz\"")), Does.Contain("no kind of island"));
        Assert.That(Wrong(Chalk.Replace("\"theme\": \"chalk\"", "\"theme\": \"cheese\"")), Does.Contain("no city theme"));
        Assert.That(Wrong(Chalk.Replace("\"why\": \"{over} m over the market, seen from {seen}\"", "\"why\": \"\"")), Does.Contain("does not say why"));
    }

    [Test]
    public void AllMistakesAreToldAtOnce()
    {
        var wrong = Assert.Throws<RecipeMistake>(() => RecipeRead.Of(Chalk.Replace("\"seed\": 18,", "\"sead\": 18,").Replace("\"rolling\"", "\"wavy\"")));
        Assert.That(wrong.all.Count, Is.EqualTo(2));
    }
}
