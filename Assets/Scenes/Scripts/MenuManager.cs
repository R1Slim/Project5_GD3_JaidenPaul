using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject LevelSelectMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainMenu.SetActive(true);
        LevelSelectMenu.SetActive(false);
    }

    // Update is called once per frame
    public void PlayGame()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void LevelSelect()
    {
        MainMenu.SetActive(false);
        LevelSelectMenu.SetActive(true);
    }
    public void BackToMainMenu()
    {
        MainMenu.SetActive(true);
        LevelSelectMenu.SetActive(false);
    }
    public void LoadLevel(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }
    public void CompleteLevel()
    {
        int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentLevelIndex + 1);
    }
    public void Back()
    {
        MainMenu.SetActive(true);
        LevelSelectMenu.SetActive(false);
    }

}
