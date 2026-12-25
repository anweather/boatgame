// One's own shadow has a neck (ShadowNeck): the head that throws it is the figure's faces that hang on the head's bone alone, and one's own neck is shrunk to nothing, so between the two there was a gap of light in every one of the figures; the round laid there closes it.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShadowNeckTests
{
    static IEnumerable<string> Figures => Directory.GetFiles(PeopleFiles.Shipped("Crowd"), "*.bytes").Select(Path.GetFileNameWithoutExtension);

    static float Of(PersonShape s, int point, int bone)
    {
        float sum = 0f;
        for (int k = point * 4; k < point * 4 + 4; k++)
            if (s.bones[k] == bone) sum += s.weights[k] / 255f;
        return sum;
    }

    [Test]
    public void TheHeadsShadowHangsOnTheShoulders()
    {
        var frames = PersonFrame.Read(File.ReadAllText(PeopleFiles.Shipped("bodies.txt")));
        var bad = new List<string>();
        foreach (string name in Figures)
        {
            var shape = new PersonShape(name, File.ReadAllBytes(PeopleFiles.Shipped("Crowd", name + ".bytes")));
            Vector3 neck = frames[name].joints[PersonBones.Neck], head = frames[name].joints[PersonBones.Head];
            var points = Enumerable.Range(0, shape.points.Length).ToList();
            var skull = points.Where(i => Of(shape, i, PersonBones.Head) > 0.5f).Select(i => shape.points[i]).ToList();
            float nape = skull.Where(p => new Vector2(p.x - head.x, p.z - head.z).magnitude < 0.09f).Min(p => p.y);
            var (top, way, high) = ShadowNeck.Between(neck, head);
            var foot = top - way * high;
            TestContext.Out.WriteLine($"{name}: {(nape - neck.y) * 100f:0.0} cm of light between the joint one's own body is drawn in to and the head; the neck goes {(neck.y - foot.y) * 100f:0.0} cm under it and {(top.y - nape) * 100f:0.0} into the head");
            if (foot.y > neck.y - 0.02f || top.y < nape + 0.005f || top.y > skull.Max(p => p.y) - 0.05f) bad.Add(name);
        }
        Assert.IsEmpty(bad);
    }
}
