using UnityEngine;
using TMPro;
using System;
public class ShopManager : MonoBehaviour
{
    [SerializeField] private GameObject shopContainer;
    [SerializeField] private GameObject shopSelector;
    [SerializeField] private GameObject invSelector;
    [SerializeField] private GameObject invChoice;
    [SerializeField] private TextMeshProUGUI shopBody;
    [SerializeField] private TextMeshProUGUI shopPrices;
    [SerializeField] private TextMeshProUGUI shopDesc;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI invBody;
    [SerializeField] private TextMeshProUGUI invCount;
    [SerializeField] private TextAsset[] langFiles;
    [SerializeField] private InventoryManager im;
    [SerializeField] private PlayerMove pm;
    [SerializeField] private Vector2Int bottomPos;
    public Shopkeeper currentShopkeeper;
    private bool shopOpen = false;
    private int selectorState;
    private int selectorPos;
    private int subSelectorPos;
    private int shopNum;
    private int invNum;
    private Item selectedItem;
    void Start()
    {
        shopContainer.SetActive(false);
        invChoice.SetActive(false);
        
    }
    void Update()
    {
        
    }
    public void ToggleShop() {
        if(!shopOpen) {
            shopOpen = true;
            shopContainer.SetActive(true);
            invSelector.SetActive(false);
            shopSelector.SetActive(true);
            selectorState = 0;
            selectorPos = 0;
            subSelectorPos = 0;
            shopSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78);
            invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78);
            shopBody.text = "";
            shopNum = currentShopkeeper.shopItems.Length;
            for(int i=0; i<shopNum; i++)
            {
                shopBody.text += im.allItems.items[currentShopkeeper.shopItems[i]].name + "\n";
            }
            shopPrices.text = "";
            for(int i=0; i<shopNum; i++)
            {
                shopPrices.text += im.allItems.items[currentShopkeeper.shopItems[i]].price.ToString() + "¢\n";
            }
            UpdateCoins();
            UpdateInv();
            
        } else {
            shopOpen = false;
            shopContainer.SetActive(false);
            pm.movementEnabled = true;
            pm.pi.SwitchCurrentActionMap("Player");
        }
    }
    public void SelectItem()
    {
        if(selectorState == 0)
        {
            if(selectorPos == shopNum)
            {
                ToggleShop();
            } else
            {
                selectedItem = im.allItems.items[currentShopkeeper.shopItems[selectorPos]];
                if(im.coins > selectedItem.price)
                {
                    im.coins -= selectedItem.price;
                    im.items.Add(selectedItem.id);
                    UpdateCoins();
                    UpdateInv();
                }
            }
        } else if(selectorState == 1)
        {
            selectorState = 2;
            invChoice.SetActive(true);
            subSelectorPos = 0;
            invChoice.GetComponent<RectTransform>().anchoredPosition = new Vector2(-120, 78 - (12.5f * selectorPos));
            invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-120, 95 - (12.5f * selectorPos));
        } else
        {
            if(subSelectorPos == 0)
            {
                im.coins += (int)Math.Floor(im.allItems.items[im.items[selectorPos]].price * 0.6f);
                im.items.RemoveAt(selectorPos);
                UpdateCoins();
                UpdateInv();
            } else if (subSelectorPos == 1)
            {
                im.items.RemoveAt(selectorPos);
                UpdateInv();
            }
            if(invNum > 0)
            {
                selectorState = 1;
            } else
            {
                invSelector.SetActive(false);
                shopSelector.SetActive(true);
                selectorState = 0;
                selectorPos = 0;
                shopSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78);
            }
            invChoice.SetActive(false);
            invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78 - (12.5f * selectorPos));
        }
    }
    public void ChangeSelection(int dir)
    {
        if(selectorState == 0)
        {
            switch(dir)
            {
                case 1:
                    if(selectorPos == 0)
                    {
                        shopSelector.GetComponent<RectTransform>().anchoredPosition = bottomPos;
                        selectorPos = shopNum;
                    } else
                    {
                        if(selectorPos == shopNum)
                        {
                            shopSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78 - ((shopNum - 1) * 12.5f));
                        } else
                        {
                            shopSelector.GetComponent<RectTransform>().anchoredPosition += new Vector2(0, 12.5f);
                        }
                        selectorPos--;
                    }
                    break;
                case 0:
                    if(selectorPos == shopNum)
                    {
                        shopSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78);
                        selectorPos = 0;
                    } else
                    {
                        if(selectorPos == shopNum - 1)
                        {
                            shopSelector.GetComponent<RectTransform>().anchoredPosition = bottomPos;
                        } else
                        {
                            shopSelector.GetComponent<RectTransform>().anchoredPosition -= new Vector2(0, 12.5f);
                        }
                        selectorPos++;
                    }
                    break;
                case 3:
                    if(invNum > 0)
                    {
                        shopSelector.SetActive(false);
                        invSelector.SetActive(true);
                        selectorState = 1;
                        if(selectorPos == shopNum)
                        {
                            selectorPos--;
                        }
                        invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78 - (12.5f * selectorPos));
                    }
                    break;
            }
        } else if(selectorState == 1)
        {
            switch(dir)
            {
                case 1:
                    if(selectorPos == 0)
                    {
                        invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78 - (12.5f * (invNum - 1)));
                        selectorPos = invNum - 1;
                    } else
                    {
                        invSelector.GetComponent<RectTransform>().anchoredPosition += new Vector2(0, 12.5f);
                        selectorPos--;
                    }
                    break;
                case 0:
                    if(selectorPos == invNum - 1)
                    {
                        invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78);
                        selectorPos = 0;
                    } else
                    {
                        invSelector.GetComponent<RectTransform>().anchoredPosition -= new Vector2(0, 12.5f);
                        selectorPos++;
                    }
                    break;
                case 2:
                    invSelector.SetActive(false);
                    shopSelector.SetActive(true);
                    selectorState = 0;
                    selectorPos = 0;
                    shopSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-11, 78);
                    break;
            }
        } else
        {
            if(dir == 1)
            {
                if(subSelectorPos == 0)
                {
                    invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-120, 59 - (12.5f * selectorPos));
                    subSelectorPos = 2;
                } else
                {
                    invSelector.GetComponent<RectTransform>().anchoredPosition += new Vector2(0, 18);
                    subSelectorPos--;
                }
            } else if(dir == 0)
            {
                if(subSelectorPos == 2)
                {
                    invSelector.GetComponent<RectTransform>().anchoredPosition = new Vector2(-120, 95 - (12.5f * selectorPos));
                    subSelectorPos = 0;
                } else
                {
                    invSelector.GetComponent<RectTransform>().anchoredPosition -= new Vector2(0, 18);
                    subSelectorPos++;
                }
            }
        }
    }
    private void UpdateCoins()
    {
        coinsText.text = "Coins: " + im.coins.ToString();
    }
    private void UpdateInv()
    {
        invBody.text = "";
        invNum = im.items.Count;
        for(int i=0; i<invNum; i++)
        {
            invBody.text += im.allItems.items[im.items[i]].name + "\n";
        }
        invCount.text = invNum.ToString() + "/16";
    }
}
