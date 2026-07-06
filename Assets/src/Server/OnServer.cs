using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class OnServer : NetworkBehaviour
{
    public delegate void OnServerBehaviour();

    public static event OnServerBehaviour OnServerStart;
    public static event OnServerBehaviour OnServerStop;


    void Start()
    {
        if(!NetworkManager.Singleton.IsListening) NetworkManager.Singleton.StartServer();
    }
}
