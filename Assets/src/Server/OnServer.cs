using Unity.Netcode;
using UnityEngine;

public class OnServer : MonoBehaviour
{
    public delegate void OnServerBehaviour();

    public static event OnServerBehaviour OnServerStart;
    public static event OnServerBehaviour OnServerStop;

    private void Start()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("NetworkManager not found.");
            return;
        }

        if (NetworkManager.Singleton.IsListening || NetworkManager.Singleton.ShutdownInProgress)
        {
            return;
        }

        if (!NetworkManager.Singleton.StartServer())
        {
            Debug.LogError("Failed to start server.");
            return;
        }

        OnServerStart?.Invoke();

        NetworkManager.Singleton.OnServerStopped += HandleServerStopped;
    }

    private void HandleServerStopped(bool _)
    {
        OnServerStop?.Invoke();
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStopped -= HandleServerStopped;
        }
    }
}