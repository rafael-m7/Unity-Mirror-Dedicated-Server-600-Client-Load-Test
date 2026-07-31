using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class SpawServerLogic : NetworkBehaviour
{
    private GameObject playerPrefab;
    private readonly Dictionary<ulong, GameObject> spawnedPlayers = new Dictionary<ulong, GameObject>();

    public void Initialize(GameObject playerPrefab)
    {
        this.playerPrefab = playerPrefab;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
            return;

        if (playerPrefab == null)
        {
            Debug.LogError("PlayerPrefab not initialized before OnNetworkSpawn.");
            enabled = false;
            return;
        }

        if (playerPrefab.GetComponent<NetworkObject>() == null)
        {
            Debug.LogError("PlayerPrefab is missing a NetworkObject component.");
            enabled = false;
            return;
        }

        NetworkManager.Singleton.OnClientConnectedCallback += SpawnPlayer;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= SpawnPlayer;
        }

        ClearSpawnedPlayers();
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= SpawnPlayer;
        }

        ClearSpawnedPlayers();
    }

    private void ClearSpawnedPlayers()
    {
        foreach (var kvp in spawnedPlayers)
        {
            if (kvp.Value != null)
                Destroy(kvp.Value);
        }

        spawnedPlayers.Clear();
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (playerPrefab == null)
            return;

        GameObject playerInstance = Instantiate(playerPrefab);

        NetworkObject netObj = playerInstance.GetComponent<NetworkObject>();

        if (netObj == null)
        {
            Debug.LogError("PlayerPrefab is missing a NetworkObject component.");
            Destroy(playerInstance);
            return;
        }

        netObj.SpawnWithOwnership(clientId);

        if (spawnedPlayers.TryGetValue(clientId, out GameObject existing) && existing != null)
        {
            Destroy(existing);
        }

        spawnedPlayers[clientId] = playerInstance;
    }
}