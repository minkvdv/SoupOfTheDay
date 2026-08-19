using UnityEngine;

public class DestroyOnImpact : MonoBehaviour
{
    public string col;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(col))
        {
            Destroy(collision.gameObject);
        }
    }
}
