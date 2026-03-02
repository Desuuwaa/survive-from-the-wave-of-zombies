using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private GameObject nameBulletUI;
    private GameObject instanceShowDamage;
    private GameObject instanceBullet;
    private GameObject instanceAmmo;
    private int ammoNATO = 3;
    private int ammoWinchester = 10;
    private bool penentu;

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
        nameBulletUI = GameObject.FindGameObjectWithTag("NameBullet_UI");
        instanceShowDamage = GameObject.FindGameObjectWithTag("ShowDamage");
        instanceBullet = GameObject.FindGameObjectWithTag("GiveDamageBullet");
        instanceAmmo = GameObject.FindGameObjectWithTag("AMMO");
    }

    public void ChangeNameBulletUI(bool isBulletChanges = true, int minesAmmo = 0)
    {
        TextMeshProUGUI changeText = nameBulletUI.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI changeAmmo = instanceAmmo.GetComponent<TextMeshProUGUI>();
        Ubah_Ubah bulletDamage = instanceBullet.GetComponent<Ubah_Ubah>();
        if (isBulletChanges)
        {
            changeText.text = "Peluru: 7.62x51mm NATO";
            bulletDamage.giveDamageBullet = 40;
            ammoNATO += minesAmmo;
            bulletDamage.bullet = ammoNATO;
            bulletDamage.pushForce = 30;
            bulletDamage.waktu = 2f;
            bulletDamage.TembusMusuh = isBulletChanges;
        }
        else
        {
            changeText.text = "Peluru: .308 Winchester";
            bulletDamage.giveDamageBullet = 20;
            ammoWinchester += minesAmmo;
            bulletDamage.bullet = ammoWinchester;
            bulletDamage.pushForce = 10;
            bulletDamage.waktu = 0.6f;
            bulletDamage.TembusMusuh = isBulletChanges;
        }

        penentu = isBulletChanges;
        changeAmmo.text = "AMMO: " + bulletDamage.bullet.ToString();
    }

    public void ShowDamage(string damageAccepted)
    {
        TextMeshProUGUI showDamage = instanceShowDamage.GetComponent<TextMeshProUGUI>();

        showDamage.gameObject.SetActive(true);
        showDamage.text = damageAccepted + " HP";
        StartCoroutine(DisableText(1f));
    }

    private IEnumerator DisableText(float duration)
    {
        TextMeshProUGUI showDamage = instanceShowDamage.GetComponent<TextMeshProUGUI>();
        yield return new WaitForSeconds(duration);
        
        showDamage.gameObject.SetActive(false);
    }

    public void SetAmmo(int ammo)
    {
        ammoNATO += ammo;
        ammoWinchester += ammo;

        TextMeshProUGUI changeAmmo = instanceAmmo.GetComponent<TextMeshProUGUI>();
        Ubah_Ubah bulletDamage = instanceBullet.GetComponent<Ubah_Ubah>();

        if (penentu)
        {
            bulletDamage.bullet = ammoNATO;
            changeAmmo.text = "AMMO: " + ammoNATO.ToString();
        }
        else
        {
            bulletDamage.bullet = ammoWinchester;
            changeAmmo.text = "AMMO: " + ammoWinchester.ToString();
        }
    }
}
