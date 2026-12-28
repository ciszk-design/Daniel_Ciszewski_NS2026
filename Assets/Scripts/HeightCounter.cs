using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HeightCounter : MonoBehaviour
{


    public Transform player1;
    public Transform player2;
    public TextMeshProUGUI heightText;

    // Wartość początkowa wysokości
    public float heightScale = 1f;
    public bool trackHighest = true;
    public float startY = 0f;






    void Start()
    {
        if (player1 != null && player2 != null)
        {
            if (trackHighest)
            {
                startY = Mathf.Max(player1.position.y, player2.position.y);
            }
            else
            {
                startY = (player1.position.y + player2.position.y) / 2f;
            }
        }



    }

    void Update()
    {
        if (player1 == null || player2 == null || heightText == null) return;
        float currentY;

        if (trackHighest)
        {
            currentY = Mathf.Max(player1.position.y, player2.position.y);
        }
        else
        {
            currentY = (player1.position.y + player2.position.y) / 2f;
        }

        int meters = Mathf.Max(0, Mathf.FloorToInt((currentY - startY) * heightScale));
            heightText.text = meters + "m";
        
    }
}
