// The network's second scene part (R02): each boat laid to play together (SceneBuild.Networked) the host's to run, its place and body sent to the others (NetBoat).
using UnityEngine;

public class NetBoatsPart : ScenePart
{
    public override int Order => 920;

    public override void Lay(SceneBuild scene)
    {
        foreach (var b in scene.Networked)
        {
            b.gameObject.AddComponent<Unity.Netcode.NetworkObject>().AutoObjectParentSync = false;
            var moved = b.gameObject.AddComponent<Unity.Netcode.Components.NetworkTransform>();
            moved.SyncScaleX = moved.SyncScaleY = moved.SyncScaleZ = false;
            b.gameObject.AddComponent<Unity.Netcode.Components.NetworkRigidbody>();
            b.gameObject.AddComponent<NetBoat>();
        }
    }
}
