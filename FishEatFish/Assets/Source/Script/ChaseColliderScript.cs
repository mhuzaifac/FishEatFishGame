using UnityEngine;

public class ChaseColliderScript : MonoBehaviour
{


    FishScript parent;


    private void Awake()
    {
        parent = GetComponentInParent<FishScript>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (PlayerScript.Instance.fishLevel >= parent.FISH_LEVEL)
        {
            if (collision.gameObject.TryGetComponent(out PlayerScript player))
            {
                parent.isChasing = true;
            }

        }

    }



}
