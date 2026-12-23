using System.Collections.Generic;
using UnityEngine;

// The pieces of the players' body (Look/RobotBody): the figure and its three motions, found by the
// builder and kept in the scene. (In a file of its own: a build loses a component that shares one.)
public class RobotKit : MonoBehaviour
{
    public GameObject figure;
    public AnimationClip idle, walk, run;
    [Tooltip("What the figure is dressed in (Look/RobotBody.Dress): woven cloth for its wrap, straw for its hat.")]
    public Material cloth, straw;
    [Tooltip("The people in the robot's place (-people, #149): the models by the names people.txt gives them, their moves, and the numbers they are made from.")]
    public GameObject[] people = new GameObject[0];
    public TextAsset[] moves = new TextAsset[0];
    public TextAsset peopleRows, peopleParts, bodies;

    public static RobotKit Instance { get; private set; }

    PeopleRows rows;
    PersonMoves read;
    Dictionary<string, PersonFrame> frames;

    public PeopleRows Rows => rows ??= peopleRows != null && peopleParts != null ? new PeopleRows(peopleRows.text, peopleParts.text) : null;

    public PersonMoves Moves
    {
        get
        {
            if (read != null) return read;
            read = new PersonMoves();
            foreach (var m in moves) if (m != null) read.Add(m.name, m.bytes);
            return read;
        }
    }

    public PersonFrame FrameOf(string model) => (frames ??= bodies != null ? PersonFrame.Read(bodies.text) : new Dictionary<string, PersonFrame>()).TryGetValue(model, out var f) ? f : null;

    public PersonRow PersonOf(int player) => Rows == null ? null : PlayerFigures.Of(Rows, Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed, player);

    public GameObject ModelOf(PersonRow p)
    {
        foreach (var m in people) if (m != null && p != null && m.name == p.model) return m;
        return null;
    }

    public Texture2D ColoursOf(PersonRow p)
    {
        var t = new Texture2D(PeopleRows.Side, PeopleRows.Side, TextureFormat.RGBA32, false) { name = p.name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        t.SetPixels32(Rows.Painted(p));
        t.Apply(false, true);
        return t;
    }
    public bool Whole => figure != null && idle != null && walk != null && run != null;

    void Awake() => Instance = this;
}
