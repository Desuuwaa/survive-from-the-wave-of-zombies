using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager _manager;
    private GameObject _gameobjectNPCShopInventory;
    private GameObject _gameobjectPlayer;
    private ChangeBullet _scriptChangeBullet;
    private bool canPressF;





    private void Awake()
    {
        if (_manager == null)
        {
            _manager = this;
        }
        else
        {
            Destroy(gameObject);
        }

        _scriptChangeBullet = new ChangeBullet();
    }





    private void Start()
    {
        _gameobjectNPCShopInventory = GameObject.FindGameObjectWithTag("ShopInventory");
        _gameobjectPlayer = GameObject.FindGameObjectWithTag("Player");

        Cursor.lockState = CursorLockMode.Locked;
    }





    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }

        if ((Input.GetKeyDown(KeyCode.F)) && canPressF)
        {
            _gameobjectNPCShopInventory.GetComponent<Canvas>().enabled = true;
            Cursor.lockState = CursorLockMode.None;
            
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            _gameobjectPlayer.GetComponent<BodyMovement>().Jump();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            _scriptChangeBullet.ToggleBullet();
        }
    }



    public void PressF(bool canPressF)
    {
        this.canPressF = canPressF;
    }

    public ChangeBullet Getbrain() => _scriptChangeBullet;
}
