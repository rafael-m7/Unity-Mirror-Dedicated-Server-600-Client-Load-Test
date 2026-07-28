using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class BootstrapClient : MonoBehaviour
{
    [SerializeField] private BotMovement _BotMovement;
    [SerializeField] private BotInteractionTalking _BotInteractionTalking;
    [SerializeField] private UIChatting _UIChatting;
    [SerializeReference] private UIDocument _UI;
    [SerializeReference] private VisualTreeAsset _UIChat;


    
    void Awake()
    {
        _UIChatting.Initialize(_BotInteractionTalking, _UI, _UIChat);
    }
}
