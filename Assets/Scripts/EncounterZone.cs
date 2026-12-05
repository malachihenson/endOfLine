using UnityEngine;
using UnityEngine.InputSystem;

public class EncounterZone : MonoBehaviour
{
    [SerializeField] private int[] encounters;
    [SerializeField] private PlayerMove pm;
    [SerializeField] private BattleManager bm;
    [SerializeField] private int zoneId;
    private int encounterTime;
    private int currentTime = 0;
    public bool timePaused = false;
    void Start()
    {
        encounterTime = Random.Range(1500, 2250);
    }
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if(currentTime < encounterTime && !timePaused)
            {
                currentTime++;
            } else if(currentTime >= encounterTime)
            {
                timePaused = true;
                currentTime = 0;
                encounterTime = Random.Range(2250, 3000);
                pm.pi.SwitchCurrentActionMap("UI");
                pm.context = 2;
                bm.currentZone = zoneId;
                bm.StartBattle(false, encounters[Random.Range(0, encounters.Length)]);
            }
        }
    }
}
