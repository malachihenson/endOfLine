using UnityEngine;
using TMPro;
using System;
using System.Collections;
public class WinManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statText;
    [SerializeField] private BattleManager bm;
    [SerializeField] private GameObject winButton;
    [SerializeField] private TextAsset encounterTable;
    [SerializeField] private InventoryManager im;
    [SerializeField] private AudioSource sfxSource;
    private string textToDisplay;
    private string itemString;
    private int minutes;
    private string seconds;
    private int count = 0;
    private AllEncounters allEncounters;
    private Encounter currentEncounter;
    void Awake()
    {
        allEncounters = JsonUtility.FromJson<AllEncounters>(encounterTable.text);
    }
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public void StartWin()
    {
        currentEncounter = allEncounters.encounters[bm.currentBattleID];
        winButton.SetActive(false);
        count = 0;
        //generate item string here later
        statText.text = "";
        itemString = "";
        if(!(currentEncounter.reward == -1) && currentEncounter.coins > 0)
        {
            itemString = "\nYou got the " + currentEncounter.rewardName + " and " + currentEncounter.coins.ToString() + " coins!";
            im.items.Add(currentEncounter.reward);
            im.coins += currentEncounter.coins;
        } else if(!(currentEncounter.reward == -1))
        {
            itemString = "\nYou got the " + currentEncounter.rewardName + "!";
            im.items.Add(currentEncounter.reward);
        } else if (currentEncounter.coins > 0)
        {
            itemString = "\nYou got " + currentEncounter.coins.ToString() + " coins!";
            im.coins += currentEncounter.coins;
        }
        minutes = (int)Math.Floor(bm.fullBattleTime / 60);
        seconds = Math.Floor(bm.fullBattleTime - (minutes * 60)).ToString("00");
        textToDisplay = bm.enemyName + " was defeated!\n" + "Time: " + minutes.ToString() + ":" + seconds + "\nTokens Earned: " + bm.tokensEarned.ToString() + "\nChallenges Solved: " + bm.challengesSolved.ToString() + itemString;
        InvokeRepeating("RenderChar", 0.02f, 0.02f);
    }
    private void RenderChar()
    {
        if(count < textToDisplay.Length)
        {
            if(count % 2 == 0)
            {
                sfxSource.Play();
            }
            statText.text += textToDisplay[count];
            count++;
        } else
        {
            CancelInvoke();
            winButton.SetActive(true);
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
    }
    [System.Serializable]
    public class AllEncounters
    {
        public Encounter[] encounters;
    }
}
