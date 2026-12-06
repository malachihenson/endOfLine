using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
//this was originally only going to include the movement code, but oh well. Renaming it now would break things in way too many places :P
public class PlayerMove : MonoBehaviour
{
    public int context = 0;
    public int currentArea = 0;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody2D playerRB;
    [SerializeField] private CircleCollider2D triggerCol;
    public PlayerInput pi;
    [SerializeField] private SettingsManager sm;
    [SerializeField] private Animator playerAnim;
    [SerializeField] private InventoryManager im;
    [SerializeField] private CopyWord cw;
    [SerializeField] private EventManager em;
    [SerializeField] private DialogRenderer dr;
    [SerializeField] private TutorialManager tm;
    [SerializeField] private PauseManager pm;
    [SerializeField] private GameObject fishingRod;
    [SerializeField] private GameObject splash;
    [SerializeField] private ShopManager shm;
    private InputAction moveAction;
    private InputAction sprintAction;
    private int inRadius = 0;
    private NPCController currNPC;
    private GameObject currObj;
    private float realSpeed;
    private bool autoSprint;
    public bool movementEnabled;
    private bool attemptSuccess;
    private float isSprinting;
    private Vector3 moveValue;
    public Vector3 rodEndPos;
    private bool fishingComplete = false;
    private string currentTag = "";
    void Start()
    {
        UpdateSettings();
        pi.actions.FindActionMap("UI").Disable();
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        fishingRod.SetActive(false);
        movementEnabled = true;
    }
    void FixedUpdate()
    {
        if(movementEnabled)
        {
            moveValue = moveAction.ReadValue<Vector2>();
        } else
        {
            moveValue = new Vector3(0, 0, 0);
        }
        isSprinting = sprintAction.ReadValue<float>();
        if(isSprinting == 1)
        {
            if(autoSprint)
            {
                realSpeed = moveSpeed;
            } else
            {
                realSpeed = moveSpeed * 1.5f;
            }
        } else
        {
            if(autoSprint)
            {
                realSpeed = moveSpeed * 1.5f;
            } else
            {
                realSpeed = moveSpeed;
            }
        }
        if(moveValue.x > 0)
        {
            playerAnim.SetInteger("WalkDir", 2);
            playerAnim.SetBool("Walking", true);
            triggerCol.offset = new Vector2(0.2f, -0.1f);
        }
        if(moveValue.x < 0)
        {
            playerAnim.SetInteger("WalkDir", 4);
            playerAnim.SetBool("Walking", true);
            triggerCol.offset = new Vector2(-0.2f, -0.1f);
        }
        if(moveValue.y > 0)
        {
            playerAnim.SetInteger("WalkDir", 1);
            playerAnim.SetBool("Walking", true);
            triggerCol.offset = new Vector2(0, 0.1f);
        } 
        if(moveValue.y < 0)
        {
            playerAnim.SetInteger("WalkDir", 3);
            playerAnim.SetBool("Walking", true);
            triggerCol.offset = new Vector2(0, -0.2f);
        }
        if(moveValue == new Vector3(0, 0, 0))
        {
            playerAnim.SetInteger("WalkDir", 0);
            playerAnim.SetBool("Walking", false);
        }
        playerRB.MovePosition(gameObject.transform.position + (realSpeed * Time.fixedDeltaTime * moveValue));
    }
    /*player context states:
    1: npc dialog box
    2: battle(normal)
    3: battle(word submit)
    4: inventory
    5: battle(tutorial)
    6: fishing dialog box
    7: chest exit
    8: shop*/
    public void Interact(InputAction.CallbackContext InputContext)
    {
        if(!InputContext.performed) return;
        switch(inRadius)
        {
            case 1:
                PrepareDBox();
                currNPC.Activate(true);
                break;
            case 2:
                PrepareDBox();
                if(currObj.GetComponent<KeyWall>().type == 0)
                {
                    if(im.items.Contains(currObj.GetComponent<KeyWall>().keyID))
                    {
                        im.items.Remove(currObj.GetComponent<KeyWall>().keyID);
                        attemptSuccess = true;
                        dr.RenderText(2, true);
                    } else
                    {
                        attemptSuccess = false;
                        dr.RenderText(3, true);
                    }
                } else
                {
                    attemptSuccess = false;
                    dr.RenderText(3, true);
                }
                break;
            case 3:
                if(im.items.Contains(3))
                {
                    if(movementEnabled)
                    {
                        fishingComplete = false;
                        movementEnabled = false;
                        pi.SwitchCurrentActionMap("UI");
                        splash.SetActive(false);
                        fishingRod.SetActive(true);
                        playerAnim.SetBool("Fishing", true);
                        StartCoroutine(Splash());
                        rodEndPos = new Vector3(transform.position.x, transform.position.y, 0) - new Vector3(0, 1.6f, 0);
                        currObj.GetComponent<FishingZone>().fishingController.StartFishing();
                        context = 6;
                    }
                }
                break;
            case 4:
                Door currentDoor = currObj.GetComponent<Door>();
                if(currentDoor.askMode)
                {
                    if(currentDoor.locked)
                    {
                        dr.ToggleBox(true);
                        pi.SwitchCurrentActionMap("UI");
                        context = 1;
                        dr.CustomRender("The door is locked.");
                    } else
                    {
                        currentDoor.OpenDoor();
                    }
                }
                break;
            case 5:
                //eventually expand this for multi-item chests?
                Chest currentChest = currObj.GetComponent<Chest>();
                context = 7;
                currentChest.ToggleChest(true);
                if(currentChest.loot.Count == 0)
                {
                    dr.ToggleBox(true);
                    pi.SwitchCurrentActionMap("UI");
                    dr.CustomRender("The chest is empty.");
                } else
                {
                    AnnounceItem(currentChest.loot[0]);
                    currentChest.loot.RemoveAt(0);
                    currentChest.cm.taken[currentChest.id] = true;
                }
                break;
            case 6:
                Station currStation = currObj.GetComponent<Station>();
                currStation.Activate();
                em.TriggerEvent(currStation.eventTrigger);
                break;
            case 7:
                em.TriggerEvent(currObj.GetComponent<DoorSwitch>().eventTrigger);
                break;
        }
    }
    public void Submit(InputAction.CallbackContext InputContext)
    {
        if(!InputContext.performed) return;
        switch(context)
        {
            case 1:
            Debug.Log(inRadius);
                switch(inRadius)
                {
                    case 1:
                    
                        currNPC.Advance();
                        break;
                    case 2:
                        if(attemptSuccess)
                        {
                            em.TriggerEvent(currObj.GetComponent<KeyWall>().eventID);
                        }
                        ExitDBox(0);
                        break;
                }
                break;
            case 3:
                cw.SubmitWord();
                break;
            case 4:
                im.SelectItem();
                break;
            case 5:
                tm.Advance();
                break;
            case 6:
                if(!fishingComplete)
                {
                    fishingComplete = true;
                    StartCoroutine(FishingEnd());
                } else
                {
                    ExitDBox(0);
                }
                break;
            case 7:
                ExitDBox(0);
                currObj.GetComponent<Chest>().ToggleChest(false);
                break;
            case 8:
                shm.SelectItem();
                break;
        }
    }
    public void Inventory(InputAction.CallbackContext InputContext)
    {
        if(!InputContext.performed) return;
        im.ToggleInv();
        pi.SwitchCurrentActionMap("UI");
        context = 4;
    }
    public void Quit(InputAction.CallbackContext InputContext)
    {
        if(!InputContext.performed) return;
        switch(context)
        {
            case 4:
                im.ToggleInv();
                pi.SwitchCurrentActionMap("Player");
                break;
            case 8:
                shm.ToggleShop();
                break;
        }
    }
    public void Navigate(InputAction.CallbackContext InputContext)
    {
        if(!InputContext.performed) return;
        switch(context)
        {
            case 4:
                if(InputContext.ReadValue<Vector2>().y > 0)
                {
                    im.ChangeSelection(1);
                } else if(InputContext.ReadValue<Vector2>().y < 0)
                {
                    im.ChangeSelection(0);
                } else if(InputContext.ReadValue<Vector2>().x > 0)
                {
                    im.ChangeSelection(3);
                } else if(InputContext.ReadValue<Vector2>().x < 0)
                {
                    im.ChangeSelection(2);
                }
                break;
            case 8:
                if(InputContext.ReadValue<Vector2>().y > 0)
                {
                    shm.ChangeSelection(1);
                } else if(InputContext.ReadValue<Vector2>().y < 0)
                {
                    shm.ChangeSelection(0);
                } else if(InputContext.ReadValue<Vector2>().x > 0)
                {
                    shm.ChangeSelection(3);
                } else if(InputContext.ReadValue<Vector2>().x < 0)
                {
                    shm.ChangeSelection(2);
                }
                break;
        }
    }
    public void Pause(InputAction.CallbackContext InputContext)
    {
        if (!InputContext.performed) return;
        pm.ToggleMenu();
    }
    public void UpdateSettings()
    {
        autoSprint = sm.autoSprint;
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        switch(other.gameObject.tag)
        {
            case "NPC":
                inRadius = 1;
                currNPC = other.gameObject.GetComponent<NPCController>();
                currNPC.ToggleTooltip(true);
                break;
            case "KeyWall":
                inRadius = 2;
                currObj = other.gameObject;
                break;
            case "FishingZone":
                if(inRadius == 0)
                {
                    inRadius = 3;
                    currObj = other.gameObject;
                }
                break;
            case "Door":
                inRadius = 4;
                currObj = other.gameObject;
                break;
            case "Chest":
                inRadius = 5;
                currObj = other.gameObject;
                break;
            case "Station":
                inRadius = 6;
                currObj = other.gameObject;
                break;
            case "DoorSwitch":
                inRadius = 7;
                currObj = other.gameObject;
                break;
        }

    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(inRadius == 1)
        {
            if(currNPC)
            {
                if(currNPC.hasTooltip)
                {
                    currNPC.ToggleTooltip(false);
                }
            }
            currNPC = null;
        }
        inRadius = 0;
    }
    public void BattleReturn(bool outcome)
    {
        inRadius = 1;
        if(currNPC)
        {
            currNPC.ToggleTooltip(false);
            if(currNPC.convStage < currNPC.numStages - 1)
            {
                currNPC.battleResult = outcome;
                if(outcome)
                {
                    currNPC.convStage += 1;
                } else
                {
                    currNPC.convStage += 2;
                }
                pi.SwitchCurrentActionMap("UI");
                PrepareDBox();
                context = 1;
                currNPC.Activate(true);
            } else
            {
                pi.SwitchCurrentActionMap("Player");
            }
        } else
        {
            pi.SwitchCurrentActionMap("Player");
        }
    }
    public void PrepareDBox()
    {
        dr.ToggleBox(true);
        pi.SwitchCurrentActionMap("UI");
        context = 1;
    }
    public void ExitDBox(int type)
    {
        dr.ToggleBox(false);
        switch(type)
        {
            case 0:
                movementEnabled = true;
                pi.SwitchCurrentActionMap("Player");
                context = 0;
                break;
            case 1:
                pi.SwitchCurrentActionMap("UI");
                context = 5;
                break;
            case 2:
                pi.SwitchCurrentActionMap("UI");
                context = 8;
                break;
        }
    }
    public void AnnounceItem(int id)
    {
        dr.ToggleBox(true);
        pi.SwitchCurrentActionMap("UI");
        if(im.items.Count < 16)
        {
            im.items.Add(id);
            dr.CustomRender("You got a " + im.allItems.items[id].name + "!");
        } else
        {
            dr.CustomRender("You got a " + im.allItems.items[id].name + ", but your inventory is full.");
        }
    }
    IEnumerator FishingEnd()
    {
        playerAnim.SetBool("Fishing", false);
        bool result = currObj.GetComponent<FishingZone>().fishingController.Reel();
        yield return new WaitForSeconds(0.25f);
        if(!result)
        {
            movementEnabled = true;
            pi.SwitchCurrentActionMap("Player");
        }
        fishingRod.SetActive(false);
    }
    IEnumerator Splash()
    {
        yield return new WaitForSeconds(0.3f);
        splash.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        splash.SetActive(false);
    }
}
