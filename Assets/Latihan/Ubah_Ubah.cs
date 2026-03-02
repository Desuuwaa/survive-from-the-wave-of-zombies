using System.Collections;
using UnityEngine;

public class Ubah_Ubah : MonoBehaviour
{
    [SerializeField] private AudioSource speakerSenjata;
    [SerializeField] private AudioClip suaraTembakan;
    public int giveDamageBullet { get; set; } = 0;
    public int bullet = 0;
    public bool canShot;
    public int pushForce;
    private bool wait = true;
    public float waktu = 0f;
    public bool TembusMusuh;
    private IDamageable enemy;
    private NPCInteractable _scriptNPCShopNow;


    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && wait)
        {
            RaycastHit hit;
            bool isHittingEnemy = Physics.Raycast(transform.position, transform.forward, out hit, 100f, LayerMask.GetMask("Enemies"));
            RaycastHit[] tembusBanyakMusuh = Physics.RaycastAll(transform.position, transform.forward, 100f, LayerMask.GetMask("Enemies"));

            if (isHittingEnemy)
            {
                //IDamageable enemy = hit.collider.GetComponent<IDamageable>();

                if (TembusMusuh)
                {
                    foreach (RaycastHit musuh in tembusBanyakMusuh)
                    {
                        enemy = musuh.collider.GetComponent<IDamageable>();

                        if (enemy != null)
                        {
                            if (bullet > 0)
                            {
                                enemy.TakeDamage(giveDamageBullet, pushForce);
                                speakerSenjata.PlayOneShot(suaraTembakan, 1.0f);
                                wait = false;
                                StartCoroutine(Sabar(waktu));
                            }
                        }
                    }
                    
                    if (bullet > 0)
                    {
                        GameManager.instance.ChangeNameBulletUI(canShot, -1);
                    }
                }
                else
                {
                    enemy = hit.collider.GetComponent<IDamageable>();

                    if (enemy != null)
                    {
                        if (bullet > 0)
                        {
                            enemy.TakeDamage(giveDamageBullet, pushForce);
                            GameManager.instance.ChangeNameBulletUI(canShot, -1);
                            speakerSenjata.PlayOneShot(suaraTembakan, 1.0f);
                            wait = false;
                            StartCoroutine(Sabar(waktu));
                        }
                    }
                }


                
            }
        }



        RaycastHit hitInfo;
        bool isTrue = Physics.Raycast(transform.position, transform.forward, out hitInfo, 5f, LayerMask.GetMask("NPCShop"));
        if (isTrue)
        {
            NPCInteractable _scriptNPCShop = hitInfo.collider.GetComponent<NPCInteractable>();
            _scriptNPCShopNow = _scriptNPCShop;
            _scriptNPCShop.panggilUI(isTrue);

        }
        else
        {
            if (_scriptNPCShopNow != null)
            {
                _scriptNPCShopNow.panggilUI(isTrue);
                _scriptNPCShopNow = null;
            }
        }
    }

    private IEnumerator Sabar(float durasi)
    {
        yield return new WaitForSeconds(durasi);
        wait = true;
    }
}