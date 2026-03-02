using TMPro;
using UnityEngine;

public class NPCInteractable : MonoBehaviour
{
    private GameObject _gameobjectShowUI;



    private void Start()
    {
        _gameobjectShowUI = GameObject.FindGameObjectWithTag("TekanF");
    }

    public void panggilUI(bool isTrue)
    {
        NPC_UI _scriptNPCUI = _gameobjectShowUI.GetComponent<NPC_UI>();
        if (isTrue)
        {
            _scriptNPCUI.TampilkanUI();
        }
        else
        {
            _scriptNPCUI.SembunyikanUI();
        }
    }
}
