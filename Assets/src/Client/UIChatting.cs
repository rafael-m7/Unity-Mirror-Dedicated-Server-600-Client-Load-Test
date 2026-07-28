
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;


public class UIChatting : MonoBehaviour 
{
    private BotInteractionTalking botInteractionTalking;
    private UIDocument ui;
    private VisualTreeAsset chatBody;
    private Label titleLabel;
    private Camera mainCamera;
    private VisualElement root;
    private VisualElement content;
    private VisualElement GetActualContent;
    int T = 0;
    private List<VisualElement> ContentChats = new List<VisualElement>();
    [SerializeField] private float offset = 50f;
    [SerializeField] private int AmountPollingChatBox;

    public void Initialize(BotInteractionTalking botInteraction, UIDocument uiDoc, VisualTreeAsset Chat)
    {
        this.botInteractionTalking = botInteraction;
        this.ui = uiDoc;
        this.chatBody = Chat;
    }

    private void Awake()
    {
        CreateChatMessage();

        T = 5;
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("[UIChatting] FALHA: Nenhuma Main Camera encontrada na cena.");
        }

    }

    void Start()
    {
        root = ui.rootVisualElement;

        botInteractionTalking.GetBot += (bot) =>
        {
            TakeExactMomentChatMessage(bot);
            OnReadyStartText();
        };
    }

    void Update()
    {
        ShowChatMessage();
    }


    private void OnDisable()
    {
        botInteractionTalking.GetBot -= (bot) =>
        {
            TakeExactMomentChatMessage(bot);
            OnReadyStartText();
        };
    }

    //Create the chat messages for polling and performance code

    private void CreateChatMessage()
    {
        if(root == null || chatBody == null) return;

        for(int i = 0; i < AmountPollingChatBox; i++)
        {
            content = chatBody.CloneTree();
           
            ContentChats.Add(content);
            root.Add(content);
        }
    } 

    //Set the content of the text that can be whatever
    private void OnReadyStartText()
    {
        if(GetActualContent == null) return;

        Dialogue dialog = new Dialogue();

        int rangeIndex = Random.Range(0, dialog.dialog.Count);

        Label textDialog = GetActualContent.Q<Label>("ChatBody-text");
        textDialog.text = dialog.dialog[rangeIndex];

        GetActualContent.Q<Label>("text").text = textDialog.text;
    }

    //Show the UI or not
    private void ShowChatMessage()
    {
        T -= (int)Time.deltaTime * 2;
        
        foreach(var c in ContentChats)
        {
            if (c.visible = true && T <= 0)
            {
                //Check if is the first element than remove it (problem perfomance)
                if(c == ContentChats.First())
                {
                    c.visible = false;
                    c.Clear();

                    T = 5;
                }
            }
            //Get the actual UI yet
            else if(c.visible = true && T >= 0)
            {
                if(c == ContentChats.First())
                {
                    GetActualContent = ContentChats.First();
                }
            }
        }
    }

    //take the exact moment of position on bot and put the message chat on upon up the bot
    private void TakeExactMomentChatMessage(GameObject bot)
    {
        content.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            if(GetActualContent == null) return;

            Vector2 worldpos = mainCamera.WorldToScreenPoint(bot.transform.position);

            Vector2 FinalPos = new Vector2(bot.transform.position.x, worldpos.y + 25);

            float uiX = worldpos.x;
            float uiY = Screen.height - worldpos.y;

            GetActualContent.style.position = Position.Absolute;

            float width = GetActualContent.resolvedStyle.width;
            GetActualContent.style.left = uiX - (width / 2f);

            GetActualContent.style.top = uiY + 25f;
        });
    }
}