// The numbers the sky's shaders and the far haze share (F25, SkySums): the shaders' include is the one made from the table, so a number is typed once; BOAT_WRITE_SKY_SUMS=1 writes it again.
using System;
using System.IO;
using NUnit.Framework;

public class SkySumsTests
{
    static string Repo()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "tools", "golden-views.txt"))) d = d.Parent;
        Assert.That(d, Is.Not.Null, "the repo's root");
        return d.FullName;
    }

    [Test]
    public void TheShadersIncludeIsMadeFromTheTable()
    {
        var file = Path.Combine(Repo(), SkySums.HlslFile);
        string made = SkySums.Hlsl();
        if (Environment.GetEnvironmentVariable("BOAT_WRITE_SKY_SUMS") == "1") File.WriteAllText(file, made);
        Assert.That(File.Exists(file), Is.True, SkySums.HlslFile);
        Assert.That(File.ReadAllText(file).Replace("\r\n", "\n"), Is.EqualTo(made), "Shaders/SkySums.hlsl is out of date: BOAT_WRITE_SKY_SUMS=1 dotnet test core --filter SkySumsTests");
    }

    [Test]
    public void TheGloomIsTheDecksOwnSum()
    {
        Assert.That(FarHaze.DeckOf(0f, 1f, 0f, 0f), Is.EqualTo(SkySums.Gloom(0f, 1f, 0f, 0f) / SkySums.DeckFull).Within(1e-6f).Or.EqualTo(1f));
        Assert.That(SkySums.Gloom(0f, 0f, 1f, 0f), Is.EqualTo(SkySums.GloomRainSheet));
        Assert.That(SkySums.Gloom(0f, 0f, 0f, 1f), Is.EqualTo(SkySums.GloomStratus));
    }
}
