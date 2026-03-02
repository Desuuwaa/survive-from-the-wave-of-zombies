using UnityEngine;

public class HugeWall : MonoBehaviour
{


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            collision.rigidbody.AddForce(Vector3.back * 100f, ForceMode.Impulse);
        }
    }
}
