// The network's scene part (R02, D1, Scripts/Net): the network's manager and how players meet, the world's clock, and the player every machine has one of (NetSailor, a prefab made here and kept in git: its id must be the same on every machine).
using UnityEditor;
using UnityEngine;
using static SceneKit;

public class NetPart : ScenePart
{
    public override int Order => 900;

    public override void Lay(SceneBuild scene)
    {
        var netGo = new GameObject("Network");
        var manager = netGo.AddComponent<Unity.Netcode.NetworkManager>();
        var transport = netGo.AddComponent<Unity.Netcode.Transports.UTP.UnityTransport>();
        transport.MaxPacketQueueSize = 512;
        var player = NetPlayerPrefab();
        manager.NetworkConfig = new Unity.Netcode.NetworkConfig { NetworkTransport = transport, PlayerPrefab = player, ConnectionApproval = true };
        manager.NetworkConfig.Prefabs.Add(new Unity.Netcode.NetworkPrefab { Prefab = player });
        netGo.AddComponent<NetSession>();
        var world = new GameObject("Net world");
        world.AddComponent<Unity.Netcode.NetworkObject>();
        world.AddComponent<NetWorld>();
    }

    static GameObject NetPlayerPrefab()
    {
        const string path = Folder + "/Prefabs/NetSailor.prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null && existing.GetComponent<NetSailor>() != null) return existing;
        if (!AssetDatabase.IsValidFolder(Folder + "/Prefabs")) AssetDatabase.CreateFolder(Folder, "Prefabs");
        var go = new GameObject("NetSailor");
        go.AddComponent<Unity.Netcode.NetworkObject>();
        go.AddComponent<NetSailor>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }
}
