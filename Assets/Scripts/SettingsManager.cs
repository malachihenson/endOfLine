using System.IO;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    // 0 = english, 1 = spanish (to do much later)
    public int language;
    public bool autoSprint;
    private string settingsPath;
    private SettingsObject settingsObject = new SettingsObject();
    [SerializeField] private ParticleSystem[] allParticles;
    void Awake()
    {
        settingsPath = Application.persistentDataPath + "/settings.save";
        string json = File.ReadAllText(settingsPath);
        settingsObject = JsonUtility.FromJson<SettingsObject>(json);
        autoSprint = settingsObject.autoSprint;
        if(!settingsObject.particles)
        {
            for(int i=0; i<allParticles.Length; i++)
            {
                allParticles[i].Stop();
            }
        }
    }
    void Start()
    {
        
    }
    void Update()
    {
        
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
