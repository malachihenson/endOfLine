using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System;
using System.IO;
using System.Collections.Generic;
public class BattleManager : MonoBehaviour
{
    [SerializeField] private GameObject battleContainer;
    [SerializeField] private TextMeshProUGUI attackPercentText;
    [SerializeField] private TextMeshProUGUI defensePercentText;
    [SerializeField] private TextMeshProUGUI tokenCounter;
    [SerializeField] private TextMeshProUGUI taskText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI pushText;
    [SerializeField] private TextMeshProUGUI buildText;
    [SerializeField] private TextMeshProUGUI enemyNameText;
    [SerializeField] private GameObject startHint;
    [SerializeField] private GameObject content;
    [SerializeField] private GameObject topBar;
    [SerializeField] private GameObject mainGame;
    [SerializeField] private GameObject winBox;
    [SerializeField] private GameObject enemy;
    [SerializeField] private GameObject tutorialWindow;
    [SerializeField] private GameObject[] challenges;
    [SerializeField] private GameObject globalFade;
    [SerializeField] private Transform attackVector;
    [SerializeField] private Transform defenseVector;
    [SerializeField] private VectorController AVController;
    [SerializeField] private VectorController DVController;
    [SerializeField] private BrickSpawner attackSpawner;
    [SerializeField] private BrickSpawner defenseSpawner;
    [SerializeField] private Button pushButton;
    [SerializeField] private Button buildButton;
    [SerializeField] private Animator failShaker;
    [SerializeField] private Animator enemyAnim;
    [SerializeField] private Animator barLeft;
    [SerializeField] private Animator barRight;
    [SerializeField] private Animator endAnim;
    [SerializeField] private WinManager wm;
    [SerializeField] private LossManager lm;
    [SerializeField] private PlayerMove pm;
    [SerializeField] private DiffButtons db;
    [SerializeField] private SaveManager sm;
    [SerializeField] private TextAsset encounterTable;
    [SerializeField] private InventoryManager im;
    [SerializeField] private EventManager em;
    [SerializeField] private GameObject fileViewer;
    [SerializeField] private TextMeshProUGUI filePath;
    [SerializeField] private Image fileButton;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private GameObject folderPrefab;
    [SerializeField] private GameObject killPrefab;
    [SerializeField] private TextMeshProUGUI fileTimer;
    [SerializeField] private EncounterZone[] zones;
    [SerializeField] private Image opponent;
    [SerializeField] private Sprite[] opponentSprites;   
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip battleEnter;
    [SerializeField] private AudioClip battleSelect;
    [SerializeField] private AudioClip destroy;
    public int currentZone = -1;
    private bool accessEnabled;
    private bool selectedDifficulty = false;
    private bool gameOver = false;
    public bool outcome;
    public int tokenDifficulty = -1;
    private int tokens;
    private int startingTokenAmount = 5;
    private int pushCost = 1;
    private int buildCost = 1;
    private int pushTimes = 0;
    private int buildTimes = 0;
    private float AVSpeed = 50;
    private float DVSpeed = 8;
    private int clumpSize = 2;
    private int clumpNum = 0;
    private int challengeValue = 0;
    private int currentChallenge = 0;
    private int prevChallengeID = -1;
    public int tokensEarned = 0;
    private float pushLength = 3.5f;
    private float battleStartTime;
    private float battleEndTime;
    public float fullBattleTime;
    public float challengesSolved;
    private double attackPercent = 0;
    private double defensePercent = 0;
    public string enemyName;
    private AllEncounters allEncounters;
    private Encounter currentEncounter;
    private int[] itemSlots = new int[4];
    private int defenseBricks = 7;
    public int currentBattleID;
    private int headStart;
    private List<Folder> baseFolders = new List<Folder>();
    private List<Folder> currentFolders = new List<Folder>();
    private List<Folder> allFolders = new List<Folder>();
    private List<int> currentPath = new List<int>();
    private int currBreadth = 0;
    private int folderId = 0;
    private string[] folderNames = {"system", "user", "test", "Hidden", "Secret", "admin", "Empty", "Broken", "Code", "src", "lib", "temp", "Data", "Remove", "Ignore", "bin", "Security", "Documents", "Protocols", "Events", "Logs", "Public", "wip", "Todo", "All", "None", "Important", "Shared", "Sensitive", "TimeIsRunningOut", "DoNotTouch"};
    private Folder currFolder;
    private float fileTime;
    private bool timeActive = false;
    private float startTime = 0;
    private GameObject killCode;
    void Start()
    {
        battleContainer.SetActive(false);
        allEncounters = JsonUtility.FromJson<AllEncounters>(encounterTable.text);
    }
    void Update()
    {
        attackPercent = Math.Round((attackVector.localPosition.y + 100) / 2);
        defensePercent = Math.Round(0 - ((defenseVector.localPosition.y - 100) / 2));
        if(attackPercent > 100)
        {
            attackPercent = 100;
            attackVector.localPosition = new Vector3(0, 100, 0);
        }
        if(defensePercent > 100)
        {
            defensePercent = 100;
            defenseVector.localPosition = new Vector3(0, -100, 0);
        }
        attackPercentText.text = attackPercent.ToString() + "%";
        defensePercentText.text = defensePercent.ToString() + "%";
        if(attackVector.localPosition.y >= 100 && gameOver == false)
        {
            gameOver = true;
            accessEnabled = true;
            fileButton.sprite = openSprite;
        }
        if(defenseVector.localPosition.y <= -100 && gameOver == false)
        {
            gameOver = true;
            GameOver(0);
        }
        if(tokens < pushCost && pushButton.enabled)
        {
            pushButton.enabled = false;
        }
        if(tokens < buildCost && buildButton.enabled)
        {
            buildButton.enabled = false;
        }
        if(tokens > pushCost && !pushButton.enabled)
        {
            pushButton.enabled = true;
        }
        if(tokens > buildCost && !buildButton.enabled)
        {
            buildButton.enabled = true;
        }
        if(timeActive)
        {
            fileTimer.text = Math.Round(fileTime - (Time.time - startTime), 2).ToString();
            if(Time.time - startTime > fileTime)
            {
                CloseFiles();
                attackVector.localPosition = new Vector3(0, -100, 0);
                attackSpawner.SpawnBrick((int)Math.Floor(currentEncounter.bricks/1.5f));
                timeActive = false;
                accessEnabled = false;
                fileButton.sprite = closedSprite;
                gameOver = false;
            }
        }
    }
    public void StartBattle(bool tutorial, int id)
    {
        sfxSource.clip = battleEnter;
        sfxSource.Play();
        accessEnabled = false;
        fileButton.sprite = closedSprite;
        currentBattleID = id;
        currentEncounter = allEncounters.encounters[id];
        GenerateFiles(null);
        AddKillCode();
        gameOver = false;
        battleContainer.SetActive(true);
        mainGame.SetActive(false);
        winBox.SetActive(false);
        startHint.SetActive(true);
        content.SetActive(false);
        topBar.SetActive(false);
        tutorialWindow.SetActive(false);
        lm.gameObject.SetActive(false);
        fileViewer.SetActive(false);
        opponent.sprite = opponentSprites[id];
        for(int i=0; i<challenges.Length; i++)
        {
            challenges[i].SetActive(false);
        }
        attackVector.localPosition = new Vector3(0, -100, 0);
        defenseVector.localPosition = new Vector3(0, 100, 0);
        barLeft.ResetTrigger("Win");
        barRight.ResetTrigger("Win");
        endAnim.ResetTrigger("Win");
        db.ResetButtons();
        tokenDifficulty = -1;
        selectedDifficulty = false;
        tokensEarned = 0;
        tokens = startingTokenAmount;
        UpdateCostText();
        challengesSolved = 0;
        ApplyItems();
        attackSpawner.SpawnBrick(currentEncounter.bricks);
        defenseSpawner.SpawnBrick(defenseBricks);
        enemyName = currentEncounter.name;
        enemyNameText.text = enemyName;
        DVController.setback = currentEncounter.setback;
        pushTimes = 0;
        buildTimes = 0;
        if(tutorial)
        {
            StartCoroutine(StartTutorial());
        } else
        {
            StartCoroutine(StartAttack());
        }
    }
    private void GenerateFiles(Folder parentFolder)
    {
        if(!parentFolder)
        {
            folderId = 0;
            for(int i=0; i<allFolders.Count; i++)
            {
                Destroy(allFolders[i].gameObject);
            }
            Destroy(killCode);
            baseFolders.Clear();
            allFolders.Clear();
            currentPath.Clear();
            currentFolders.Clear();
        }
        if(currentEncounter.breadth > 1)
        {
            currBreadth = UnityEngine.Random.Range(currentEncounter.breadth - 1, currentEncounter.breadth + 1);
        } else
        {
            currBreadth = 1;
        }
        for(int i=0; i<currBreadth; i++)
        {
            GameObject currFileObj = Instantiate(folderPrefab, new Vector3(0, 0, 0), transform.rotation);
            currFileObj.transform.SetParent(fileViewer.transform, false);
            if(i<6)
            {
                currFileObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-150 + (60 * i), 40);
            } else if(i<12)
            {
                //will these ever be implemented? not entirely sure, but I want to.
            } else
            {
                //ditto.
            }
            if(parentFolder) {
                currFileObj.SetActive(false);
            } 
            currFolder = currFileObj.GetComponent<Folder>();
            currFolder.bm = gameObject.GetComponent<BattleManager>();
            allFolders.Add(currFolder);
            currFolder.id = folderId;
            currFolder.containsKill = false;
            currFolder.InitButton();
            currFolder.folderName = folderNames[UnityEngine.Random.Range(0, folderNames.Length)];
            currFolder.nameText.text = currFolder.folderName;
            if(!parentFolder)
            {
                baseFolders.Add(currFolder);
                currFolder.depth = 0;
            } else
            {
                parentFolder.children.Add(currFolder);
                currFolder.parent = parentFolder;
                currFolder.depth = parentFolder.depth + 1;
            }
            folderId++;
            if(currFolder.depth < currentEncounter.depth - 1)
            {
                GenerateFiles(currFolder);
            }
        }
    }
    private void AddKillCode()
    {
        currentFolders = baseFolders;
        for(int i=0; i<currentEncounter.depth; i++)
        {
            currFolder = currentFolders[UnityEngine.Random.Range(0, baseFolders.Count)];
            currentFolders = currFolder.children;
        }
        killCode = Instantiate(killPrefab, new Vector3(0, 0, 0), transform.rotation);
        killCode.transform.SetParent(fileViewer.transform, true);
        killCode.GetComponent<RectTransform>().anchoredPosition = new Vector2(-150, 40);
        killCode.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
        killCode.GetComponent<Button>().onClick.AddListener(() => KillProcess());
        killCode.gameObject.SetActive(false);
        currFolder.containsKill = true;
        currFolder.kill = killCode;
    }
    public void GoToFile(int fileId, bool reverse)
    {
        sfxSource.clip = battleSelect;
        sfxSource.Play();
        if(!reverse && fileId != -1)
        {
            currentPath.Add(fileId);
        }
        for(int i=0; i<allFolders.Count; i++)
        {
            killCode.SetActive(false);
            allFolders[i].gameObject.SetActive(false);
        }
        filePath.text = "/Home/";
        if(fileId >= 0)
        {
            for(int i=0; i<currentPath.Count; i++)
            {
                filePath.text += allFolders[currentPath[i]].folderName + "/";
            }
            if(allFolders[fileId].children.Count > 0)
            {
                for(int i=0; i<allFolders[fileId].children.Count; i++)
                {
                    allFolders[fileId].children[i].gameObject.SetActive(true);
                }
            }
            if(allFolders[fileId].containsKill)
            {
                allFolders[fileId].kill.SetActive(true);
            }
        } else
        {
            for(int i=0; i<baseFolders.Count; i++)
            {
                baseFolders[i].gameObject.SetActive(true);
            }
        }
    }
    public void GoBack()
    {
        if(currentPath.Count > 0)
        {
            currentPath.RemoveAt(currentPath.Count - 1);
            if(currentPath.Count > 0)
            {
                GoToFile(currentPath[currentPath.Count - 1], true);
            } else
            {
                GoToFile(-1, true);
            }
        }
    }
    public void CloseFiles()
    {
        fileViewer.SetActive(false);
        sfxSource.clip = battleSelect;
        sfxSource.Play();
    }
    public void KillProcess()
    {
        CloseFiles();
        GameOver(1);
        timeActive = false;
    }
    private void ApplyItems()
    {
        itemSlots[0] = im.slot1;
        itemSlots[1] = im.slot2;
        itemSlots[2] = im.slot3;
        itemSlots[3] = im.slot4;
        //reset all related values here
        defenseBricks = 7;
        headStart = 0;
        AVSpeed = 60.0f;
        DVSpeed = currentEncounter.speed;
        defenseSpawner.chances.Clear();
        defenseSpawner.variants.Clear();
        for(int i=0; i<4; i++)
        {
            switch(itemSlots[i])
            {
                case 9:
                    defenseBricks += 2;
                    break;
                case 10:
                    defenseSpawner.chances.Add(15);
                    defenseSpawner.variants.Add(1);
                    break;
                case 11:
                    DVSpeed *= 0.95f;
                    break;
                case 12:
                    AVSpeed *= 1.05f;
                    break;
                case 13:
                    defenseSpawner.chances.Add(15);
                    defenseSpawner.variants.Add(2);
                    break;
                case 14:
                    headStart += 1;
                    break;
            }
        }
    }
    public void Push()
    {
        if(tokens >= pushCost)
        {
            sfxSource.clip = battleSelect;
            sfxSource.Play();
            tokens -= pushCost;
            StartCoroutine(PushAttack());
            StartCoroutine(IncreaseCost(0));
        }
        UpdateCostText();
    }
    public void Build()
    {
        if(tokens >= buildCost)
        {
            sfxSource.clip = battleSelect;
            sfxSource.Play();
            tokens -= buildCost;
            defenseSpawner.SpawnBrick(1);
            StartCoroutine(IncreaseCost(1));
        }
        UpdateCostText();
    }
    public void SetDifficulty(int choice)
    {
        sfxSource.clip = battleSelect;
        sfxSource.Play();
        if(!selectedDifficulty)
        {
            selectedDifficulty = true;
            startHint.SetActive(false);
            content.SetActive(true);
            topBar.SetActive(true);
        }
        tokenDifficulty = choice;
        GenerateClump();
    }
    public void GenerateClump()
    {
        clumpNum = 0;
        clumpSize = UnityEngine.Random.Range(2, 5);
        currentChallenge = UnityEngine.Random.Range(0, challenges.Length);
        if(prevChallengeID != -1)
        {
            challenges[prevChallengeID].SetActive(false);
        }
        challenges[currentChallenge].SetActive(true);
        pm.context = 2;
        switch(currentChallenge)
        {
            case 0:
                taskText.text = "task = \"sort_the_numbers\";";
                break;
            case 1:
                taskText.text = "task = \"find_the_answer\";";
                break;
            case 2:
                taskText.text = "task = \"sort_the_letters\";";
                break;
            case 3:
                taskText.text = "task = \"spot_the_difference\";";
                break;
            case 4:
                taskText.text = "task = \"push_the_button\";";
                break;
            case 5:
                taskText.text = "task = \"copy_the_word\";";
                pm.context = 3;
                break;
        }
        prevChallengeID = currentChallenge;
        LoadChallenge();
    }
    public void LoadChallenge()
    {
        switch(tokenDifficulty)
        {
            case 0:
                challengeValue = UnityEngine.Random.Range(1, 4);
                break;
            case 1:
                challengeValue = UnityEngine.Random.Range(3, 7);
                break;
            case 2:
                challengeValue = UnityEngine.Random.Range(6, 10);
                break;
        }
        rewardText.text = "reward = " + challengeValue.ToString() + "¢;";
        switch(currentChallenge)
        {
            case 0:
                challenges[currentChallenge].GetComponent<NumberSort>().GenerateChallenge();
                break;
            case 1:
                challenges[currentChallenge].GetComponent<MultiMath>().GenerateChallenge();
                break;
            case 2:
                challenges[currentChallenge].GetComponent<LetterSort>().GenerateChallenge();
                break;
            case 3:
                challenges[currentChallenge].GetComponent<SpotTheDifference>().GenerateChallenge();
                break;
            case 4:
                challenges[currentChallenge].GetComponent<Clicker>().GenerateChallenge();
                break;
            case 5:
                challenges[currentChallenge].GetComponent<CopyWord>().GenerateChallenge();
                break;
        }
    }
    public void WinChallenge()
    {
        tokens += challengeValue;
        tokensEarned += challengeValue;
        UpdateCostText();
        clumpNum++;
        challengesSolved++;
        if(clumpNum == clumpSize)
        {
            GenerateClump();
        } else
        {
            LoadChallenge();
        }
    }
    public void FailChallenge()
    {
        failShaker.SetTrigger("Shake");
    }
    public void TutorialAttack()
    {
        enemy.SetActive(true);
        StartCoroutine(StartAttack());
    }
    public IEnumerator StartAttack()
    {
        battleStartTime = Time.time;
        yield return new WaitForSeconds(5);
        SyncVectors();
        AVController.BeginPath();
        yield return new WaitForSeconds(headStart);
        DVController.BeginPath();
    }
    IEnumerator StartTutorial()
    {
        yield return new WaitForSeconds(1.9f);
        enemy.SetActive(false);
        tutorialWindow.SetActive(true);
    }
    IEnumerator PushAttack()
    {
        AVSpeed = AVSpeed * 2;
        SyncVectors();
        yield return new WaitForSeconds(pushLength);
        AVSpeed = AVSpeed / 2;
        SyncVectors();
    }
    private void SyncVectors()
    {
        AVController.approachSpeed = AVSpeed;
        DVController.approachSpeed = DVSpeed;
    }
    public void GameOver(int state)
    {
        battleEndTime = Time.time;
        fullBattleTime = battleEndTime - battleStartTime;
        AVController.EndPath();
        DVController.EndPath();
        content.SetActive(false);
        topBar.SetActive(false);
        startHint.SetActive(false);
        attackSpawner.EndGame();
        defenseSpawner.EndGame();
        AVController.EndGame();
        DVController.EndGame();
        if(state == 1)
        {
            sfxSource.clip = destroy;
            sfxSource.Play();
            enemyAnim.ResetTrigger("Defeat");
            enemyAnim.SetTrigger("Defeat");
            StartCoroutine(WinGame());
        } else
        {
            StartCoroutine(LoseGame());
        }
    }
    IEnumerator WinGame()
    {
        outcome = true;
        yield return new WaitForSeconds(3);
        endAnim.SetTrigger("Win");
        barLeft.SetTrigger("Win");
        barRight.SetTrigger("Win");
        yield return new WaitForSeconds(1.5f);
        winBox.SetActive(true);
        wm.StartWin();
    }
    IEnumerator LoseGame()
    {
        outcome = false;
        yield return new WaitForSeconds(1.5f);
        lm.gameObject.SetActive(true);
        lm.StartLoss();
        yield return new WaitForSeconds(2);
        battleContainer.SetActive(false);
        mainGame.SetActive(true);
    }
    private void UpdateCostText()
    {
        tokenCounter.text = tokens.ToString() + "¢";
        pushText.text = "push();\n" + pushCost.ToString() + "¢";
        buildText.text = "build();\n" + buildCost.ToString() + "¢";
    }
    public void AcceptWin()
    {
        sfxSource.clip = battleSelect;
        sfxSource.Play();
        globalFade.SetActive(true);
        globalFade.GetComponent<Animator>().SetTrigger("Transition");
        StartCoroutine("WinTransition");
    }
    IEnumerator WinTransition()
    {
        yield return new WaitForSeconds(0.6f);
        lm.gameObject.SetActive(false);
        battleContainer.SetActive(false);
        mainGame.SetActive(true);
        yield return new WaitForSeconds(1.4f);
        globalFade.SetActive(false);
        pm.BattleReturn(outcome);
        sm.AutoSave();
        if(currentEncounter.eventTrigger != -1)
        {
            em.TriggerEvent(currentEncounter.eventTrigger);
        }
        if(currentZone != -1)
        {
            zones[currentZone].timePaused = false;
        }
    }
    IEnumerator IncreaseCost(int type)
    {
        if(type == 0)
        {
            //e^x model
            pushTimes++;
            pushCost = (int)Math.Floor(Math.Exp(pushTimes));
        } else
        {
            //idk what this model is but its complicated
            buildTimes++;
            buildCost = (int)Math.Floor(Math.Exp((buildTimes + 2) / 2));
        }
        UpdateCostText();
        yield return new WaitForSeconds(5);
        if(type == 0)
        {
            pushTimes--;
            pushCost = (int)Math.Floor(Math.Exp(pushTimes));
        } else
        {
            buildTimes--;
            buildCost = (int)Math.Floor(Math.Exp((buildTimes + 2) / 2));
        }
        UpdateCostText();
    }
    public void AccessFiles()
    {
        if(accessEnabled)
        {
            fileTime = 7.0f;
            timeActive = true;
            startTime = Time.time;
            currentPath.Clear();
            fileViewer.SetActive(true);
            GoToFile(-1, false);
        }
    }
    [System.Serializable]
    public class Encounter
    {
        public string name;
        public int bricks;
        public int speed;
        public int setback;
        public int reward;
        public string rewardName;
        public int coins;
        public int eventTrigger;
        public int depth;
        public int breadth;
    }
    [System.Serializable]
    public class AllEncounters
    {
        public Encounter[] encounters;
    }
}
