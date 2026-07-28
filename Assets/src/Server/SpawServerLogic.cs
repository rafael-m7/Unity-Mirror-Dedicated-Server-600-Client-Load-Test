using Unity.Netcode;
using UnityEngine;

public class SpawServerLogic : MonoBehaviour
{
    private GameObject playerPrefab;
    private GameObject client;

    public void Initialize(GameObject playerPrefab)
    {
        this.playerPrefab = playerPrefab;
    }

    void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += SpawnPlayer;
    }

    private void SpawnPlayer(ulong clientid)
    {
        GameObject playerInstance = Instantiate(playerPrefab);

        NetworkObject netObj = playerInstance.GetComponent<NetworkObject>();

        
        if (netObj != null)
        {
            netObj.SpawnWithOwnership(clientid);
        
            client = playerInstance; 
        }
        else
        {
            Debug.LogError("PlayerPrefab is missing a NetworkObject component!");
            Destroy(playerInstance);
        }
    }
}
