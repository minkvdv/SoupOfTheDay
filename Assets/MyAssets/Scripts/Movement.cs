using Unity.VisualScripting;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public GameObject player;
    public float rotationspeed;
    public Rigidbody rb;
    public Vector3 force;

    private void Start()
    {
        
    }

    private void Update()
    {
        
        if (Input.GetKey(KeyCode.Q))
        {
            player.transform.Rotate(0, -rotationspeed * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.E))
        {
            player.transform.Rotate(0, rotationspeed * Time.deltaTime, 0);
        }

        if (Input.GetKey(KeyCode.W))
        {
            rb.AddRelativeForce(force * Time.deltaTime);
        }
    }


}
