using UnityEngine;

// The pieces of the players' body (Look/RobotBody): the figure and its three motions, found by the
// builder and kept in the scene. (In a file of its own: a build loses a component that shares one.)
public class RobotKit : MonoBehaviour
{
    public GameObject figure;
    public AnimationClip idle, walk, run;
    [Tooltip("What the figure is dressed in (Look/RobotBody.Dress): woven cloth for its wrap, straw for its hat.")]
    public Material cloth, straw;
    [Tooltip("The people in the robot's place (-people, #149): the two sailors and their colours.")]
    public GameObject man, woman;
    public Texture2D manColours, womanColours;

    public static RobotKit Instance { get; private set; }
    public GameObject PersonOf(PlayerFigures.Figure f) => f == PlayerFigures.Figure.Man ? man : woman;
    public Texture2D ColoursOf(PlayerFigures.Figure f) => f == PlayerFigures.Figure.Man ? manColours : womanColours;
    public bool Whole => figure != null && idle != null && walk != null && run != null;

    void Awake() => Instance = this;
}
