using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class TutorialManager : MonoBehaviour
{
    [SerializeField] private Image tutorialCover;
    [SerializeField] private Sprite[] coverSlides;
    [SerializeField] private RectTransform tutorialGuide;
    [SerializeField] private TextMeshProUGUI tutorialText;
    [SerializeField] private BattleManager bm;
    [SerializeField] private PlayerMove pm;
    [SerializeField] private AudioSource sfxSource;
    private int stage = -1;
    void Start()
    {
        tutorialText.text = "This is your attack bar. Your vector is at the bottom, and my firewall is at the top.";
        tutorialGuide.anchoredPosition = new Vector2(-75, 75);
        tutorialCover.sprite = coverSlides[0];
    }
    void Update()
    {
        
    }
    public void Advance()
    {
        Debug.Log(stage);
        sfxSource.Play();
        switch(stage)
        {
            case 0:
                tutorialText.text = "In order to win, your attack vector needs to break through my firewall so you can access the kill script in my files.";
                break;
            case 1:
                tutorialText.text = "You can see your progress through your breach meter here.";
                tutorialGuide.anchoredPosition = new Vector2(-10, 75);
                tutorialCover.sprite = coverSlides[1];
                break;
            case 2:
                tutorialText.text = "Your opponent is trying to breach your firewall, too! Don't let that happen!";
                tutorialGuide.anchoredPosition = new Vector2(20, -90);
                tutorialCover.sprite = coverSlides[2];
                break;
            case 3:
                tutorialText.text = "This is the challenge board, where you earn tokens to power your attack vector.";
                tutorialGuide.anchoredPosition = new Vector2(0, 80);
                tutorialCover.sprite = coverSlides[3];
                break;
            case 4:
                tutorialText.text = "Select your challenge difficulty here. Harder challenges earn more tokens.";
                tutorialGuide.anchoredPosition = new Vector2(0, 0);
                tutorialCover.sprite = coverSlides[4];
                break;
            case 5:
                tutorialText.text = "You can see how many tokens you have here.";
                tutorialCover.sprite = coverSlides[5];
                break;
            case 6:
                tutorialText.text = "Pushing will give your vector a boost! The cost rises with the number of times you've used it.";
                tutorialGuide.anchoredPosition = new Vector2(0, -100);
                tutorialCover.sprite = coverSlides[6];
                break;
            case 7:
                tutorialText.text = "Building will strengthen your firewall. It's usually a little cheaper than pushing.";
                tutorialGuide.anchoredPosition = new Vector2(0, 80);
                tutorialCover.sprite = coverSlides[7];
                break;
            case 8:
                tutorialText.text = "That's everything you need to know! Don't let your firewall be compromised! Good luck!";
                tutorialGuide.anchoredPosition = new Vector2(0, 0);
                tutorialCover.sprite = coverSlides[8];
                break;
            case 9:
                bm.TutorialAttack();
                pm.context = 2;
                gameObject.SetActive(false);
                break;
        }
        stage++;
    }
}
