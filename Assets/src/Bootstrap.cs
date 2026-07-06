using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private BotInteractionTalking _BotInteraction;
    [SerializeField] private BotMovement _BotMovement;
    
    [SerializeField] private UIChatting _UiChatting;
    [SerializeField] private UIDocument _UiChat;
    [SerializeField] private UIDocument _uipanel;


    void Awake()
    {
        _BotMovement.Initialize(_BotInteraction);
        _UiChatting.Initialize(_BotInteraction, _UiChat, _uipanel);
    }
}
