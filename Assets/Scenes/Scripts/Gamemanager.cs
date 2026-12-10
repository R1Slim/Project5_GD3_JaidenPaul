
using System.Collections;

using UnityEngine;

using UnityEngine.Rendering.Universal;

public class Gamemanager : MonoBehaviour
{
    public PlayerMovement Player1;
    public PlayerMovement Player2;
    public Light2D GlobalLight;
    public float Timer = 5f;
    public PlayerMovement playermovement;
    public bool Shootout;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       



    }
    public void TurnLightsOn()
    {
       
        GlobalLight.intensity = 1f;
        playermovement.canshoot = true;
        

    }
    public void TurnLightsOff()
    {
     
        GlobalLight.intensity = 0f;
        playermovement.canshoot = false;
        playermovement.SearchingForPlayer = true;
    }
        
    
    public IEnumerator ResetSpeed(PlayerMovement p)
    {
        
        p.canshoot = false;
        yield return new WaitForSeconds(3f);
        p.speed = 5f;
        Player1.canshoot = false;
        Player2.canshoot = false;
        
        Player1.LightsOn = false;
        Player2.LightsOn = false;

        Player1.SearchingForPlayer = true;
        Player2.SearchingForPlayer = true;
        TurnLightsOff();
        p.GetComponent<SpriteRenderer>().color = p.OriginalColor;
    }
    public IEnumerator FlashRed(GameObject player)
    {
        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        sr.color = Color.darkRed;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;
    }
    public IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(10);
        int currentLevelIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentLevelIndex + 1);
    }

}