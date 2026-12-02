using JetBrains.Annotations;
using System.Collections;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem.Android;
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
       
        if (!Player1.LightsOn && !Player2.LightsOn)
        {
            GlobalLight.intensity = 0f;
            playermovement.canshoot = false;
        }
        else
        {
            GlobalLight.intensity = 1f;
            playermovement.canshoot = true;
        }


    }
    void TurnLightsOn()
    {

    }
    public IEnumerator ResetSpeed(PlayerMovement p)
    {
        p.SearchingForPlayer = false;
        p.canshoot = false;
        yield return new WaitForSeconds(3f);
        p.speed = 5f;
        Player1.canshoot = false;
        Player2.canshoot = false;
        p.SearchingForPlayer = true;
        Player1.LightsOn = false;
        Player2.LightsOn = false;
        p.GetComponent<SpriteRenderer>().color = p.OriginalColor;
    }


}

