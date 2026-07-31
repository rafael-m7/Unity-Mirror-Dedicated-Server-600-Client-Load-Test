using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class AutoConnectClient : MonoBehaviour
{
    [SerializeField] private string serverAddress = "127.0.0.1";

    [SerializeField]
    [Range(0, 65535)]
    private int serverPort = 7780;

    private void Start()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("NetworkManager not found.");
            return;
        }

        if (NetworkManager.Singleton.IsConnectedClient || NetworkManager.Singleton.ShutdownInProgress)
        {
            return;
        }

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        if (transport == null)
        {
            Debug.LogError("UnityTransport not found on NetworkManager.");
            return;
        }

        transport.SetConnectionData(serverAddress, (ushort)serverPort);

        if (!NetworkManager.Singleton.StartClient())
        {
            Debug.LogError("Failed to start client.");
        }
    }
}