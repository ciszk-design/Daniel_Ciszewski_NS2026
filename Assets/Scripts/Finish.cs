using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Finish : MonoBehaviour
{

    public GameObject WinUI;
    public bool freezeGame = true;

    private bool won = false;




    void OnTriggerEnter2D(Collider2D other)

    {
        if (won) return;

        if (other.gameObject.name == "Player1" || other.gameObject.name == "Player2")
        {
            won = true;
            if (WinUI != null)
            {
                WinUI.SetActive(true);
            }
            if (freezeGame)
            {
                Time.timeScale = 0f;
            }
        }

    }

    
}
