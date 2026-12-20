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
            startY = trackHighest
                ? Mathf.Max(player1.position.y, player2.position.y)
                : Mathf.Min(player1.position.y, player2.position.y);
        }



    }
    void Update()
    {
        if (player1 == null || player2 == null || heightText == null) return;
        float currentY = trackHighest
            ? Mathf.Max(player1.position.y, player2.position.y)  //? to skrót na if
            : (player1.position.y + player2.position.y) / 2f;    //: to skrót na else

        int meters = Mathf.Max(0, Mathf.FloorToInt((currentY - startY) * heightScale));
        heightText.text = meters + "m";
    }
}
