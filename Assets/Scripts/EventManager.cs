using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public List<int> completedEvents = new List<int>();
    [SerializeField] private KeyWall[] KeyWalls;
    [SerializeField] private NPCController tutorial;
    void Start()
    {
        if(completedEvents.Count > 0)
        {
            for(int i=0; i<completedEvents.Count; i++)
            {
                TriggerEvent(completedEvents[i]);
            }
        }
    }
    void Update()
    {
        
    }
    /*
    EVENT TABLE
    0. keywall1 open
    1. keywall2 open (npc)
    2. tendril1 evaporate
    3. forest guardian slain
    */
    public void TriggerEvent(int eventID)
    {
        //this code taught me firsthand what a memory leak is :P
        switch(eventID)
        {
            case 0:
                KeyWalls[0].gameObject.SetActive(false);
                if(!completedEvents.Contains(0)) {
                    completedEvents.Add(0);
                }
                break;
            case 1:
                KeyWalls[1].gameObject.SetActive(false);
                tutorial.convStage = 4;
                tutorial.Activate(false);
                if(!completedEvents.Contains(1))
                {
                    completedEvents.Add(1);
                }
                break;
            case 2:
                Debug.Log("booooooom");
                break;
        }
    }
}
