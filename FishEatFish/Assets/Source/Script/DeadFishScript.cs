using UnityEngine;

public class DeadFishScript : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3.5f;
  



    private float time = 0f;
    private SpriteRenderer sprite;



    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        
    }

    private void Update()
    {
        time += Time.deltaTime;
        if (time > lifeTime)
        {
            Destroy(gameObject);
        }
    }


    public void ApplyFlip(Vector3 dir)
    {
        sprite.flipX = dir.x < 0;
        
    }



}
