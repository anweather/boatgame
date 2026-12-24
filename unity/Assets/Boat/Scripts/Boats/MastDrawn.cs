using UnityEngine;

// One of a boat's masts as it is drawn (BoatRig): its rig turned as it falls, the boom or yard its sail hangs from, the sail's cloth and bolt rope with their points, its pennant, and how full, how shaken and which side of the mast the cloth is.
public sealed class MastDrawn
{
    public Transform rig, boom, yard, sail, pennant;
    public Mesh mesh, trim;
    public Vector3[] points;
    public float fill, shiver, ahead = 1f;

    public Vector3 Port => boom.TransformPoint(points[0]);
    public Vector3 FootsMiddle => boom.TransformPoint(points[SailShape.Across / 2]);
    public Vector3 Starboard => boom.TransformPoint(points[SailShape.Across]);

    public Vector3 NearestClew(Vector3 to)
    {
        Vector3 port = Port, starboard = Starboard;
        return (port - to).sqrMagnitude < (starboard - to).sqrMagnitude ? port : starboard;
    }
}
