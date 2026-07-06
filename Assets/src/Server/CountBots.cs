using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class CountBots : NetworkBehaviour
{
    int countBots = 0;

    public delegate void OnCountBots(int count);
    public static event OnCountBots OnCountBotsEvent;

    void Start()
    {
        StartCoroutine(CountPlayersOnConsole());
    }

    IEnumerator CountPlayersOnConsole()
    {
        while (true)
        {
            yield return new WaitForSeconds(1.2f);
        
            countBots = NetworkManager.Singleton.ConnectedClientsList.Count;

            OnCountBotsEvent?.Invoke(countBots);

            print("Current Bots count: " + countBots);
        }
    }
}
