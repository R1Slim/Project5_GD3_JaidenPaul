using JetBrains.Annotations;
using System.Collections;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem.Android;
using UnityEngine.Rendering.Universal;

public class Gamemanager : MonoBehaviour
{
    public P1Movement Player1;
    public P2Movement Player2;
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
       
        if (playermovement.LightsOn != true)
        {
            GlobalLight.intensity = 0f;
            playermovement.canshoot = false;
        }
        else
        {
            GlobalLight.intensity = 1f;
            playermovement.canshoot = true;
        }
       
        


        //if (Shootout)
        //{
        //    Timer -= Time.deltaTime;
        //    if (Input.GetKeyDown(KeyCode.LeftShift))
        //    {
        //        shootbulletsp1();
        //    }
        //    if (Input.GetKeyDown(KeyCode.RightShift))
        //    {
        //        shootbulletsp2();
        //    }
        //}

        //public void shootbulletsp12()

        //    ()
        //{
        //    Instantiate(bullet, transform.position, Quaternion.identity);

    }
    public IEnumerator ResetSpeed(PlayerMovement p)
    {
        p.SearchingForPlayer = false;
        p.canshoot = false;
        yield return new WaitForSeconds(3f);
        p.speed = 5f;
        p.SearchingForPlayer = true;
        playermovement.LightsOn = false;
        p.GetComponent<SpriteRenderer>().color = p.OriginalColor;
    }


}

