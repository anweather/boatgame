using UnityEngine;

// The nearest stream's signs handed to the sea's shader (#784, -find-the-way; StreamSigns, Shaders/SeaStream.hlsl), and the sea's form for what is met now and then (LooksCompiled) drawn only while one is near. Without the switch nothing here runs.
public sealed class SeaStream
{
    public static readonly bool On = CommandLine.Has(StreamSigns.Flag);

    static readonly int MiddleId = Shader.PropertyToID("_SeaStream"), RunId = Shader.PropertyToID("_SeaStreamRun");

    static readonly (Vector2 centre, float radius)[] noIsles = new (Vector2, float)[0];
    SeaCurrents currents;
    int readying = LooksCompiled.ReadyFrames;

    public void Show(int seed, Vector3 eye)
    {
        var scene = new Vector2(eye.x, eye.z);
        var belts = WindBelts.For(seed, Pace.Settings);
        if (currents == null || currents.belts != belts) currents = new SeaCurrents(belts, noIsles);
        bool near = StreamSigns.At(currents, World.Of(scene), World.By, GameClock.World, out var laid);
        Shader.SetGlobalVector(MiddleId, laid.middle);
        Shader.SetGlobalVector(RunId, laid.run);
        LooksCompiled.Stream(near || readying-- > 0);
    }

    public static void None()
    {
        Shader.SetGlobalVector(RunId, Vector4.zero);
        LooksCompiled.Stream(false);
    }
}
