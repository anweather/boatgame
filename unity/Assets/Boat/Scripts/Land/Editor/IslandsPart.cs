// The islands' scene part (R02): the ground coloured by what it is (sand, grass, rock, reef), the grass, and the palms behind the beaches, their leaves the material library's leaf.
using UnityEngine;
using static SceneKit;

public class IslandsPart : ScenePart
{
    public override int Order => 600;

    public override void Lay(SceneBuild scene)
    {
        var bed = new GameObject("Islands").AddComponent<Islands>();
        bed.material = Mat("Land", Shader.Find("Boat/Land"), Color.white);
        bed.material.SetColor("_Lush", new Color(0.09f, 0.22f, 0.07f));
        bed.material.SetColor("_Dry", new Color(0.52f, 0.5f, 0.27f));
        bed.material.SetColor("_Earth", new Color(0.43f, 0.34f, 0.23f));
        bed.fallsWater = Mat("Falls water", Shader.Find("Boat/Falls Water"), Color.white);
        bed.fallsMist = Mat("Falls mist", Shader.Find("Boat/Falls Mist"), Color.white);
        bed.gorgeFalls = Mat("Gorge falls", Shader.Find("Boat/Gorge Falls"), Color.white);
        bed.gorgeWater = Mat("Gorge water", Shader.Find("Boat/Gorge Water"), Color.white);
        bed.gorgeThings = Mat("Gorge things", Shader.Find("Boat/Gorge Things"), Color.white);
        bed.cliffBirds = Mat("Cliff birds", Shader.Find("Boat/Cliff Birds"), Color.white);
        bed.blownFalls = Mat("Blown falls", Shader.Find("Boat/Blown Falls"), Color.white);
        bed.cliffRock = Mat("Cliff rock", Shader.Find("Boat/Cliff Rock"), Color.white);
        bed.brokenCliff = Mat("Broken cliff", Shader.Find("Boat/Broken Cliff"), Color.white);
        bed.brokenCliff.enableInstancing = true;
        bed.grass = Mat("Grass", Shader.Find("Boat/Grass"), Color.white);
        bed.grass.SetColor("_Lush", new Color(0.09f, 0.22f, 0.07f));
        bed.grass.SetColor("_Dry", new Color(0.52f, 0.5f, 0.27f));
        bed.grass.SetColor("_Earth", new Color(0.43f, 0.34f, 0.23f));
        bed.palmTrunk = Mat("Palm trunk", Palm(), new Color(0.47f, 0.4f, 0.31f), smoothness: 0.05f, texture: Tex(PalmPaint.Bark(), clampUp: true));
        var leaf = Swatches.Of(Substance.Leaf);
        bed.palmLeaf = Mat("Palm leaf", Kit(), leaf.colour, smoothness: leaf.gloss);
        bed.palmLeaf.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Back);
        bed.palmFrond = Mat("Palm frond", Palm(), Color.white, smoothness: 0.25f, texture: Tex(PalmPaint.Frond()));
        bed.palmFrond.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Back);
        bed.palmTrunk.enableInstancing = true;
        bed.palmLeaf.enableInstancing = true;
        bed.palmFrond.enableInstancing = true;
    }
}
