using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseContainer;
    [SerializeField] private GameObject saveMessage;
    [SerializeField] private SaveManager sm;
    private bool toggleState = false;
    void Start()
    {
        pauseContainer.SetActive(false);
    }
    void Update()
    {
        
    }
    public void ToggleMenu()
    {
        if(toggleState)
        {
            pauseContainer.SetActive(false);
            toggleState = false;
        } else
        {
            pauseContainer.SetActive(true);
            saveMessage.SetActive(false);
            toggleState = true;
        }
    }
    public void ResumeGame()
    {
        pauseContainer.SetActive(false);
        toggleState = false;
    }
    public void SaveGame()
    {
        sm.SaveGame(0);
        saveMessage.SetActive(true);
    }
    public void QuitGame()
    {
        sm.SaveGame(0);
        SceneManager.LoadScene("MainMenu");
    }
}
