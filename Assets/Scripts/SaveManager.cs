using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private PlayerMove pm;
    [SerializeField] private InventoryManager im;
    [SerializeField] private GameObject saveIcon;
    [SerializeField] private EventManager em;
    [SerializeField] private NPCManager nm;
    [SerializeField] private ChestManager cm;
    //this will stay 0 unless I decide to add multiple save slots (currently not planned)
    private int thisSave = 0;
    private int prevTime;
    private float currentTime;
    void Awake()
    {
        LoadGame(0);
    }
    void Start()
    {
        saveIcon.SetActive(false);
        InvokeRepeating("AutoSave", 120, 120);
        currentTime = Time.time;
    }
    void Update()
    {
        
    }
    public void SaveGame(int currentSave)
    {
        string json = JsonUtility.ToJson(new SaveObject
        {
            fileTime = prevTime + (int)Math.Floor(Time.time - currentTime),
            playerPosition = pm.gameObject.transform.position,
            areaID = pm.currentArea,
            items = im.items,
            slot1 = im.slot1,
            slot2 = im.slot2,
            slot3 = im.slot3,
            slot4 = im.slot4,
            completedEvents = em.completedEvents,
            coins = im.coins,
            npcStages = nm.npcStages,
            chestStates = cm.taken,
        });
        File.WriteAllText(Application.persistentDataPath + "/save" + (currentSave + 1).ToString() + ".save", json);
        Debug.Log("Game saved!");
    }
    public void LoadGame(int currentSave)
    {
        thisSave = currentSave;
        string json = File.ReadAllText(Application.persistentDataPath + "/save" + (currentSave + 1).ToString() + ".save");
        SaveObject saveObject = JsonUtility.FromJson<SaveObject>(json);
        prevTime = saveObject.fileTime;
        pm.gameObject.transform.position = saveObject.playerPosition;
        pm.currentArea = saveObject.areaID;
        im.items = saveObject.items;
        im.slot1 = saveObject.slot1;
        im.slot2 = saveObject.slot2;
        im.slot3 = saveObject.slot3;
        im.slot4 = saveObject.slot4;
        em.completedEvents = saveObject.completedEvents;
        im.coins = saveObject.coins;
        nm.npcStages = saveObject.npcStages;
        cm.taken = saveObject.chestStates;
    }
    public void AutoSave()
    {
        if(pm.context != 3 && pm.context != 4)
        {
            StartCoroutine(SaveAnim());
            SaveGame(thisSave);
        }
    }
    public class SaveObject
    {
        public int fileTime;
        public Vector3 playerPosition;
        public int areaID;
        public List<int> items;
        public int slot1;
        public int slot2;
        public int slot3;
        public int slot4;
        public List<int> completedEvents;
        public int coins;
        public int[] npcStages;
        public bool[] chestStates;
    }
    IEnumerator SaveAnim()
    {
        saveIcon.SetActive(true);
        yield return new WaitForSeconds(3);
        saveIcon.SetActive(false);
    }
}
