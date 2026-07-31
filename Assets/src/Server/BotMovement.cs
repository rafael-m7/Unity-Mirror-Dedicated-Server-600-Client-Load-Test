using System.Collections;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class BotMovement : NetworkBehaviour
{
    // ── Configuração ────────────────────────────────────────────────────
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float arrivalThreshold = 0.01f;
    [SerializeField] private float newTargetDelay = 0.5f;
    [SerializeField] private Vector2 areaBounds = new Vector2(3.3f, 3.3f);

    // ── Referências ─────────────────────────────────────────────────────
    private BotInteractionTalking botInteractionTalking;
    private NetworkTransform networkTransform;

    // ── Estado ──────────────────────────────────────────────────────────
    private Vector2 targetPosition;
    private Coroutine moveToTargetCoroutine;

    // Cache para evitar alocação por iteração
    private WaitForSeconds targetDelay;

    // ── Ciclo de vida Netcode ───────────────────────────────────────────
    public override void OnNetworkSpawn()
    {
        // Resolve referências uma única vez
        botInteractionTalking = GetComponent<BotInteractionTalking>();
        networkTransform      = GetComponent<NetworkTransform>();

        if (botInteractionTalking == null)
        {
            Debug.LogError($"[BotMovement] '{nameof(BotInteractionTalking)}' não encontrado em '{gameObject.name}'.", this);
            enabled = false;
            return;
        }

        if (networkTransform == null)
        {
            Debug.LogError($"[BotMovement] '{nameof(NetworkTransform)}' não encontrado em '{gameObject.name}'.", this);
            enabled = false;
            return;
        }

        targetDelay = new WaitForSeconds(newTargetDelay);

        // Movimento é autoridade do servidor
        if (IsServer)
        {
            moveToTargetCoroutine = StartCoroutine(MoveToTargetRoutine());
        }
    }

    public override void OnNetworkDespawn()
    {
        StopMoveCoroutine();
    }

    private void OnDestroy()
    {
        StopMoveCoroutine();
    }

    private void StopMoveCoroutine()
    {
        if (moveToTargetCoroutine != null)
        {
            StopCoroutine(moveToTargetCoroutine);
            moveToTargetCoroutine = null;
        }
    }

    // ── Loop de movimento (somente servidor) ────────────────────────────
    private IEnumerator MoveToTargetRoutine()
    {
        while (true)
        {
            // Escolhe novo alvo aleatório dentro da área
            targetPosition = new Vector2(
                Random.Range(-areaBounds.x, areaBounds.x),
                Random.Range(-areaBounds.y, areaBounds.y)
            );

            // Aguarda até que o bot esteja em estado de movimento
            yield return WaitUntilMoving();

            // Move em direção ao alvo
            while (Vector2.Distance(transform.position, targetPosition) > arrivalThreshold)
            {
                // Se parar de mover no meio do trajeto, interrompe e escolhe novo alvo
                if (!botInteractionTalking.IsMoving.Value)
                    break;

                transform.position = Vector2.MoveTowards(
                    transform.position,
                    targetPosition,
                    Time.deltaTime * moveSpeed
                );

                yield return null;
            }

            yield return targetDelay;
        }
    }

    // ── Helper: aguarda até IsMoving == true ────────────────────────────
    private IEnumerator WaitUntilMoving()
    {
        while (!botInteractionTalking.IsMoving.Value)
        {
            yield return null;
        }
    }
}