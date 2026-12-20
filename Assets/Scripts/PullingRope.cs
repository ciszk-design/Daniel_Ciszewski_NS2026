using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PullingRope : MonoBehaviour
{
    // Referencja do jointa i renderera liny
    public DistanceJoint2D ropeJoint;
    public RopeRenderer ropeRenderer;
    // długość liny
    public float maxRopeLenght = 4f;
    public float minRopeLenght = 1.2f;
    public float pullSpeed = 4f;
    //klawisze do wciągania
    public KeyCode player1PullKey = KeyCode.Q;
    public KeyCode player2PullKey = KeyCode.RightShift;

    private float currentLenght; // Aktualna długość liny


    void Start()
    {
        if (ropeJoint != null) // Sprawdzenie, czy joint został przypisany
        {
            currentLenght = maxRopeLenght;
            ropeJoint.distance = currentLenght;
        }
    }

    
    void Update()
    {
        if (ropeJoint == null) return; // Jeśli joint nie jest przypisany, nie wykonujemy dalszych operacji

        bool isPulling = Input.GetKey(player1PullKey) || Input.GetKey(player2PullKey);

        if (isPulling) // Jeśli wciągamy, lina się skraca

        {
            currentLenght -= pullSpeed * Time.deltaTime;
            currentLenght = Mathf.Max(currentLenght, minRopeLenght);
        }
        else // Jeśli nie wciągamy, lina powoli się wydłuża
        {
            currentLenght += pullSpeed * Time.deltaTime;
            currentLenght = Mathf.Min(currentLenght, maxRopeLenght);
        }

        ropeJoint.distance = currentLenght; // Ustawienie aktualnej długości liny w jointcie

        if (ropeRenderer != null) // Aktualizacja fizyki i wyglądu liny
        {
            ropeRenderer.maxRopeLenght = currentLenght; ;
        }
    }
}
