using UnityEngine;

public class NPC_Shop : MonoBehaviour
{
    private Canvas _npcShopInventory;

    private void Start()
    {
        _npcShopInventory = GetComponent<Canvas>();
        _npcShopInventory.enabled = false;
    }
}
