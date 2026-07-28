using System; // Necessário para DateTime
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Ping : NetworkBehaviour
{
    private float currentPing;

    private NetworkManager networkManager;

    private struct PingRequest
    {
        public ulong sendTime;
        public bool awaitingResponse;
    }

    private Dictionary<ulong, PingRequest> pendingPings = new Dictionary<ulong, PingRequest>();
    private float lastLogTime;

    public void Initialize(NetworkManager networkManager)
    {
        this.networkManager = networkManager;
    }

    void Start()
    {
        StartCoroutine(showPing());
    }

    [ServerRpc]
    private void SendPingRequestServerRpc(ulong requestId, ulong clientSendTime)
    {
        ReceivePingResponseClientRpc(requestId, clientSendTime);
    }

    [ClientRpc]
    private void ReceivePingResponseClientRpc(ulong requestId, ulong clientSendTime)
    {
        if (pendingPings.TryGetValue(requestId, out var request))
        {
            if (request.awaitingResponse)
            {
                ulong receiveTime = (ulong)(DateTime.UtcNow.Ticks / 10000L);
                float rtt = (float)(receiveTime - request.sendTime);
                currentPing = rtt;

                pendingPings[requestId] = new PingRequest
                {
                    sendTime = request.sendTime,
                    awaitingResponse = false
                };
            }
        }
    }

    IEnumerator showPing()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);

            if (!IsOwner || NetworkManager.Singleton == null) break;

            ulong requestId = (ulong)UnityEngine.Random.Range(1, int.MaxValue);

            ulong sendTime = (ulong)(DateTime.UtcNow.Ticks / 10000L);

            pendingPings[requestId] = new PingRequest
            {
                sendTime = sendTime,
                awaitingResponse = true
            };

            SendPingRequestServerRpc(requestId, sendTime);
            
            print($"Ping atual: {currentPing:F2} ms");

            yield return null;
        }
    }
}