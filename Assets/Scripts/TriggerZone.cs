using System;
using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    [SerializeField] private EventManager em;
    [SerializeField] private int triggerType;
    //0=npc stage
    [SerializeField] private NPCController npcTrigger;
    [SerializeField] private int npcTriggerStage;
    [SerializeField] private int eventId;
    [SerializeField] private bool multiTrigger;
    private bool specialCondition;
    void Start()
    {
        
    }
    void Update()
    {
        switch(triggerType)
        {
            case 0:
                if(npcTrigger.convStage == npcTriggerStage)
                {
                    specialCondition = true;
                } else
                {
                    specialCondition = false;
                }
                break;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") && collision is BoxCollider2D && specialCondition)
        {
            em.TriggerEvent(eventId);
            if(!multiTrigger)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
