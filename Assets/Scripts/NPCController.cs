using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class NPCController : MonoBehaviour
{
    [SerializeField] private DialogRenderer dr;
    [SerializeField] private PlayerInput pi;
    [SerializeField] private PlayerMove pm;
    [SerializeField] private BattleManager bm;
    [SerializeField] private EventManager em;
    [SerializeField] private int id;
    [SerializeField] private int[] startingLines;
    [SerializeField] private int[] endingLines;
    //note about events: they will always trigger before the text of their associated line
    [SerializeField] private int[] eventLines;
    [SerializeField] private int[] eventLineTypes;
    [SerializeField] private int[] eventData;
    [SerializeField] private int[] stageEventNums;
    [SerializeField] private bool returnItem;
    [SerializeField] private int itemToReturn;
    [SerializeField] private int returnStage;
    [SerializeField] private int gotStage;
    [SerializeField] private bool quest;
    [SerializeField] private int[] questType;
    //0=item 1=event
    [SerializeField] private int[] questData;
    [SerializeField] private int[] questStage;
    [SerializeField] private GameObject tooltip;
    [SerializeField] private InventoryManager im;
    [SerializeField] private NPCManager nm;
    [SerializeField] private ShopManager shm;
    private int currentLine;
    private int currentEvent;
    private int currentQuest;
    private bool inBattle = false;
    private bool nextExit = true;
    private bool skipped = false;
    private bool nextRender = true;
    public int convStage;
    public bool hasTooltip;
    public bool battleResult;
    public int numStages;
    private bool inShop = false;
    void Start()
    {
        nextExit = true;
    }
    void Update()
    {
        
    }
    public void Activate(bool setup)
    {
        if(returnItem && convStage > gotStage && !im.items.Contains(itemToReturn))
        {
            convStage = returnStage;
        }
        currentQuest = 0;
        for(int i=0; i<questStage.Length; i++)
        {
            if(convStage > questStage[i])
            {
                currentQuest++;
            }
        }
        if(quest && currentQuest < questStage.Length)
        {
            if(convStage == questStage[currentQuest])
            {
                if(questType[currentQuest] == 0 && im.items.Contains(questData[currentQuest]))
                {
                    im.items.Remove(eventData[currentEvent]);
                    convStage++;
                } else if(questType[currentQuest] == 1 && em.completedEvents.Contains(questData[currentQuest]))
                {
                    convStage++;
                }
            }
        }
        nm.npcStages[id] = convStage;
        if(setup)
        {
            if(hasTooltip)
            {
                tooltip.GetComponent<Animator>().SetBool("InRadius", false);
            }
            inBattle = false;
            inShop = false;
        }
        currentEvent = 0;
        for(int i=0; i<convStage; i++)
        {
            currentEvent += stageEventNums[i];
        }
        currentLine = startingLines[convStage];
        CheckEvent();
        if(nextRender)
        {
            dr.RenderText(currentLine, false);
        }
        currentLine++;
    }
    public void Advance()
    {
        CheckEvent();
        if(currentLine < endingLines[convStage])
        {
            if(currentLine == endingLines[convStage])
            {
                if(nextRender)
                {
                    dr.RenderText(currentLine, true);
                }
            } else
            {
                if(nextRender)
                {
                    dr.RenderText(currentLine, false);
                }
            }
            currentLine++;
        } else
        {
            if(nextExit)
            {
                if(inBattle)
                {
                    pm.ExitDBox(1);
                } else if(inShop)
                {
                    pm.ExitDBox(2);
                } else
                {
                    pm.ExitDBox(0);
                }
            } else
            {
                nextExit = true;
            }
        }
        
    }
    /*
    event type reference
    0. tutorial battle
    1. normal battle
    2. coin collect
    3. skip event stages
    4. trigger event
    5. give item
    6. skip event stages (close directly)
    7. open shop
    */
    private void CheckEvent()
    {
        nextRender = true;
        if(eventLines.Length > 0 && currentEvent < eventLines.Length)
        {
            if(eventLines[currentEvent] == currentLine)
            {
                switch(eventLineTypes[currentEvent])
                {
                    case 0:
                        inBattle = true;
                        bm.currentZone = -1;
                        bm.StartBattle(true, 0);
                        pi.SwitchCurrentActionMap("UI");
                        pm.context = 2;
                        break;
                    case 1:
                        inBattle = true;
                        bm.currentZone = -1;
                        bm.StartBattle(false, eventData[currentEvent]);
                        pi.SwitchCurrentActionMap("UI");
                        pm.context = 5;
                        break;
                    case 2:
                        im.UpdateCoins(eventData[currentEvent]);
                        break;
                    case 3:
                        convStage += eventData[currentEvent];
                        nextExit = false;
                        skipped = true;
                        Activate(false);
                        break;
                    case 4:
                        em.TriggerEvent(eventData[currentEvent]);
                        break;
                    case 5:
                        nextRender = false;
                        if(im.items.Count < 16)
                        {
                            im.items.Add(eventData[currentEvent]);
                            dr.CustomRender("You got a " + im.allItems.items[eventData[currentEvent]].name + "!");
                        } else
                        {
                            dr.CustomRender("You got a " + im.allItems.items[eventData[currentEvent]].name + ", but your inventory is full.");
                        }
                        break;
                    case 6:
                        convStage += eventData[currentEvent];
                        skipped = true;
                        pm.ExitDBox(0);
                        nm.npcStages[id] = convStage;
                        break;
                    case 7:
                        shm.currentShopkeeper = gameObject.GetComponent<Shopkeeper>();
                        gameObject.GetComponent<Shopkeeper>().OpenShop();
                        inShop = true;
                        break;
                }
                //this is a bugfix based on pure guesswork. neither i nor anyone on this earthly sphere could detail the inner workings of the NPCController. and yet, it persists. through time and toil, humanity always prevails against its computer-borne error counterparts. i am the physical embodiment of the infinite monkeys on a typewriter. though i know not what my next move will be, and remember not what has come before, in time, i too will produce my own shakesperean masterpiece. though it very well take all of time to complete, that is the goal, i'm getting rewarded by the hour. pretty nice rewards, too. just as long as all of time stretches only until late february of the coming year. pretty good deal if you ask me. thanks hack club.
                if(!skipped)
                {
                    currentEvent++;
                } else
                {
                    skipped = false;
                }
                //also despite the name of the commit this isn't even the biggest buxfix in here. you have no idea how long i've spent here.
            }
        }
    }
    public void ToggleTooltip(bool state)
    {
        if(hasTooltip)
        {
            if(state)
            {
                //tooltip.SetActive(true);
                tooltip.GetComponent<Animator>().SetBool("InRadius", true);
            } else
            {
                tooltip.GetComponent<Animator>().SetBool("InRadius", false);
                //tooltip.SetActive(false);
            }
        }
    }
}
