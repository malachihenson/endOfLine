using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;


public class DialogRenderer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialogText;
    [SerializeField] private Image portraitBox;
    [SerializeField] private Sprite[] portraits;
    [SerializeField] private SettingsManager sm;
    [SerializeField] private TextAsset[] langFiles;
    [SerializeField] private GameObject dialogObject;
    [SerializeField] private GameObject nextIndicator;
    [SerializeField] private AudioSource talk;
    private TextLines JsonLines;
    private string textToRender;
    private int currentChar = 0;
    void Start()
    {
        //Debug.Log(langFiles[sm.language].text);
        JsonLines = JsonUtility.FromJson<TextLines>(langFiles[sm.language].text);
    }
    void Update()
    {
        
    }
    public void CustomRender(string text)
    {
        textToRender = text;
        portraitBox.gameObject.SetActive(false);
        dialogText.text = "";
        currentChar = 0;
        InvokeRepeating("RenderChar", 0.1f, 0.02f);
    }
    public void RenderText(int idToRender, bool lastLine)
    {
        if(lastLine)
        {
            nextIndicator.SetActive(false);
        } else
        {
            nextIndicator.SetActive(true);
        }
        textToRender = JsonLines.lines[idToRender].text;
        if(JsonLines.lines[idToRender].portrait == -1)
        {
            nextIndicator.GetComponent<RectTransform>().anchoredPosition = new Vector2(450, -68);
            portraitBox.gameObject.SetActive(false);
        } else
        {
            nextIndicator.GetComponent<RectTransform>().anchoredPosition = new Vector2(275, -68);
            portraitBox.gameObject.SetActive(true);
            portraitBox.sprite = portraits[JsonLines.lines[idToRender].portrait];
        }
        dialogText.text = "";
        currentChar = 0;
        InvokeRepeating("RenderChar", 0.1f, JsonLines.lines[idToRender].speed);
    }
    public void ToggleBox(bool toggleValue)
    {
        if(toggleValue)
        {
            dialogObject.SetActive(true);
        } else
        {
            dialogObject.SetActive(false);
        }
    }
    void RenderChar()
    {
        if(currentChar == textToRender.Length)
        {
            CancelInvoke();
        } else
        {
            if(currentChar % 2 == 0 && textToRender[currentChar] != ' ')
            {
                talk.Play();
            }
            dialogText.text += textToRender[currentChar];
            currentChar++;
        }
    }
}
[System.Serializable]
public class Line
{
    public string name;
    public string text;
    public int portrait;
    public float speed;
}
[System.Serializable]
public class TextLines
{
    public Line[] lines;
}