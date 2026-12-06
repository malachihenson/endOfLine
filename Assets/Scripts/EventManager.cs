using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public List<int> completedEvents = new List<int>();
    [SerializeField] private KeyWall[] KeyWalls;
    [SerializeField] private NPCController tutorial;
    [SerializeField] private NPCController warden;
    [SerializeField] private GameObject[] doorSwitches;
    [SerializeField] private Sprite switchOn;
    [SerializeField] private GameObject endWall;
    [SerializeField] private Animator tendril;
    [SerializeField] private SpriteRenderer guardian;
    [SerializeField] private Sprite brokenSprite;
    private int[] gateStates = {0, 0, 0};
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
    4. warden teleport
    5. server door 1
    6. server door 1.5
    7. server door 2
    8. server door 2.5
    9. server door 3
    10. server door 3.5
    11. gate open
    */
    public void TriggerEvent(int eventID)
    {
        //this code taught me firsthand what a memory leak is :P
        switch(eventID)
        {
            case 0:
                KeyWalls[0].gameObject.SetActive(false);
                break;
            case 1:
                KeyWalls[1].gameObject.SetActive(false);
                tutorial.convStage = 4;
                tutorial.Activate(false);
                break;
            case 2:
                StartCoroutine(evaporate());
                break;
            case 3:
                guardian.sprite = brokenSprite;
                break;
            case 4:
                warden.gameObject.transform.localPosition = new Vector3(148.7f, 29.5f, 0);
                warden.convStage = 6;
                break;
            case 5:
                gateStates[0]++;
                doorSwitches[5].GetComponent<SpriteRenderer>().sprite = switchOn;
                if(gateStates[0] == 2)
                {
                    KeyWalls[2].gameObject.SetActive(false);
                }
                break;
            case 6:
                gateStates[0]++;
                doorSwitches[4].GetComponent<SpriteRenderer>().sprite = switchOn;
                if(gateStates[0] == 2)
                {
                    KeyWalls[2].gameObject.SetActive(false);
                }
                break;
            case 7:
                gateStates[1]++;
                doorSwitches[3].GetComponent<SpriteRenderer>().sprite = switchOn;
                if(gateStates[1] == 2)
                {
                    KeyWalls[3].gameObject.SetActive(false);
                }
                break;
            case 8:
                gateStates[1]++;
                doorSwitches[2].GetComponent<SpriteRenderer>().sprite = switchOn;
                if(gateStates[1] == 2)
                {
                    KeyWalls[3].gameObject.SetActive(false);
                }
                break;
            case 9:
                gateStates[2]++;
                doorSwitches[1].GetComponent<SpriteRenderer>().sprite = switchOn;
                if(gateStates[2] == 2)
                {
                    KeyWalls[4].gameObject.SetActive(false);
                }
                break;
            case 10:
                gateStates[2]++;
                doorSwitches[0].GetComponent<SpriteRenderer>().sprite = switchOn;
                if(gateStates[2] == 2)
                {
                    KeyWalls[4].gameObject.SetActive(false);
                }
                break;
            case 11:
                //old man destroy!
                warden.GetComponent<Animator>().SetTrigger("Die");
                StartCoroutine("die");
                endWall.SetActive(false);
                break;
        }
        if(!completedEvents.Contains(eventID)) {
            completedEvents.Add(eventID);
        }
    }
    IEnumerator evaporate()
    {
        yield return new WaitForSeconds(1.1f);
        tendril.SetTrigger("Evaporate");
        tendril.gameObject.GetComponent<NPCController>().Advance();
        yield return new WaitForSeconds(0.5f);
        //tendril.gameObject.SetActive(false);
    }
    IEnumerator die()
    {
        yield return new WaitForSeconds(2);
        //warden.gameObject.SetActive(false);
    }
}
