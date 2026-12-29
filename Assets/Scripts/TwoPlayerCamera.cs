using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TwoPlayerCamera : MonoBehaviour
{
    
    public Transform player1;
    public Transform player2;

    public Vector2 offset = new Vector2(0f, 1.5f);
    
    public float smoothTime = 0.2f;

    public float minX = -10f;
    public float maxX = 50f;
    public float maxY = 30f;
    public float minY = 0f;

    public float minZoom = 5f;        
    public float maxZoom = 12f;       
    public float zoomLimiter = 10f;   
    public float zoomSmoothTime = 0.25f;

    private Camera cam;
    private Vector3 velocity;
    private float zoomVelocity;

    void Start()
    { // Pobranie kamery
        cam = GetComponent<Camera>();
       
    }





    void LateUpdate()
    {
        if (player1 == null || player2 == null) return;

        MoveCamera();
        ZoomCamera();
    }

    void MoveCamera()
    {
        
        Vector3 centerPoint = (player1.position + player2.position) / 2f;
        Vector3 targetPosition = new Vector3(
            centerPoint.x + offset.x,
            centerPoint.y + offset.y,
            transform.position.z
        );


        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    void ZoomCamera()
    {
        if (!cam.orthographic) return;

        
        float distanceX = Mathf.Abs(player1.position.x - player2.position.x);
        float distanceY = Mathf.Abs(player1.position.y - player2.position.y);

        
        float greatestDistance = Mathf.Max(distanceX * 0.6f, distanceY);

        float targetZoom = Mathf.Lerp(minZoom, maxZoom, greatestDistance / zoomLimiter);
        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, targetZoom, ref zoomVelocity, zoomSmoothTime);
    }
}


