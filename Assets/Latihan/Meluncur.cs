using UnityEngine;

public class Meluncur : MonoBehaviour
{
    private Rigidbody rb;
    private float chargingBullet = 0f;
    private float KW;
    bool isTrue;
    public Transform center;
    private Vector3 ukuran = new Vector3(1f, 1f, 1f);
    public float kecepatanTembak = 10f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.sleepThreshold = 1f;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * KW, Space.Self);

        //if (Input.GetKey("space"))
        //{
        //    chargingBullet += 10f * Time.fixedDeltaTime;
        //    KW = chargingBullet;
        //    isTrue = true;
        //}
    }

    private void FixedUpdate()
    {
        if ((transform.parent == null) && (isTrue))
        {
            rb.isKinematic = false;
            tembak();
            isTrue = false;
        }

        Duar();

        
    }

    private void tembak()
    {
        rb.angularVelocity = transform.up * (chargingBullet * Mathf.Deg2Rad);
        rb.AddForce(transform.up * kecepatanTembak, ForceMode.Impulse);
        KW = 0f;
    }

    private void Duar()
    {
        rb.excludeLayers = LayerMask.GetMask("Enemies");
        LayerMask targetLayer = LayerMask.GetMask("Enemies");

        Collider[] kena = Physics.OverlapBox(
            center.position,
            ukuran / 2,
            center.rotation,
            targetLayer
            );

        foreach (Collider satu in kena)
        {
            IDamageable enemy = satu.GetComponent<IDamageable>();

            if ((enemy != null) && (targetLayer == rb.excludeLayers))
            {
                enemy.TakeDamage(200, 0);
            }
        }
    }
}
