using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    [SerializeField] private Transform topSpawnPos;
    [SerializeField] private Transform bottomSpawnPos;
    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private int initFishNumber = 5;
    [SerializeField] private int maxFishNumber = 15;
    [SerializeField] private float timeToSpawnFish = 3f;





    private int fishCount;
    private float timer;



    private void Start()
    {
        for (int i = 0; i < initFishNumber; i++)
        {
            SpawnFish();
        }
    }


    private void Update()
    {
        timer += Time.deltaTime;

        if (timer > timeToSpawnFish)
        {
            if (fishCount < maxFishNumber && Random.value < .9f ? true : false)
            {
                SpawnFish();
            }
            timer = 0;
        }
    }

     


    private Vector3 GetRandomPos()
    {
        int signX = Random.value < .5f ? 1 : -1;

        return new Vector3(topSpawnPos.position.x * signX, Random.Range(bottomSpawnPos.position.y, topSpawnPos.position.y), transform.position.z); 
    }



    private void SpawnFish()
    {
        fishCount++;
        GameObject fish =  Instantiate(fishPrefab, GetRandomPos(), Quaternion.identity , transform);
    }


    public void onFishDie()
    {
        fishCount--;
        if (Random.value < .5f ? true : false)
        {
        SpawnFish();
        }

    }


}
