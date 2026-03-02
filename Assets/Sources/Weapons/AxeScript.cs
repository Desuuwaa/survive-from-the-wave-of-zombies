using UnityEngine;

public class AxeScript : MonoBehaviour
{
    [SerializeField] private int damage = 25;
    [SerializeField] private LayerMask choiceToAttack;
    [SerializeField] private Transform centerOfWeapon;
    [SerializeField] private Vector3 raycastSize = new Vector3(2f, 2f, 2f);

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TheAxeSwings();
        }
    }

    private void TheAxeSwings()
    {

        Collider[] colliderCollection = Physics.OverlapBox(
            centerOfWeapon.position,
            raycastSize / 2,
            centerOfWeapon.rotation,
            choiceToAttack
            );
       
        foreach (Collider collider in colliderCollection)
        {
            IDamageable enemy = collider.GetComponent<IDamageable>();
            
            if (enemy != null)
            {
                enemy.TakeDamage(damage, 0);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (centerOfWeapon != null)
        {
            Gizmos.color = Color.red;
            Gizmos.matrix = Matrix4x4.TRS(centerOfWeapon.position, centerOfWeapon.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, raycastSize);
        }
    }
}
