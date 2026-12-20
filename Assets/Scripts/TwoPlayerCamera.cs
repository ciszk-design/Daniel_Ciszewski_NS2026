using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TwoPlayerCamera : MonoBehaviour
{
    
    public Transform player1;
    public Transform player2;

    public float fixedZoom = 8f;       
    public float fixedX = 0f;          
    public float offsetY = 1.5f;       
    public float smoothTime = 0.2f;    

    
    public float minY = 0f;            

    private Camera cam;
    private float velocityY;

    void Start()
    { // Pobranie komponentu kamery
        cam = GetComponent<Camera>();
        if (cam.orthographic)
        {
            cam.orthographicSize = fixedZoom;
        }
    }


    void FixedUpdate()
    { // Sprawdzenie, czy gracze istnieją
        if (player1 == null || player2 == null) return;
        // Obliczenie średniej pozycji Y graczy
        float averageY = (player1.position.y + player2.position.y) / 2f;
        float targerY = averageY + offsetY;
         // Blokada 
        if (targerY < minY)
        {
            targerY = minY;
        }
        // Płynny ruch kamery
        float newY = Mathf.SmoothDamp(transform.position.y, targerY, ref velocityY, smoothTime);

        transform.position = new Vector3(fixedX, newY, transform.position.z);
    }
}

