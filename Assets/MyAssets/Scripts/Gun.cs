using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class Gun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Rigidbody rb;
    public float bulletSpeed;

    public float shootDistance;
    

    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        Vector3 PlayerPosition = transform.position;
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {

            GameObject bullet = Instantiate(bulletPrefab, PlayerPosition * shootDistance, transform.rotation);

            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();

            bulletRb.linearVelocity = transform.forward * bulletSpeed;
            
        }

    }
}
