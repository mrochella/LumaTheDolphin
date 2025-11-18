using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [SerializeField] private float lifeTime = 1.5f; 

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}
