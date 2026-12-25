using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A great city's quay post asked over the network is found by its number and its place (B452): every city's posts count from Bollard.FirstNumbered, so the number alone would name another city's post.
public class QuayPostByPlaceTests
{
    readonly List<GameObject> made = new();

    Bollard Post(int number, Vector3 at, bool standIn = false)
    {
        var go = new GameObject("post " + number) { hideFlags = HideFlags.HideAndDontSave };
        go.transform.position = at;
        var b = go.AddComponent<Bollard>();
        b.numbered = number;
        b.standIn = standIn;
        if (!Bollard.All.Contains(b)) Bollard.All.Add(b);
        made.Add(go);
        return b;
    }

    [TearDown]
    public void Clear()
    {
        foreach (var go in made)
        {
            Bollard.All.Remove(go.GetComponent<Bollard>());
            Object.DestroyImmediate(go);
        }
        made.Clear();
    }

    [Test]
    public void TheSameNumberAtTwoCitiesIsFoundByItsPlace()
    {
        var a = Post(10003, new Vector3(1200f, 1.2f, -300f));
        var b = Post(10003, new Vector3(-31000f, 1.4f, 9000f));
        Assert.AreSame(a, Bollard.At(10003, a.Top + new Vector3(0.3f, 0f, -0.2f)));
        Assert.AreSame(b, Bollard.At(10003, b.Top));
        Assert.IsNull(Bollard.At(10003, new Vector3(52000f, 1f, 52000f)), "no post of that number there, and outside play no stand-in is made");
        Assert.IsNull(Bollard.At(10003, Vector3.zero), "no place heard yet is no post, not the first of that number");
    }

    [Test]
    public void ALaidPostIsTakenBeforeAStandInAtItsPlace()
    {
        var at = new Vector3(400f, 1f, 400f);
        var kept = Post(10001, at, standIn: true);
        Assert.AreSame(kept, Bollard.At(10001, at));
        var laid = Post(10001, at);
        Assert.AreSame(laid, Bollard.At(10001, at));
    }
}
