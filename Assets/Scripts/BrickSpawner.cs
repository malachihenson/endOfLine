using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BrickSpawner : MonoBehaviour
{
    [SerializeField] private GameObject brick1;
    [SerializeField] private bool flipped;
    private int nextBrickType = 0;
    private int brickVariant = 0;
    private int randomValue;
    private int countValue;
    private GameObject brick;
    public List<GameObject> bricks = new List<GameObject>();
    [SerializeField] private Sprite[] brickSprites;
    public List<int> chances = new List<int>();
    public List<int> variants = new List<int>();
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public void SpawnBrick(int times)
    {
        //animate this using invokerepeating eventually
        for(int i=0; i<times; i++)
        {
            for(int j=0; j<bricks.Count; j++)
            {
                bricks[j].GetComponent<BrickController>().MoveUp(flipped);
            }
            brick = Instantiate(brick1, Vector3.zero, transform.rotation);
            randomValue = Random.Range(0, 100);
            countValue = 0;
            brickVariant = 0;
            for(int j=0; j<chances.Count; j++)
            {
                if(randomValue < countValue + chances[j])
                {
                    brickVariant = variants[j];
                }
                countValue += chances[j];
            }
            brick.GetComponent<BrickController>().variant = brickVariant;
            if(nextBrickType == 0)
            {
                brick.GetComponent<Image>().sprite = brickSprites[brickVariant * 2];
                nextBrickType = 1;
            } else
            {
                brick.GetComponent<Image>().sprite = brickSprites[(brickVariant * 2) + 1];
                nextBrickType = 0;
            }
            if(brickVariant == 2) {
                brick.GetComponent<BrickController>().health = 2;
            } else {
                brick.GetComponent<BrickController>().health = 1;
            }
            brick.transform.parent = this.transform;
            brick.transform.localScale = Vector3.one;
            if(flipped)
            {
                brick.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 101, 0);
            } else
            {
                brick.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -101, 0);
            }
            bricks.Add(brick);
        }
    }
    public void EndGame()
    {
        for(int i=0; i<bricks.Count; i++)
        {
            Destroy(bricks[i]);
        }
        bricks.Clear();
    }
}
