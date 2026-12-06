using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject attrib;
    [SerializeField] private GameObject main;
    [SerializeField] private GameObject loader;
    [SerializeField] private GameObject warning;
    [SerializeField] private GameObject settings;
    [SerializeField] private Animator mainAnim;
    public AudioSource sfxSource;
    public AudioSource musicSource;
    private int introStage = 0;
    private bool intro = true;
    void Start()
    {
        loader.SetActive(false);
        warning.SetActive(false);
        settings.SetActive(false);
        if(Time.time <= 2.0f)
        {
            mainAnim.ResetTrigger("FadeOut");
            attrib.SetActive(true);
            main.SetActive(false);
        } else
        {
            intro = false;
            main.SetActive(true);
        }
    }
    void Update()
    {
        if(Time.time >= 7.0f && introStage == 0 && intro)
        {
            introStage++;
            main.SetActive(true);
        }
    }
    public void LoadSave()
    {
        if(File.Exists(Application.persistentDataPath + "/save1.save"))
        {
            sfxSource.Play();
            StartCoroutine(LoadAnim());
        }
    }
    public void NewGame()
    {
        musicSource.Stop();
        sfxSource.Play();
        string json = JsonUtility.ToJson(new SaveObject
        {
            fileTime = 0,
            playerPosition = new Vector3(0, 0, 2),
            areaID = 0,
            items = new List<int>(),
            slot1 = -1,
            slot2 = -1,
            slot3 = -1,
            slot4 = -1,
            completedEvents = new List<int>(),
            coins = 0,
            //yes i know this is a terrible way to do it but npcStages is already in too many places for me to make it a list
            npcStages = new int[200],
            //okay at this point im just doing it on purpose
            chestStates = new bool[200],
        });
        File.WriteAllText(Application.persistentDataPath + "/save1.save", json);
        StartCoroutine(NewAnim());
    }
    public void OpenSettings()
    {
        sfxSource.Play();
        StartCoroutine(SettingsAnim());
    }
    public void ReturnToMenu()
    {
        sfxSource.Play();
        settings.SetActive(false);
        mainAnim.ResetTrigger("FadeOut");
        main.SetActive(true);
    }
    IEnumerator LoadAnim()
    {
        mainAnim.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.583f);
        main.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        loader.SetActive(true);
        SceneManager.LoadScene("Area0");
    }
    IEnumerator NewAnim()
    {
        mainAnim.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.583f);
        main.SetActive(false);
        yield return new WaitForSeconds(2.5f);
        warning.SetActive(true);
        yield return new WaitForSeconds(6);
        warning.SetActive(false);
        loader.SetActive(true);
        SceneManager.LoadScene("Area0");
    }
    IEnumerator SettingsAnim()
    {
        mainAnim.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.583f);
        main.SetActive(false);
        yield return new WaitForSeconds(1);
        settings.SetActive(true);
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
}
