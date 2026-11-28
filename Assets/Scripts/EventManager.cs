using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public List<int> completedEvents = new List<int>();
    [SerializeField] private KeyWall[] KeyWalls;
    void Start()
    {
        for(int i=0; i<completedEvents.Count; i++)
        {
            TriggerEvent(completedEvents[i]);
        }
    }
    void Update()
    {
        
    }
    /*
    EVENT TABLE
    0. keywall1 open (test)
    */
    public void TriggerEvent(int eventID)
    {
        switch(eventID)
        {
            case 0:
                KeyWalls[0].gameObject.SetActive(false);
                break;
        }
    }
}
