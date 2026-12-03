using UnityEngine;

public class Shopkeeper : MonoBehaviour
{
    public ShopManager sm;
    public int[] shopItems;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public void OpenShop() {
        sm.ToggleShop();
    }
}
