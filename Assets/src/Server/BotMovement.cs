using System.Collections;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class BotMovement : MonoBehaviour
{
   [SerializeField] private float moveSpeed = 2f;
    private Vector2 targetPosition;
    private BotInteractionTalking botinteractiontalking;

    void OnEnable()
    {
        if (botinteractiontalking == null)
        {
            if(GetComponent<BotInteractionTalking>() != null)
            {
                botinteractiontalking = GetComponent<BotInteractionTalking>();
            }
        }

        StartCoroutine(MoveToLocal());
    }
    

    IEnumerator MoveToLocal()
    {
        while (true)
        {
            if(NetworkManager.Singleton.IsServer)
            {
                targetPosition = new Vector2(Random.Range(-3.3f, 3.3f), Random.Range(-3.3f, 3.3f));
            }

            if (botinteractiontalking.IsMoving.Value)
            {
                while (Vector2.Distance(transform.position, targetPosition) > 0.01f)
                {
                    transform.position = Vector2.MoveTowards(transform.position, targetPosition, Time.deltaTime * moveSpeed);
                    yield return null;
                }
            }
            else
            {
                targetPosition = transform.position;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }
}
