using NUnit.Framework;
using UnityEngine;

// Climbing aboard (B56): the player stands on the deck in the frame it climbs, wherever in the world the boat is.
public class BoardingTests
{
    static readonly Vector2[] Places = { Vector2.zero, new(2600f, -2600f), new(-5200f, 7400f) };

    [Test]
    public void OnTheDeckAtOnceFromTheWater([Values(0, 1, 2)] int place)
    {
        float x = Places[place].x, z = Places[place].y;
        var boatGo = new GameObject("boat") { hideFlags = HideFlags.HideAndDontSave };
        var sailorGo = new GameObject("sailor") { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            var boat = boatGo.AddComponent<Boat>();
            boat.design = BoatDesign.Raft;
            boatGo.transform.SetPositionAndRotation(new Vector3(x, 0.2f, z), Quaternion.Euler(0f, 130f, 0f));
            var sailor = sailorGo.AddComponent<Sailor>();
            var where = boatGo.transform.position + boatGo.transform.right * 1.5f;
            sailorGo.transform.position = where + boatGo.transform.right * 1.2f - Vector3.up * 0.8f;
            sailor.Board(boat, where);
            Assert.Less((sailorGo.transform.position - boatGo.transform.position).magnitude, boat.design.length);
            sailor.Board(boat);
            Assert.Less((sailorGo.transform.position - boatGo.transform.position).magnitude, boat.design.length);
        }
        finally
        {
            Object.DestroyImmediate(sailorGo);
            Object.DestroyImmediate(boatGo);
        }
    }
}
