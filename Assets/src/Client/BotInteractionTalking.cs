using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// That class it´s only to notify other class when the actual bot came close other bot
/// start a little conversation between the bots if one bot it´s nearest than other.
/// the function 'GetBotNearest' is responsible to get the nearest other bot
/// that also set position of text box upon the bots and following their position
/// </summary>/

public class BotInteractionTalking : MonoBehaviour
{
    public delegate void OnTalkingEventhandle();
    public delegate void OnMovementEventHandler();

    public delegate void StateUpdateBotRuntime();

    public event OnMovementEventHandler StartMove;
    public event OnMovementEventHandler StopMove;

    public event OnTalkingEventhandle StartTalking;
    public event OnTalkingEventhandle StopTalking;

    public delegate void GetNearestBot(GameObject Bot);
    public event GetNearestBot GetBot;

    public event StateUpdateBotRuntime State;
    
    private GameObject GetCurrentNearBot;
    private GameObject GetLastNearBot;
    [SerializeField] private LayerMask LayerBots;
    private float Radiu = 10f;
    private float distance;

    private float timeSinceTalkingStarted = 0f;
    private const float TALKING_DURATION = 5f;

    public bool IsTaking = false;
    public NetworkVariable<bool> IsMoving = new NetworkVariable<bool>(false);

    void Start()
    {
        StartCoroutine(DetectBots());
    }

    void Awake()
    {
        State += () =>
        {
            var getbot = GetBotNearest();
            UpdateStateCommunication(getbot);
            print(getbot); 
        };

        StartTalking += EnableTalking;
        StopTalking += DisableTalking;

        StartMove += EnableMove;
        StopMove += DisableMove;
    }

    void OnDisable()
    {
        StartTalking -= EnableTalking;
        StopTalking -= DisableTalking;

        StartMove -= EnableMove;
        StopMove -= DisableMove;

        State -= () =>
        {
            var getbot = GetBotNearest();
            UpdateStateCommunication(getbot);

            print(getbot);  
        };
    }

    public void DisableTalking() { IsTaking = false;}
    public void EnableTalking() { IsTaking = true;}

    public void EnableMove() {IsMoving.Value = true;}
    public void DisableMove() {IsMoving.Value = false;}

    public GameObject GetBotNearest()
    {
        Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, Radiu, LayerBots);

        float Dir = float.MaxValue;

        for(int i = 0; i < hit.Length; i++)
        {
            if(hit[i].gameObject == gameObject) continue;

            distance = (hit[i].transform.position - transform.position).sqrMagnitude;
            
            if(distance < Dir)
            {
                Dir = distance;
                GetCurrentNearBot = hit[i].gameObject;
            }

            GetLastNearBot = GetCurrentNearBot;
            GetBot?.Invoke(GetCurrentNearBot);
        }

        return GetCurrentNearBot;
    }

    private void UpdateStateCommunication(GameObject bot)
    {
        if(bot == null)
        {
            timeSinceTalkingStarted = 0f;
            StartMove?.Invoke();
        }
        else if(bot != null && !IsTaking)
        {
            print(bot.name + " " + " Detected");
            StopMove?.Invoke();
            StartTalking?.Invoke();
            timeSinceTalkingStarted = 0f;
        }
        else if (IsTaking)
        {
            timeSinceTalkingStarted += Time.deltaTime;

            if(timeSinceTalkingStarted >= TALKING_DURATION)
            {
                StopTalking?.Invoke();
                StartMove?.Invoke();
                timeSinceTalkingStarted = 0f;
            }
        }
    }

    IEnumerator DetectBots()
    {
        while (true)
        {
            print("Hel");
            State?.Invoke();
            GetBotNearest();
            yield return new WaitForSeconds(0.4f);
        }
    }
}

public class Dialogue
{
    public List<String> dialog = new List<string>();

    public Dialogue()
    {
        dialog.Add("Hello!");
        dialog.Add("Do you like coffee?");
        dialog.Add("What´s up bro!");
        dialog.Add("Bro your hair is very cool!");
    }
}
