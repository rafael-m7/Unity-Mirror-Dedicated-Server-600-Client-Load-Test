using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class BotInteractionTalking : NetworkBehaviour
{
    public delegate void StateUpdateBotRuntime(GameObject bot, bool move, bool talking);
    public delegate void GetNearestBot(GameObject bot);

    public event GetNearestBot GetBot;
    public event StateUpdateBotRuntime StateUpdateRuntimeStart;

    public static readonly HashSet<BotInteractionTalking> ActiveBots = new HashSet<BotInteractionTalking>();

    private enum BotState { Moving, Talking, Cooldown }

    [SerializeField] private float radius = 2.5f;
    [SerializeField] private float updateInterval = 0.05f;
    [SerializeField] private float talkingDuration = 5f;
    [SerializeField] private float cooldownDuration = 3f;
    [SerializeField] private bool debugLog = true;

    public NetworkVariable<bool> IsTalking = new NetworkVariable<bool>(false);
    public NetworkVariable<bool> IsMoving = new NetworkVariable<bool>(true);

    private GameObject currentNearBot;
    private GameObject lastNearBot;
    private Coroutine stateCoroutine;

    private BotState state = BotState.Moving;
    private float stateEndTime;
    private float nextDiagnosticLog;

    private readonly List<BotInteractionTalking> snapshot = new List<BotInteractionTalking>();

    public override void OnNetworkSpawn()
    {
        ActiveBots.Add(this);

        if (debugLog)
            Debug.Log($"[BOT] Spawn '{gameObject.name}' | IsServer={IsServer} | ActiveBots={ActiveBots.Count}");

        if (IsServer)
        {
            stateCoroutine = StartCoroutine(UpdateStateRoutine());
        }
    }

    public override void OnNetworkDespawn()
    {
        ActiveBots.Remove(this);
        StopStateCoroutine();
    }

    private void OnDestroy()
    {
        ActiveBots.Remove(this);
        StopStateCoroutine();
    }

    private void StopStateCoroutine()
    {
        if (stateCoroutine != null)
        {
            StopCoroutine(stateCoroutine);
            stateCoroutine = null;
        }
    }

    private IEnumerator UpdateStateRoutine()
    {
        var wait = new WaitForSeconds(updateInterval);

        while (true)
        {
            switch (state)
            {
                case BotState.Moving:
                    HandleMoving();
                    break;
                case BotState.Talking:
                    HandleTalking();
                    break;
                case BotState.Cooldown:
                    HandleCooldown();
                    break;
            }

            if (debugLog && Time.time >= nextDiagnosticLog)
            {
                nextDiagnosticLog = Time.time + 2f;
                Debug.Log($"[BOT] '{gameObject.name}' | state={state} | ActiveBots={ActiveBots.Count} | IsMoving={IsMoving.Value} | IsTalking={IsTalking.Value}");
            }

            yield return wait;
        }
    }

    private void HandleMoving()
    {
        GameObject nearest = GetBotNearest();

        if (nearest != null)
        {
            state = BotState.Talking;
            stateEndTime = Time.time + talkingDuration;
            IsMoving.Value = false;
            IsTalking.Value = true;
            StateUpdateRuntimeStart?.Invoke(nearest, false, true);

            if (debugLog)
                Debug.Log($"[BOT] '{gameObject.name}' encontrou '{nearest.name}'. Conversando.");
        }
    }

    private void HandleTalking()
    {
        if (Time.time >= stateEndTime)
        {
            state = BotState.Cooldown;
            stateEndTime = Time.time + cooldownDuration;
            IsMoving.Value = true;
            IsTalking.Value = false;
            StateUpdateRuntimeStart?.Invoke(null, true, false);

            if (debugLog)
                Debug.Log($"[BOT] '{gameObject.name}' terminou conversa. Andando.");
        }
    }

    private void HandleCooldown()
    {
        if (Time.time >= stateEndTime)
        {
            state = BotState.Moving;
        }
    }

    public GameObject GetBotNearest()
    {
        snapshot.Clear();
        snapshot.AddRange(ActiveBots);

        float closestSqrDist = radius * radius;
        GameObject nearest = null;
        Vector2 myPos = transform.position;

        foreach (var other in snapshot)
        {
            if (other == null || other == this || !other.IsSpawned || other.gameObject == gameObject)
                continue;

            float sqrDist = ((Vector2)other.transform.position - myPos).sqrMagnitude;

            if (sqrDist < closestSqrDist)
            {
                closestSqrDist = sqrDist;
                nearest = other.gameObject;
            }
        }

        lastNearBot = currentNearBot;
        currentNearBot = nearest;

        GetBot?.Invoke(currentNearBot);

        return currentNearBot;
    }
}

public class Dialogue
{
    public List<string> dialog = new List<string>();

    public Dialogue()
    {
        dialog.Add("Hello!");
        dialog.Add("Do you like coffee?");
        dialog.Add("What's up bro!");
        dialog.Add("Bro your hair is very cool!");
    }
}