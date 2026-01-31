using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Camera cam;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    
    
    
    private Vector3 dir;


    public int fishLevel {  get; private set; }



    private void Awake()
    {
        fishLevel = 1;
    }


    private void Update()
    {
        Movement(speed);
        Boundries();

    }

    private void FixedUpdate()
    {
       
    }



    private void Movement(float speed)
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint( new Vector3(mouseScreenPos.x , mouseScreenPos.y , 0 ));
        dir =  (mouseWorldPos - transform.position).normalized;
        float angle = Mathf.Atan2(mouseWorldPos.y, mouseWorldPos.x) * Mathf.Rad2Deg ;

        //it will keep rotating the obj transform.Rotate(new Vector3(0f,0f,angle));

        //transform.eulerAngles = new Vector3(0, 0, angle) ;
        Rotation(angle);

        if (Keyboard.current.wKey.isPressed)
        {
            transform.position += new Vector3(dir.x, dir.y, 0) * speed * Time.deltaTime;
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

        if (transform.position.x > widthBoundry)
        {
            transform.position = new Vector3(-widthBoundry, transform.position.y, transform.position.z);
        }
        else if(transform.position.x < -widthBoundry)
        {
            transform.position = new Vector3(widthBoundry, transform.position.y, transform.position.z);
        }
    }







}
