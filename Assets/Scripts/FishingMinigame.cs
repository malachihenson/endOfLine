using System;
using System.Collections;
using UnityEngine;

public class FishingMinigame : MonoBehaviour
{
    [SerializeField] private PlayerMove pm;
    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private Sprite[] fishSprites;
    private int luckValue;
    private int currentFish;
    private GameObject currentFishObj;
    private bool spawnedFish = false;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public void StartFishing()
    {
        StartCoroutine(SpawnFish());
    }
    IEnumerator SpawnFish()
    {
        Destroy(currentFishObj);
        Bounds fishBounds = gameObject.GetComponent<SpriteRenderer>().bounds;
        yield return new WaitForSeconds(UnityEngine.Random.Range(3.0f, 5.0f));
        GameObject newFish = Instantiate(fishPrefab, new Vector3(0, 0, 0), transform.rotation);
        newFish.transform.SetParent(transform.parent);
        newFish.transform.position = new Vector3(UnityEngine.Random.Range(fishBounds.min.x, fishBounds.max.x), UnityEngine.Random.Range(fishBounds.min.y, fishBounds.max.y), 0);
        newFish.GetComponent<FishController>().hook = pm.rodEndPos;
        currentFishObj = newFish;
        spawnedFish = true;
        luckValue = UnityEngine.Random.Range(1, 501);
        if(luckValue < 500)
        {
            currentFish = UnityEngine.Random.Range(0, 4);
            newFish.GetComponent<SpriteRenderer>().sprite = fishSprites[currentFish];
        } else
        {
            currentFish = 4;
            newFish.GetComponent<SpriteRenderer>().sprite = fishSprites[4];
        }
    }
    public bool Reel()
    {
        if(currentFishObj)
        {
            Destroy(currentFishObj);
            if(spawnedFish && currentFishObj.GetComponent<FishController>().bitten)
            {
                StartCoroutine(AnnounceReel());
                return true;
            } else
            {
                return false;
            }
        } else
        {
            return false;
        }
        
    }
    IEnumerator AnnounceReel()
    {
        yield return new WaitForSeconds(0.25f);
        pm.AnnounceItem(currentFish + 4);
    }
}
