using UnityEngine;

public class BodyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float sensitivity = 20f;
    [SerializeField] private float jump = 4f;
    private float headYaw = 0f;
    private float moveX;
    private float moveY;
    private float mouseX;
    private Rigidbody rb;
    private float darah = 100f;
    private bool isBulletChange = true;



    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }


    private void Update()
    {
        if (darah <= 0)
        {
            Destroy(gameObject);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            isBulletChange = !isBulletChange;
            GameManager.instance.ChangeNameBulletUI(isBulletChange);
            GameObject instanceAmmo = GameObject.FindGameObjectWithTag("GiveDamageBullet");
            Ubah_Ubah canshoot = instanceAmmo.GetComponent<Ubah_Ubah>();
            canshoot.canShot = isBulletChange;
        }
    }


    private void FixedUpdate()
    {
        mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.fixedDeltaTime;
        moveX = Input.GetAxis("Horizontal") * speed * Time.fixedDeltaTime;
        moveY = Input.GetAxis("Vertical") * speed * Time.fixedDeltaTime;

        headYaw += mouseX;

        Vector3 arah = (transform.forward * moveY) + (transform.right * moveX);
        Quaternion putar = Quaternion.Euler(0f, headYaw, 0f);

        rb.MovePosition(rb.position + arah);
        rb.MoveRotation(putar);
    }

    public void KurangiDarah(float darah)
    {
        this.darah -= darah;
        Debug.Log("Darah berkurang menyisakan: " + this.darah + " HP");
    }


    public void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.CompareTag("ItemPeluru"))
        {
            GameObject ItemPeluru = GameObject.FindGameObjectWithTag("ItemPeluru");
            Destroy(ItemPeluru.gameObject);

            GameManager.instance.SetAmmo(2);
        }
    }





    public void Jump()
    {
        rb.AddForce(Vector3.up * jump, ForceMode.Impulse);
    }
}
