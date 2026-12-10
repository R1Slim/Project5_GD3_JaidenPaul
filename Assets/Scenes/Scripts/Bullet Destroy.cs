using UnityEngine;

public class BulletDestroy : MonoBehaviour
{
    public Gamemanager GM;
   
    public GameObject bullet;
    
    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.TryGetComponent<PlayerMovement>(out PlayerMovement player))
        {
            if (player.isAlive)
            {
                player.health -= 10;
                GM.StartCoroutine(GM.FlashRed(other.gameObject));
            }
            else
            {
                player.Gameover(other.gameObject);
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
 
   
