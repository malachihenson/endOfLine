using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuSettings : MonoBehaviour
{
    [SerializeField] private MenuManager mm;
    [SerializeField] private Toggle[] toggles;
    [SerializeField] private Slider[] sliders;
    [SerializeField] private int[] swapStates;
    [SerializeField] private TextMeshProUGUI[] swapLabels;
    [SerializeField] private GameObject menuParticles;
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
                currentSettings.fullScreen = swapStates[0];
                break;
            case 1:
                currentSettings.vSync = toggles[0].isOn;
                break;
            case 2:
                currentSettings.postProc = toggles[1].isOn;
                break;
            case 3:
                currentSettings.crt = toggles[2].isOn;
                break;
            case 4:
                currentSettings.particles = toggles[3].isOn;
                break;
            case 5:
                currentSettings.autoSprint = toggles[4].isOn;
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
        SyncSettings();
    }
    public void UpdateCycle(bool dir)
    {
        switch(0)
        {
            case 0:
                if(dir)
                {
                    if(swapStates[0] == 2)
                    {
                        swapStates[0] = 0;
                    } else
                    {
                        swapStates[0]++;
                    }
                } else
                {
                    if(swapStates[0] == 0)
                    {
                        swapStates[0] = 2;
                    } else
                    {
                        swapStates[0]--;
                    }
                }
                switch(swapStates[0])
                {
                    case 0:
                        swapLabels[0].text = "Borderless";
                        break;
                    case 1:
                        swapLabels[0].text = "Maximized";
                        break;
                    case 2:
                        swapLabels[0].text = "Windowed";
                        break;
                }
                UpdateSetting(0);
                break;
        }
    }
    public void SaveSettings(bool exit)
    {
        mm.sfxSource.Play();
        string json = JsonUtility.ToJson(currentSettings);
        File.WriteAllText(settingsPath, json);
        if(exit)
        {
            mm.ReturnToMenu();
        }
    }
    public void ResetToDefault()
    {
        currentSettings.fullScreen = 0;
        swapStates[0] = 0;
        swapLabels[0].text = "Borderless";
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
        swapStates[0] = currentSettings.fullScreen;
        toggles[0].isOn = currentSettings.vSync;
        toggles[1].isOn = currentSettings.postProc;
        toggles[2].isOn = currentSettings.crt;
        toggles[3].isOn = currentSettings.particles;
        toggles[4].isOn = currentSettings.autoSprint;
        sliders[0].value = currentSettings.masterVolume;
        sliders[1].value = currentSettings.musicVolume;
        sliders[2].value = currentSettings.sfxVolume;
        switch(currentSettings.fullScreen)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                swapLabels[0].text = "Borderless";
                break;
            case 1:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                swapLabels[0].text = "Maximized";
                break;
            case 2:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                swapLabels[0].text = "Windowed";
                break;
        }
        if(currentSettings.vSync)
        {
            QualitySettings.vSyncCount = 1;
        } else
        {
            QualitySettings.vSyncCount = 0;
        }
        menuParticles.SetActive(currentSettings.particles);
        mm.musicSource.volume = currentSettings.musicVolume * currentSettings.masterVolume;
        mm.sfxSource.volume = currentSettings.sfxVolume * currentSettings.masterVolume;
    }
    public class SettingsObject
    {
        public int fullScreen;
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
