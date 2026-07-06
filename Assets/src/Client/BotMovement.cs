using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class BotMovement : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    private Vector2 targetPosition;

    private BotInteractionTalking botinteractiontalking;

    public BotInteractionTalking Initialize(BotInteractionTalking botTalking)
    {
        this.botinteractiontalking = botTalking;

        return botinteractiontalking;
    }

    public override void OnNetworkSpawn()
    {
        var GetMovelocalFunction = MoveToLocal();

        if (IsServer && !botinteractiontalking.IsTaking)
        {
            StartCoroutine(GetMovelocalFunction);
        }
        else if(IsServer && botinteractiontalking.IsTaking)
        {
            StopCoroutine(GetMovelocalFunction);
        }
    }

    IEnumerator MoveToLocal()
    {
        while (true)
        {
            if(IsServer)
            {
                targetPosition = new Vector2(Random.Range(-3.3f, 3.3f), Random.Range(-3.3f, 3.3f));
            }

            while (Vector2.Distance(transform.position, targetPosition) > 0.01f)
            {
                transform.position = Vector2.MoveTowards(transform.position, targetPosition, Time.deltaTime * moveSpeed);
                yield return null;
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
}
