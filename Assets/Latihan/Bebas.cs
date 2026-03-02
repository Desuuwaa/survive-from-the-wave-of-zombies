using UnityEngine;

public class Bebas : MonoBehaviour
{
    private void FixedUpdate()
    {
        RaycastHit hit;
        bool kena = Physics.Linecast(new Vector3(-28f, 1f, 11f), new Vector3(-20f, 1f, 11f), out hit);

        if (kena)
        {
            Debug.Log(hit.transform.name + " terkena jebakan!");
        }
    }
}