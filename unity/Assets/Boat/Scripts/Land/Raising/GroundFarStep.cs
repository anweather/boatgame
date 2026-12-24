using System.Collections;

// The ground's far mesh raised in a frame of its own after the near one (T75: the two in one frame were the city's 27 ms); its data is the ground step's.
public sealed class GroundFarStep : RaisingStep
{
    public override int RaiseOrder => 5;

    public override IEnumerable RaiseInParts(RaisedIsland island) => GroundStep.FarInParts(island);
}
