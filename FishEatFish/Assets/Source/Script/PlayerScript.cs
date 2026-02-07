using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance;

    [SerializeField] private float speed = 5f;
    [SerializeField] private Camera cam;
    [SerializeField] private SpriteRenderer sprite;





    private Vector3 dir;


    public int fishLevel;
    public float fishEXP = 0;
    



    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        fishLevel = 1;

    }

    private void Update()
    {
        Movement(speed);
        Boundries();


    }

 



    private void Movement(float speed)
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = transform.position.z;

        //flipping the image
        sprite.flipY = (mouseWorldPos.x < transform.position.x);
        dir =  (mouseWorldPos - transform.position).normalized;
        float angle = Mathf.Atan2(mouseWorldPos.y, mouseWorldPos.x) * Mathf.Rad2Deg ;
        //it will keep rotating the obj transform.Rotate(new Vector3(0f,0f,angle));
        Rotation(angle);
        
        //fix jittering

        if (Keyboard.current.wKey.isPressed)
        {
            if (Mathf.Abs(mouseWorldPos.x - transform.position.x) < .1f)
            {
                return;
            }
            transform.position += (Vector3)dir * speed * Time.deltaTime;
        }

        
    }


    private void Rotation(float angle)
    {
        //look at cursor
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }



    private void Boundries()
    {
        float heightBoundry = cam.orthographicSize;

        if (transform.position.y > heightBoundry)
        {
            transform.position = new Vector3( transform.position.x, -heightBoundry, transform.position.z);
        }
        else if (transform.position.y < -heightBoundry)
        {
            transform.position = new Vector3(transform.position.x, heightBoundry, transform.position.z);

        }

        //left and right 
        int widthBoundry = Mathf.FloorToInt(heightBoundry * cam.aspect);

        if (transform.position.x > widthBoundry + 3f)
        {
            transform.position = new Vector3(-widthBoundry, transform.position.y, transform.position.z);
        }
        else if(transform.position.x < -widthBoundry - 3f)
        {
            transform.position = new Vector3(widthBoundry, transform.position.y, transform.position.z);
        }
    }




    public void IncreaseEXP(int levelOfFishEaten)
    {
        fishEXP += (float)levelOfFishEaten / 4;
        IncreaseLevel(fishEXP);

    }

    private void IncreaseLevel(float fishExp)
    {
        if (fishExp > fishLevel * fishLevel)
        {
            fishLevel += 1;
            fishExp = 0;
        }
    }


}
