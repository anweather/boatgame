using UnityEngine;

// The pieces of the players' body (Look/RobotBody): the figure and its three motions, found by the
// builder and kept in the scene. (In a file of its own: a build loses a component that shares one.)
public class RobotKit : MonoBehaviour
{
    public GameObject figure;
    public AnimationClip idle, walk, run;
    [Tooltip("What the figure is dressed in (Look/RobotBody.Dress): woven cloth for its wrap, straw for its hat.")]
    public Material cloth, straw;

    public static RobotKit Instance { get; private set; }
    public bool Whole => figure != null && idle != null && walk != null && run != null;

    void Awake() => Instance = this;
}
