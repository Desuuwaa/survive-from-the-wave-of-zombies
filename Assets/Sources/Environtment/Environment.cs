using Unity.VisualScripting;
using UnityEngine;

public class Environment : MonoBehaviour
{
    private Environment instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Physics.gravity = new Vector3(0f, -25f, 0f);
    }
}
