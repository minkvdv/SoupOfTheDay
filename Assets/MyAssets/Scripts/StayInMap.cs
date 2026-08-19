using UnityEngine;


public class StayInMap: MonoBehaviour
{
    public GameObject player;

    private Vector3 position;

    void Start()
    {

    }


    void Update()
    {
        PlaceBackInFrame();
    }

    public void PlaceBackInFrame()
    {
        position = transform.position;


        if (player.transform.position.x > 10)
        {
            position.x = -10;
        }
        if (player.transform.position.x < -10)
        {
            position.x = 10;
        }
        if (player.transform.position.z > 6)
        {
            position.z = -6;
        }
        if (player.transform.position.z < -6)
        {
            position.z = 6;
        }

        player.transform.position = position;

    }
}
