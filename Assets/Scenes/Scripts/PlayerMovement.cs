
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D PlayerRb;
    public SpriteRenderer PlayerSr;
    public BoxCollider2D PlayerCol;
    public Transform flashlight;
    public int health = 100;
    public float smoothness = 0.075f;
    public float speed = 5f;
    public Vector2 desired;
    public bool isfacingright;
    public float radius = 6.5f;
    public bool LightsOn = false;

    public bool SearchingForPlayer;
    public Animation anim;
   
    public Gamemanager GM;
    public GameObject bullet;
    public Transform PlayerTransform;
    public float bulletSpeed = 10f;
    
    public bool isAlive = true;
    public LayerMask mask;

    public Color OriginalColor;
    public bool canshoot = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Awake()
    {
        PlayerCol = GetComponent<BoxCollider2D>();
        PlayerRb = GetComponent<Rigidbody2D>();
        PlayerSr = GetComponent<SpriteRenderer>();
        OriginalColor = PlayerSr.color;

    }
    void Start()
    {
        SearchingForPlayer = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerCol.name == "P1")
        {
            EasedDirectionwasd();
            RaycastAngle(PlayerRb.linearVelocity);
            if (canshoot && Input.GetKeyDown(KeyCode.Tab))
            {
                shoot(transform);
            }
            
        }
        if (PlayerCol.name == "P2")
        {
            EasedDirectionArrows();
            RaycastAngle(PlayerRb.linearVelocity);
            if (canshoot && Input.GetKeyDown(KeyCode.Backslash))
            {
                shoot(transform);
            }
        }


    }
    void EasedDirectionwasd()
    {
        desired = Vector2.zero;

        if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("up");
            desired.y = speed;

        }
        if (Input.GetKey(KeyCode.S))
        {
            Debug.Log("down");
            desired.y = -speed;

        }
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log("Right");
            desired.x = speed;

        }
        if (Input.GetKey(KeyCode.A))
        {
            Debug.Log("left");

            desired.x = -speed;
        }
        Vector2 direction = desired.normalized;
        if (desired == Vector2.zero && PlayerRb.linearVelocity != Vector2.zero)
        {
            desired = -PlayerRb.linearVelocity * .5f;
        }

        Vector2 vel = Vector2.Lerp(PlayerRb.linearVelocity, desired, smoothness);
        PlayerRb.linearVelocity = vel;
        if (!LightsOn)
        {
            if (SearchingForPlayer == true)
            {
                RaycastHit2D hit = Physics2D.Raycast(transform.position, vel.normalized, radius);
                Debug.DrawRay(transform.position, vel.normalized * radius, Color.red);

            }
        }
        flashlight.up = vel.normalized;
    }
    void EasedDirectionArrows()
    {
        desired = Vector2.zero;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            Debug.Log("up");
            desired.y = speed;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            Debug.Log("down");
            desired.y = -speed;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            Debug.Log("Right");
            desired.x = speed;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Debug.Log("left");
            desired.x = -speed;
        }
        Vector2 direction = desired.normalized;
        if (desired == Vector2.zero && PlayerRb.linearVelocity != Vector2.zero)
        {
            desired = -PlayerRb.linearVelocity * .5f;
        }

        Vector2 vel = Vector2.Lerp(PlayerRb.linearVelocity, desired, smoothness);
        PlayerRb.linearVelocity = vel;
        if (!LightsOn)
        {
            if (SearchingForPlayer == true)
            {
                RaycastHit2D hit = Physics2D.Raycast(transform.position, vel.normalized, radius);
                Debug.DrawRay(transform.position, vel.normalized * radius, Color.red);
            }
        }
        flashlight.up = vel.normalized;
    }
    public void RaycastAngle(Vector2 PlayerDirection)
    {
        if (!LightsOn)
        {
            if (SearchingForPlayer == true)
            {

                for (int i = 0; i < 4; i++)
                {
                    //if 1 or 2, direction is positive, if 3 or 4, direction is negative
                    float direction = i < 2 ? 1f : -1f;
                    //angle offset is 6.875 degrees for each raycast, multiplied by the direction
                    float angleOffset = 6.875f * ((i % 2) + 1) * direction;

                    Vector3 angle = Quaternion.Euler(0, 0, angleOffset) * PlayerDirection;

                    RaycastHit2D hitinfo = Physics2D.Raycast(transform.position, angle.normalized, radius, mask);

                    Debug.DrawRay(transform.position, angle.normalized * radius, Color.purple);

                    if (hitinfo)
                    {
                        Debug.Log(hitinfo.collider.gameObject);

                        if (hitinfo.collider.CompareTag("P1") || hitinfo.collider.CompareTag("P2"))
                        {
                            SpeedUp(hitinfo.collider);
                        }
                    }
                }
            }
        }

        if (LightsOn)
        {
            Debug.Log("Lights on");
        }
        if (!LightsOn)
        {
            Debug.Log("Lights Off");
        }
        if(health <= 0)
        {
            isAlive = false;
        }

    }
    void shoot(Transform PlayerTransform)
    {
        Vector3 offset = transform.up * 1.5f;
        SearchingForPlayer = false;
        GameObject newBullet = Instantiate(bullet, PlayerTransform.position + offset, Quaternion.identity);
        Rigidbody2D bulletRb = newBullet.GetComponent<Rigidbody2D>();
        bulletRb.linearVelocity = PlayerTransform.up * bulletSpeed;
      
    }
    void SpeedUp(Collider2D other)
    {   

        other.GetComponent<SpriteRenderer>().color = Color.red;
        PlayerMovement p = other.gameObject.GetComponent<PlayerMovement>();
        p.SearchingForPlayer = false;
        if (p != null)
            p.speed = 10f;
        LightsOn = true;
        GM.TurnLightsOn();
        canshoot = true;
        
        StartCoroutine(GM.ResetSpeed(p));
        
    }
    public void Gameover()
    {
        if (health <= 0)
        {
            anim.Play("Death");
            isAlive = false;
            PlayerRb.linearVelocity = Vector2.zero;
            PlayerRb.angularVelocity = 0f;
            PlayerRb.simulated = false;
            PlayerSr.enabled = false;
            PlayerCol.enabled = false;
            StartCoroutine(GM.LoadNextLevel());
        }
    }
}
    // Update is called once per frame
    
