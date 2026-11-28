using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class MenuSettings : MonoBehaviour
{
    [SerializeField] private MenuManager mm;
    [SerializeField] private Toggle[] toggles;
    [SerializeField] private Slider[] sliders;
    private SettingsObject currentSettings = new SettingsObject();
    private string settingsPath;
    void Start()
    {
        settingsPath = Application.persistentDataPath + "/settings.save";
        if(File.Exists(settingsPath))
        {
            string json = File.ReadAllText(settingsPath);
            currentSettings = JsonUtility.FromJson<SettingsObject>(json);
            SyncSettings();
        } else
        {
            ResetToDefault();
        }
    }
    void Update()
    {
        
    }
    public void UpdateSetting(int id)
    {
        switch(id)
        {
            case 0:
                currentSettings.fullScreen = toggles[0].isOn;
                break;
            case 1:
                currentSettings.vSync = toggles[1].isOn;
                break;
            case 2:
                currentSettings.postProc = toggles[2].isOn;
                break;
            case 3:
                currentSettings.crt = toggles[3].isOn;
                break;
            case 4:
                currentSettings.particles = toggles[4].isOn;
                break;
            case 5:
                currentSettings.autoSprint = toggles[5].isOn;
                break;
            case 6:
                currentSettings.masterVolume = sliders[0].value;
                break;
            case 7:
                currentSettings.musicVolume = sliders[1].value;
                break;
            case 8:
                currentSettings.sfxVolume = sliders[2].value;
                break;
        }
    }
    public void SaveSettings(bool exit)
    {
        string json = JsonUtility.ToJson(currentSettings);
        File.WriteAllText(settingsPath, json);
        if(exit)
        {
            mm.ReturnToMenu();
        }
    }
    public void ResetToDefault()
    {
        currentSettings.fullScreen = true;
        currentSettings.vSync = true;
        currentSettings.postProc = true;
        currentSettings.crt = true;
        currentSettings.particles = true;
        currentSettings.autoSprint = false;
        currentSettings.masterVolume = 1f;
        currentSettings.musicVolume = 1f;
        currentSettings.sfxVolume = 1f;
        SyncSettings();
        SaveSettings(false);
    }
    public void SyncSettings()
    {
        toggles[0].isOn = currentSettings.fullScreen;
        toggles[1].isOn = currentSettings.vSync;
        toggles[2].isOn = currentSettings.postProc;
        toggles[3].isOn = currentSettings.crt;
        toggles[4].isOn = currentSettings.particles;
        toggles[5].isOn = currentSettings.autoSprint;
        sliders[0].value = currentSettings.masterVolume;
        sliders[1].value = currentSettings.musicVolume;
        sliders[2].value = currentSettings.sfxVolume;
    }
    public class SettingsObject
    {
        public bool fullScreen;
        public bool vSync;
        public bool postProc;
        public bool crt;
        public bool particles;
        public bool autoSprint;
        public float masterVolume;
        public float musicVolume;
        public float sfxVolume;
    }
}
