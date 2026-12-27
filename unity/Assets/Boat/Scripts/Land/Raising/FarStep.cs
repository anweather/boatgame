using UnityEngine;

public sealed class FarStep : RaisingStep
{
    public override int RaiseOrder => -10;

    public override void Begin(Islands islands)
    {
        IslandFar.Own = (seen, ground) => HomeFar.Of(seen, DoorFar.Of(seen, ground) ?? RockFar.Of(seen, ground) ?? ground);
        var go = islands.gameObject;
        if (go.GetComponent<ForestBeacon>() == null) go.AddComponent<ForestBeacon>().hideFlags = HideFlags.DontSave;
        if (go.GetComponent<FarShapes>() == null) go.AddComponent<FarShapes>().hideFlags = HideFlags.DontSave;
    }

    public override bool HidesNear(RaisedIsland island, float away) => FarShapes.Has(new IslandSeen(island.plan)) && !Reach.ShownNear(new IslandSeen(island.plan), away);
}
