using UnityEngine;

public class ChestManager : MonoBehaviour
{
    [SerializeField] private Chest[] chests;
    public bool[] taken = new bool[200];
    void Start()
    {
        for(int i=0; i<chests.Length; i++)
        {
            if(taken[i])
            {
                chests[i].loot.Clear();
            }
        }
    }
    void Update()
    {
        
    }
}
