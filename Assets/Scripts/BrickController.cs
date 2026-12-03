using UnityEngine;

public class BrickController : MonoBehaviour
{
    public int variant;
    private RectTransform rt;
    public int health;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    //eventually interpolate this movement
    public void MoveUp(bool flipped)
    {
        if(flipped)
        {
            gameObject.GetComponent<RectTransform>().anchoredPosition -= Vector2.up * 7;
        } else
        {
            gameObject.GetComponent<RectTransform>().anchoredPosition += Vector2.up * 7;
        }
    }
}
