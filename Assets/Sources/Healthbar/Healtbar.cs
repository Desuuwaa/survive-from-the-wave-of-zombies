using UnityEngine;

public class Healtbar : MonoBehaviour
{
    [SerializeField] private Transform player;

    private void Update()
    {
        transform.LookAt(player);
    }
}
