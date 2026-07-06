using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class UIChatting : NetworkBehaviour
{
    private BotInteractionTalking botinteractiontalking;
    private Vector2 SelfPositionSet = Vector2.zero;
    private UIDocument uichat;
    private UIDocument uipanel;
    private VisualElement element;

    private Dialogue dialogue;

    public void Initialize(BotInteractionTalking BotTalking, UIDocument uichat, UIDocument uipanel)
    {
        this.botinteractiontalking = BotTalking;
        this.uichat = uichat;
        this.uipanel = uipanel;
    }

    void OnEnable()
    {
        dialogue = new Dialogue();

        element = uichat.rootVisualElement;
        SelfPositionSet = transform.position;

        element.RegisterCallback<GeometryChangedEvent>(OnPanelInialized);

        botinteractiontalking.StartTalking += () => SetText(dialogue);

    }

    void OnDisable()
    {
        botinteractiontalking.StartTalking -= () => SetText(dialogue);
    }


    public void SetText(Dialogue dialogue)
    {
        Label title = element.Q<Label>("text");

        if(title == null) return;
        int random = Random.Range(0, dialogue.dialog.Count);


        switch (random)
        {
            case 0:
            title.text = dialogue.dialog[0];
            break;
            case 1:
            title.text = dialogue.dialog[1];
            break;
            case 2:
            title.text = dialogue.dialog[2];
            break;
            case 3:
            title.text = dialogue.dialog[3];
            break;
        }
    }

    private void OnPanelInialized(GeometryChangedEvent evt)
    {
        element.UnregisterCallback<GeometryChangedEvent>(OnPanelInialized);
    }

    // Deixa isso para depois //
    private Vector2 SetPositionChatBox(Vector2 position)
    {
        if(element.panel == null) return Vector2.zero;

        Vector2 panelpos = element.worldBound.position;

        //make the chatbox follow the player position with offset
        uichat.rootVisualElement.style.left = position.x - panelpos.x;
        uichat.rootVisualElement.style.top = position.y - panelpos.y;

        return RuntimePanelUtils.ScreenToPanel(element.panel, panelpos);
    }
}
