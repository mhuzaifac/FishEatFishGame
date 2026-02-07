using TMPro;
using UnityEngine;

public class FishScript : MonoBehaviour
{




    [SerializeField] private Sprite[] spriteList;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private TextMeshPro levelText;
    [Header("Fish variables")]

    [SerializeField] private float minSpeed = 15f;
    [SerializeField] private float maxSpeed = 25f;
    [SerializeField] private float chaseSpeed = 35f;
    [SerializeField] private float chaseTime = 1.5f;
    [SerializeField] private DeadFishScript deadFishScript;






    public bool isChasing = false;
    public int FISH_LEVEL = 1;

    private int minFishLevel;
    private int maxFishLevel;
    private SpawnerScript fishSpawner;
    private float timer = 0f;
    private Vector3 directionOfMovement = Vector3.right;
    private float fishSpeed;
    


    private void Awake()
    {
        fishSpawner = GetComponentInParent<SpawnerScript>();
        SelectRandomSprite();

    }


    private void Start()
    {
        GetRandomDir();
        fishSpeed = Random.Range(minSpeed, maxSpeed + 1);
        GetFishLevel();
    }


    private void GetFishLevel()
    {
        minFishLevel = PlayerScript.Instance.fishLevel > 3 ? PlayerScript.Instance.fishLevel - 3 :  1 ;
        maxFishLevel = PlayerScript.Instance.fishLevel + 2;
        FISH_LEVEL = Random.Range(minFishLevel, maxFishLevel + 1);
        levelText.text = FISH_LEVEL.ToString();


    }


    private void Update()
    {
        
        if (isChasing)
        {
            
            ChaseMovement(directionOfMovement, chaseSpeed);
            timer += Time.deltaTime;
            if (timer > chaseTime)
            {
                timer = 0;
                isChasing = false;
            }

        }
        else
        {
            NormalMovement(directionOfMovement, fishSpeed);  
        }

        Boundries();
    }



    private void NormalMovement(Vector3 dir, float speed)
    {
        transform.position += new Vector3(dir.x, dir.y, 0) * speed * Time.deltaTime;
    }

    private void ChaseMovement(Vector3 dir , float speed)
    {
        transform.position += new Vector3(dir.x, dir.y, 0) * speed * Time.deltaTime;

    }

    private void Boundries()
    {

        float offset = 3f;
        float heightBoundry = Camera.main.orthographicSize;

        if (transform.position.y > heightBoundry + offset)
        {
            transform.position = new Vector3(transform.position.x, -heightBoundry - offset, transform.position.z);
        }
        else if (transform.position.y < -heightBoundry - offset)
        {
            transform.position = new Vector3(transform.position.x, heightBoundry + offset, transform.position.z);

        }

        //left and right 
        int widthBoundry = Mathf.FloorToInt(heightBoundry * Camera.main.aspect);

        if (transform.position.x > widthBoundry + offset)
        {
            GetRandomDir();
            SelectRandomSprite();
            GetFishLevel();
            transform.position = new Vector3(-widthBoundry - offset, transform.position.y, transform.position.z);
        }
        else if (transform.position.x < -widthBoundry - offset)
        {
            GetRandomDir();
            SelectRandomSprite();
            GetFishLevel();
            transform.position = new Vector3(widthBoundry + offset, transform.position.y, transform.position.z);
        }
    }



    private void SelectRandomSprite()
    {
        int num = Random.Range(0, spriteList.Length);
        sprite.sprite = spriteList[num];
    }

    private void GetRandomDir()
    {
        Vector3 dir = Random.value < .5f ? Vector3.left : Vector3.right;
        sprite.flipX = dir == Vector3.left;
        directionOfMovement = dir;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.TryGetComponent(out PlayerScript player))
        {
            Debug.Log(FISH_LEVEL + "FI");
            Debug.Log(player.fishLevel + "pl");
            if (player.fishLevel >= FISH_LEVEL)
            {
                IfFishIsSmall(player);

            }
            else
            {
                IfFishIsLarge(player);

            }



        }
    }


    private void IfFishIsSmall(PlayerScript player)
    {
        player.IncreaseEXP(FISH_LEVEL);
        DeadFishScript deadFish = Instantiate<DeadFishScript>(deadFishScript, transform.position, Quaternion.identity);
        deadFish.ApplyFlip(directionOfMovement);
        fishSpawner.onFishDie();
        Destroy(gameObject);
    }

    private void IfFishIsLarge(PlayerScript player) 
    {
        player.fishEXP = 0;
        player.fishLevel = 1;
    }

}
