using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.UI;

public class EnemiesScript : MonoBehaviour, IDamageable
{
    private int health = 100;
    private Transform canvas;
    private Transform healthbar;
    private Slider healthSlider;
    private GameObject gameObjectPlayer;
    private Transform player;
    public float speed = 10f;
    private Rigidbody rb;

    private void Start()
    {
        canvas = transform.GetChild(0);
        healthbar = canvas.GetChild(0);
        healthSlider = healthbar.gameObject.GetComponent<Slider>();
        healthSlider.maxValue = health;
        healthSlider.value = health;
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 2f;
        gameObjectPlayer = GameObject.FindGameObjectWithTag("Player");
        player = gameObjectPlayer.GetComponent<Transform>();
    }

    private void Update()
    {
        transform.LookAt(player.position);

        if (healthSlider.value <= 0)
        {
            Destroy(gameObject);
            GameObject ItemPeluru = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Collider istrigger = ItemPeluru.GetComponent<Collider>();
            ItemPeluru.transform.position = transform.position;
            ItemPeluru.transform.localScale = new Vector3(.25f, .25f, .25f);
            ItemPeluru.tag = "ItemPeluru";
            ItemPeluru.name = "ItemPeluru";
            istrigger.isTrigger = true;
        }
    }

    private void FixedUpdate()
    {
        Vector3 distance = (player.position - transform.position).normalized;

        rb.MovePosition(rb.position + (distance * Time.deltaTime * speed));
    }

    public void TakeDamage(int damageAccepted, int pushForce)
    {
        healthSlider.value -= damageAccepted;
        rb.AddRelativeForce(Vector3.back * pushForce, ForceMode.Impulse);
        GameManager.instance.ShowDamage(damageAccepted.ToString());
    }
}
