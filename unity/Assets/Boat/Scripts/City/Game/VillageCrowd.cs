using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The village's people past a few metres, and everybody's shadow (#149, CrowdMesh, CrowdBake, Boat/Crowd Person), put into as few draws as they need by VillageCrowdLaid (#607): whatever they wear and however far they are, one mesh, one look (Resources/Crowd person), one picture of colours and one book of acts, a page a build; one draw for who is seen, two for the sun's shade, and one for what hands hold; the whole bodies near by lend it their shadows, and past those a person's shade is thrown by a third of their triangles (602, CrowdMesh.shade). Past CityFolk.MiddleTo a build that has a lighter figure (CrowdPacked.lighter, LighterFolk) is drawn as that, and past CrowdCost.Baked as the lightest in its own clothes; one that has none, as the cities' own plain shape.
public sealed class VillageCrowd : System.IDisposable
{
    readonly List<LivePerson> people;
    readonly VillageCrowdLaid laid;
    readonly CrowdTogetherDrawn crowd;
    readonly HeldTogetherDrawn things;
    readonly Material look, thingLook, plainSkin, plainCloth;
    readonly Mesh plain;
    readonly Texture2D colours, thingColours, skinColour, clothColour;
    readonly Texture2DArray acts;
    readonly List<Matrix4x4> plainAt = new();
    readonly TurnsAhead turns = new();
    int shapedIn = -1;

    public VillageCrowd(Shader look, Material things, IReadOnlyDictionary<string, CrowdPacked> packed, IReadOnlyDictionary<string, CrowdBake> bakes, List<LivePerson> people, bool wet = false, bool letsMovesGo = false)
    {
        this.people = people;
        laid = new VillageCrowdLaid(packed, bakes, people, wet, MayShape);
        crowd = new CrowdTogetherDrawn(laid.crowd, "Villagers", "villagers");
        this.things = new HeldTogetherDrawn(laid.things, "What villagers hold", "what villagers hold");
        colours = Squares(laid.colours, laid.wide, laid.high);
        acts = new Texture2DArray(bakes[laid.names[0]].Width, laid.moments, laid.names.Length, TextureFormat.RGBAHalf, false, true) { name = "Villagers' acts", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        this.look = new Material(look) { name = "Villagers" };
        this.look.SetTexture("_BaseMap", colours);
        this.look.SetTexture("_CrowdBones", acts);
        for (int k = 0; k < laid.names.Length; k++)
        {
            int page = k;
            string name = laid.names[k];
            var bake = laid.BakeOf(name);
            turns.Put(name, new System.Action[] { () => Page(page, bake, letsMovesGo), () => laid.Ready(name) });
        }
        thingLook = new Material(things) { name = "What villagers hold" };
        thingLook.SetTexture("_BaseMap", thingColours = Squares(PersonThings.Colours));
        plain = PeopleShapes.Far("Villager far");
        plainSkin = new Material(things) { name = "Villager far skin", enableInstancing = true };
        plainCloth = new Material(things) { name = "Villager far cloth", enableInstancing = true };
        plainSkin.SetTexture("_BaseMap", skinColour = Squares(new Color32[] { Swatches.Of(Substance.Skin).colour }));
        plainCloth.SetTexture("_BaseMap", clothColour = Squares(new Color32[] { Swatches.Of(Substance.Cloth).colour }));
        foreach (var m in new[] { this.look, thingLook, plainSkin, plainCloth }) m.SetFloat("_Smoothness", PersonPart.VillagersGloss);
    }

    void Page(int page, CrowdBake bake, bool letsGo)
    {
        CityFolkDrawn.Page(acts, page, bake.halves, bake.Width, bake.rows);
        if (letsGo) bake.Handed();
    }

    public bool Waits => turns.Waiting > 0;

    public void Step() => turns.Step();

    public bool Whole(int i) => turns.Done(people[i].row.model);

    bool MayShape()
    {
        if (GameClock.Scripted) return true;
        if (shapedIn == GameClock.Frame) return false;
        shapedIn = GameClock.Frame;
        return true;
    }

    public void Begin()
    {
        plainAt.Clear();
        var cam = Camera.main;
        laid.Begin(cam != null ? cam.transform.position : Vector3.zero, cam != null ? CityFolkDrawn.Sight(cam) : default);
    }

    public void Stool(LivePost post) => laid.Stool(post);

    public void Person(int i, LiveNow n, bool hat, float metres, bool shades = true) => laid.Person(i, n, hat, shades, metres);

    public void Shadow(int i, LiveNow n, bool hat) => laid.Shadow(i, n, hat);

    public void Plain(int i, LiveNow n)
    {
        if (laid.Afar(i, n)) return;
        float tall = people[i].frame.height * (n.act.Seated ? 0.8f : n.act.posture is Posture.Floor or Posture.KneesUp or Posture.Squat or Posture.Kneel or Posture.Curled or Posture.Back ? 0.55f : 1f);
        plainAt.Add(Matrix4x4.TRS(n.at, n.Turned, new Vector3(tall, tall, tall)));
    }

    public void Things(LiveNow n, PersonPose pose) => laid.Things(n, pose);

    public void Lies(PersonThing t, Vector3 at, Quaternion turn, float size = 1f) => laid.Lies(t, at, turn, size);

    static Texture2D Squares(Color32[] colours, int wide = 0, int high = 1)
    {
        var t = new Texture2D(wide > 0 ? wide : colours.Length, high, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        t.SetPixels32(colours);
        t.Apply(false, true);
        return t;
    }

    public void Draw(int layer)
    {
        laid.End();
        crowd.Hand();
        crowd.Draw(CrowdSet.Picture, look, ShadowCastingMode.Off, layer);
        crowd.Shades(look, layer);
        things.Draw(thingLook, layer);
        if (plainAt.Count == 0) return;
        for (int part = 0; part < PeopleShapes.Parts; part++)
        {
            if (plain.GetIndexCount(part) == 0) continue;
            var how = new RenderParams(part == PeopleShapes.Skin ? plainSkin : plainCloth) { layer = layer, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off };
            DrawsTold.Tell("villagers afar", how, plain, part, plainAt);
            Graphics.RenderMeshInstanced(how, plain, part, plainAt);
        }
    }

    public void Dispose()
    {
        crowd.Dispose();
        things.Dispose();
        foreach (var o in new Object[] { look, thingLook, plainSkin, plainCloth, plain, colours, thingColours, skinColour, clothColour, acts })
            if (o != null) Object.Destroy(o);
    }
}
