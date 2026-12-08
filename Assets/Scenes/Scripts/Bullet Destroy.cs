using UnityEngine;

public class BulletDestroy : MonoBehaviour
{
    public Gamemanager GM;
    public PlayerMovement Plr;
    public GameObject bullet;
    
    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "P1"  || other.gameObject.tag == "P2")
        {
            if(Plr.isAlive)
            {
                Plr.gameObject.GetComponent<PlayerMovement>().health -= 10;
                GM.StartCoroutine(GM.FlashRed(other.gameObject));
            }
        }
    }

    public void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.tag == "Wall" || other.gameObject.tag == "P1" 
            || other.gameObject.tag == "P2")
        {
            Destroy(gameObject);
      
        }
    }
}   
 
   
