using Unity.Netcode;
using UnityEngine;

public class BootstrapServer : MonoBehaviour
{
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private SpawServerLogic _SpawnServerLogic;

    void Awake()
    {
        _SpawnServerLogic.Initialize(_playerPrefab);
    }
}
