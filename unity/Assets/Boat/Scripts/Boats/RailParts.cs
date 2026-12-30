using System.Collections.Generic;
using UnityEngine;

// The raft's rail as building-kit parts (#129, behind -find-the-way; RailPegPlan): its poles, its posts, a lashing where they meet and the pale cuts along it.
public static class RailParts
{
    const string Owner = "the raft's rail";
    const int DrawnEvery = 2;
    const float CutLong = 0.014f, CutDeep = 0.01f, PostSunk = 0.12f;

    public static List<BuiltParts.Part> Of(bool portRaised, bool starboardRaised)
    {
        var list = new List<BuiltParts.Part>();
        foreach (var (a, b) in RailPegPlan.Poles(portRaised, starboardRaised))
            list.Add(new BuiltParts.Part(BuiltParts.Kind.Rail, KitLook.Pole, BuiltParts.Shape.Round, (a + b) * 0.5f, new Vector3(RailPegPlan.Thick, RailPegPlan.Thick, (b - a).magnitude), Quaternion.LookRotation(b - a), Owner));
        foreach (var (foot, high) in RailPegPlan.Posts(portRaised, starboardRaised))
        {
            float tall = high + PostSunk;
            list.Add(new BuiltParts.Part(BuiltParts.Kind.Post, KitLook.Pole, BuiltParts.Shape.Round, foot + Vector3.up * (high - tall * 0.5f), new Vector3(0.05f, 0.05f, tall), Quaternion.Euler(-90f, 0f, 0f), Owner));
            BuiltParts.Turns(list, foot + Vector3.up * high, Quaternion.identity, RailPegPlan.Thick + 0.012f, 2);
        }
        var stick = RailPegPlan.CordHook - RailPegPlan.CordFoot;
        list.Add(new BuiltParts.Part(BuiltParts.Kind.Post, KitLook.Pole, BuiltParts.Shape.Tapered, RailPegPlan.CordFoot + stick * 0.5f, new Vector3(RailPegPlan.CordStick, RailPegPlan.CordStick, stick.magnitude), Quaternion.LookRotation(stick), Owner));
        for (int cut = 1; cut <= RailPegPlan.Cuts; cut += DrawnEvery)
        {
            var at = RailPegPlan.At(cut, portRaised, starboardRaised);
            bool along = Mathf.Abs(at.x) >= RailPegPlan.Half;
            var size = along ? new Vector3(RailPegPlan.Thick * 0.8f, CutDeep, CutLong) : new Vector3(CutLong, CutDeep, RailPegPlan.Thick * 0.8f);
            list.Add(new BuiltParts.Part(BuiltParts.Kind.Rail, KitLook.Rope, BuiltParts.Shape.Box, at + Vector3.up * (RailPegPlan.Thick * 0.5f), size, Quaternion.identity, Owner));
        }
        return list;
    }
}
