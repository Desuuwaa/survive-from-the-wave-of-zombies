using UnityEngine;

public class Headshot : MonoBehaviour, IDamageable
{
    private EnemiesScript componenParent;

    private void Start()
    {
        componenParent = GetComponentInParent<EnemiesScript>();
    }

    public void TakeDamage(int damageAccepted, int pushForce)
    {
        damageAccepted *= 4;
        pushForce *= 2;

        componenParent.TakeDamage(damageAccepted, pushForce);
    }
}
