using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIChatting : MonoBehaviour
{
    [SerializeField] private UIDocument ui;
    [SerializeField] private VisualTreeAsset chatBody;
    [SerializeField] private float offset = 25f;
    [SerializeField] private int amountPollingChatBox = 5;
    [SerializeField] private bool debugLog = true;

    private Camera mainCamera;
    private VisualElement root;
    private Dialogue dialogue;
    private float nextClientLog;

    private class ChatSlot
    {
        public VisualElement element;
        public GameObject targetBot;
        public bool active;
    }

    private readonly List<ChatSlot> slots = new List<ChatSlot>();
    private readonly Dictionary<BotInteractionTalking, ChatSlot> activeSlots = new Dictionary<BotInteractionTalking, ChatSlot>();
    private readonly List<BotInteractionTalking> toRemove = new List<BotInteractionTalking>();
    private readonly List<BotInteractionTalking> botSnapshot = new List<BotInteractionTalking>();

    private void Awake()
    {
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("[UIChatting] Nenhuma Main Camera encontrada.");
        }
    }

    private void Start()
    {
        if (ui == null || chatBody == null)
        {
            Debug.LogError("[UIChatting] Atribua UIDocument e VisualTreeAsset no Inspector.");
            enabled = false;
            return;
        }

        root = ui.rootVisualElement;
        dialogue = new Dialogue();
        CreatePool();
    }

    private void CreatePool()
    {
        for (int i = 0; i < amountPollingChatBox; i++)
        {
            VisualElement element = chatBody.CloneTree();
            element.style.position = Position.Absolute;
            element.visible = false;
            root.Add(element);
            slots.Add(new ChatSlot { element = element });
        }
    }

    private void Update()
    {
        botSnapshot.Clear();
        botSnapshot.AddRange(BotInteractionTalking.ActiveBots);

        if (debugLog && Time.time >= nextClientLog)
        {
            nextClientLog = Time.time + 2f;
            Debug.Log($"[UI-CLIENT] Total de bots visíveis: {botSnapshot.Count}");

            foreach (var bot in botSnapshot)
            {
                if (bot == null)
                    continue;

                Debug.Log($"[UI-CLIENT] '{bot.gameObject.name}' | IsMoving={bot.IsMoving.Value} | IsTalking={bot.IsTalking.Value}");
            }
        }

        toRemove.Clear();

        foreach (var kvp in activeSlots)
        {
            BotInteractionTalking bot = kvp.Key;
            ChatSlot slot = kvp.Value;

            if (bot == null || !bot.IsTalking.Value)
            {
                HideSlot(slot);
                toRemove.Add(bot);
                continue;
            }

            UpdatePosition(slot);
        }

        foreach (var bot in toRemove)
        {
            activeSlots.Remove(bot);
        }

        foreach (var bot in botSnapshot)
        {
            if (bot == null || !bot.IsTalking.Value)
                continue;

            if (activeSlots.ContainsKey(bot))
                continue;

            ChatSlot slot = GetFreeSlot();

            if (slot == null)
                continue;

            slot.targetBot = bot.gameObject;
            slot.active = true;
            slot.element.visible = true;
            SetRandomText(slot.element);
            activeSlots[bot] = slot;
            UpdatePosition(slot);
        }
    }

    private ChatSlot GetFreeSlot()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (!slots[i].active)
                return slots[i];
        }

        return null;
    }

    private void HideSlot(ChatSlot slot)
    {
        slot.active = false;
        slot.targetBot = null;
        slot.element.visible = false;
    }

    private void SetRandomText(VisualElement element)
    {
        int index = Random.Range(0, dialogue.dialog.Count);
        string message = dialogue.dialog[index];

        Label body = element.Q<Label>("ChatBody-text");
        if (body != null)
            body.text = message;

        Label title = element.Q<Label>("text");
        if (title != null)
            title.text = message;
    }

    private void UpdatePosition(ChatSlot slot)
    {
        if (mainCamera == null || slot.targetBot == null)
            return;

        Vector3 screenPos = mainCamera.WorldToScreenPoint(slot.targetBot.transform.position);

        if (screenPos.z < 0f)
        {
            slot.element.visible = false;
            return;
        }

        slot.element.visible = true;

        IPanel panel = ui.rootVisualElement.panel;
        Vector2 panelPos = panel != null
            ? RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPos.x, screenPos.y))
            : new Vector2(screenPos.x, Screen.height - screenPos.y);

        float width = slot.element.resolvedStyle.width;
        float height = slot.element.resolvedStyle.height;

        slot.element.style.left = panelPos.x - (width * 0.5f);
        slot.element.style.top = panelPos.y - height - offset;
    }
}