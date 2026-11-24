using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
public class MenuManager : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject LevelSelectMenu;
    public GameObject Settings;
    public float volume = .5f;
    public bool isMuted = false;
    public Slider VolumeSlider;
    public TextMeshProUGUI VolumeTXT;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        VolumeSlider.value = volume;
        AudioListener.volume = volume;
    }
    void Start()
    {
        MainMenu.SetActive(true);
        LevelSelectMenu.SetActive(false);
        Settings.SetActive(false);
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
    public void OpenSettings()
    {
        MainMenu.SetActive(false);
        Settings.SetActive(true);
    }
    public void BackToMainMenu()
    {
        MainMenu.SetActive(true);
        LevelSelectMenu.SetActive(false);
        Settings.SetActive(false);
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
        Settings.SetActive(false);
    }
    public void ToggleMute(bool mute)
    {
        AudioListener.volume = mute ? 0f : volume;

        isMuted = mute;
    }
    public void SetVolume(float newVolume)
    {
        volume = newVolume;
        VolumeTXT.text = $"Volume: " + (newVolume * 100).ToString("F0") + "%";
        if (isMuted) return;
        AudioListener.volume = newVolume;
    }
    public void LoadScene(int SceneIndex)
    {
        StartCoroutine(LoadSceneAsync(SceneIndex));
    }
    public IEnumerator LoadSceneAsync(int SceneIndex)
    {
       var loadingOperation = SceneManager.LoadSceneAsync(SceneIndex);
        while (!loadingOperation.isDone)
        {
            Debug.Log("Loading progress: " + (loadingOperation.progress * 100) + "%");
            yield return null;
        }
        Scene newLoadedscene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newLoadedscene);
    }
}
