using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Looser : MonoBehaviour
{
    public GameObject LooserUI;
    public bool freezeGame = true;

    private bool isDead = false;





    void OnTriggerEnter2D(Collider2D other)

    {
        if (isDead) return;

        if (other.gameObject.name == "Player1" || other.gameObject.name == "Player2")
        {
            isDead = true;
            if (LooserUI != null)
            {
                LooserUI.SetActive(true);
            }
            if (freezeGame)
            {
                Time.timeScale = 0f;
            }
        }

    }
}
