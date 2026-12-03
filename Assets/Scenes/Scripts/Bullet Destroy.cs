using UnityEngine;

public class BulletDestroy : MonoBehaviour
{
    
    public GameObject bullet;
    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Wall" || other.gameObject.tag == "P1" 
            || other.gameObject.tag == "P2")
        {
            Destroy(gameObject);
        }
    }
}   
 
   
