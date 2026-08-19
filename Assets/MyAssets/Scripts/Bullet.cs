using System.Threading;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject bullet;

    [SerializeField] float lifeTime = 5f;


    
    private void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0)
        { 
            Destroy(bullet);
        }

    }
}
