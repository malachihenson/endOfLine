using UnityEngine;

public class NPCManager : MonoBehaviour
{
    [SerializeField] private NPCController[] npcs;
    public int[] npcStages;
    void Start()
    {
        for(int i=0; i<npcs.Length; i++)
        {
            if(i < npcStages.Length)
            {
                npcs[i].convStage = npcStages[i];
            } else
            {
                npcStages[i] = 0;
                npcs[i].convStage = 0;
            }
        }
    }
    void Update()
    {
        
    }
}
