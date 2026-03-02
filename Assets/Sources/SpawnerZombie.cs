using System.Collections;
using UnityEngine;

public class SpawnerZombie : MonoBehaviour
{
    [SerializeField] private GameObject prefabs;

    private void Start()
    {
        StartCoroutine(SpawnZombie(2f));
    }

    private IEnumerator SpawnZombie(float time)
    {
        while (true)
        {
            float random = Random.Range(-33, 33);
            Instantiate(prefabs, new Vector3(36f, 1f, random), Quaternion.identity);

            yield return new WaitForSeconds(time);
        }
    }
}
