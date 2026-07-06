using System;
using System.Collections.Generic;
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

    public event OnTalkingEventhandle StartTalking;
    public event OnTalkingEventhandle StopTalking;

    public delegate GameObject GetNearestBot();
    public event GetNearestBot GetBot;

    private GameObject GetCurrentNearBot;
    private GameObject GetLastNearBot;
    private LayerMask LayerBots;
    private float Radiu = 10f, MinClose = 5f;
    private float distance;

    public bool IsTaking = false;

    void Update()
    {
        UpdateStateCommunication(GetBotNearest());
    }

    public GameObject GetBotNearest()
    {
        Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, Radiu, LayerBots);

        for(int i = 0; i < hit.Length; i++)
        {
            if(hit[i].gameObject == gameObject) continue;

            distance = (hit[i].transform.position - transform.position).sqrMagnitude;
            
            if(distance < MinClose)
            {
                GetCurrentNearBot = hit[i].gameObject;
            }

            GetLastNearBot = GetCurrentNearBot;

            return GetCurrentNearBot;
        }

        return null;
    }

    private void UpdateStateCommunication(GameObject bot)
    {
        if(bot != null && !IsTaking)
        {
            IsTaking = true;
            StartTalking?.Invoke();
            print("Starting conversation between: " + gameObject.name + " " + bot.name);
        }
        else if (bot == null && IsTaking)
        {
            IsTaking = false;
            StopTalking?.Invoke();
            print("The conversation between: " + gameObject.name + " and " + bot.name + " it´s over");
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
