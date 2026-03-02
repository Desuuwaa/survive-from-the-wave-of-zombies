using UnityEngine;

public class InertiaTester : MonoBehaviour
{
    [Header("Pengaturan Putaran")]
    public float kekuatanPutar = 10f; // Kekuatan tendangan putar

    [Header("Modifikasi Inersia")]
    public bool aktifkanInersiaBerat = false; // Centang ini di Inspector buat Kubus B
    public Vector3 pengaliInersia = new Vector3(1, 10, 1); // Kita bikin Sumbu Y 10x lebih berat!

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Tampilkan Inersia Awal (Default)
        Debug.Log(gameObject.name + " Inersia Asli: " + rb.inertiaTensor);

        if (aktifkanInersiaBerat)
        {
            // Hapus inersia otomatis Unity
            rb.ResetInertiaTensor();

            // Kalkulasi Inersia Baru (Asli * Pengali)
            Vector3 inersiaBaru = new Vector3(
                rb.inertiaTensor.x * pengaliInersia.x,
                rb.inertiaTensor.y * pengaliInersia.y, // Sumbu Y kita beratkan!
                rb.inertiaTensor.z * pengaliInersia.z
            );

            // Terapkan ke Rigidbody
            rb.inertiaTensor = inersiaBaru;

            Debug.Log(gameObject.name + " Inersia MODIFIKASI: " + rb.inertiaTensor);
        }
    }

    void FixedUpdate()
    {
        // Tekan SPASI untuk memutar kedua kubus
        if (Input.GetKey(KeyCode.Space))
        {
            // Putar pada sumbu Y (Seperti gasing)
            rb.AddTorque(Vector3.up * kekuatanPutar, ForceMode.Force);
        }
    }
}