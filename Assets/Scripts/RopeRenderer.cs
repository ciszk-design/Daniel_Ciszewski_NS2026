using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RopeRenderer : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    //zwisanie liny
    public float maxRopeLength = 5f;
    public int segments = 20;
    public float sagAmount = 1.5f;
    internal float maxRopeLenght;
    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = segments;
    }

   
    void Update()
    {
        if (player1 == null || player2 == null) return;

        float currentDistance = Vector2.Distance(player1.position, player2.position);

        float slack = Mathf.Clamp01(1f - (currentDistance / maxRopeLength));
        float currentSag = slack * sagAmount;

        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);
            Vector3 point = Vector3.Lerp(player1.position, player2.position, t);

            // zwisanie liny 
            float curve = 4f*t* (1f - t); // krzywa paraboliczna
            point.y -= curve * currentSag;
            
            lineRenderer.SetPosition(i, point);
        }

    }
}
