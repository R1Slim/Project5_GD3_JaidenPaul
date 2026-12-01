using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
public class PersistientSceneManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartMainMenu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}

