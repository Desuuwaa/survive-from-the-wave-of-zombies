using TMPro;
using UnityEngine;

public class NPC_UI : MonoBehaviour
{
    private TextMeshProUGUI _sembunyikanUI;
    private GameObject _gameobjectPlayerInputManager;



    private void Start()
    {
        _sembunyikanUI = GetComponent<TextMeshProUGUI>();
        _sembunyikanUI.enabled = false;

        _gameobjectPlayerInputManager = GameObject.FindGameObjectWithTag("PlayerInputManager");
    }

    public void TampilkanUI()
    {
        _sembunyikanUI.enabled = true;
        _gameobjectPlayerInputManager.GetComponent<PlayerInputManager>().PressF(true);
    }

    public void SembunyikanUI()
    {
        _sembunyikanUI.enabled = false;
        _gameobjectPlayerInputManager.GetComponent<PlayerInputManager>().PressF(false);
    }
}
