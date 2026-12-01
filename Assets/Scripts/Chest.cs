using System.Collections.Generic;
using UnityEngine;
public class Chest : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Sprite openSprite;
    public List<int> loot;
    public ChestManager cm;
    public int id;
    void Start()
    {
        sr.sprite = closedSprite;
    }
    public void ToggleChest(bool state)
    {
        if(state)
        {
            sr.sprite = openSprite;
        } else
        {
            sr.sprite = closedSprite;
        }
    }
}
