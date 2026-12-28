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
    public float pullSpeed = 2f;
    public float releaseSpeed = 4f;

    //klawisze do wciągania
    public KeyCode player1PullKey = KeyCode.Q;
    public KeyCode player2PullKey = KeyCode.RightShift;
    public Rigidbody2D player1Rb;
    public Rigidbody2D player2Rb;

    
    public PlayerMovement p1Movement;
    public PlayerMovement p2Movement;

    private bool p1Pulling;
    private bool p2Pulling;
    private float currentLenght; // Aktualna długość liny

    


    void Start()
    {
        if (ropeJoint != null) // Sprawdzenie, czy joint został przypisany
        {
            currentLenght = maxRopeLenght;
            ropeJoint.distance = currentLenght;
        }
        if (player1Rb != null) p1Movement = player1Rb.GetComponent<PlayerMovement>();
        if ( player2Rb != null) p2Movement = player2Rb.GetComponent<PlayerMovement>();
        
                       
                
    }

    
    void Update()
    {
        if (ropeJoint == null) return; // Jeśli joint nie jest przypisany, nie wykonujemy dalszych operacji

                
        bool p1CanPull = p1Movement != null && p1Movement.isGrounded;
        bool p2CanPull = p2Movement != null && p2Movement.isGrounded;


        bool newP1Pull = Input.GetKey(player1PullKey) && p1CanPull;
        bool newP2Pull = Input.GetKey(player2PullKey) && p2CanPull;

        if (p1Movement != null) p1Movement.isPullingRope = newP1Pull;
        if (p2Movement != null) p2Movement.isPullingRope = newP2Pull;

        if (player1Rb != null) 
        {
            if (newP1Pull && !p1Pulling)  // Jeśli gracz 1 zaczyna wciągać linę
            {
                player1Rb.velocity = Vector2.zero;
                player1Rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
            else if (!newP1Pull && p1Pulling && !p1Movement.isAnchored) // Jeśli gracz 1 przestaje wciągać linę i nie kuca
            {
                player1Rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }

        if (player2Rb != null) 
        {
            if (newP2Pull && !p2Pulling) // Jeśli gracz 2 zaczyna wciągać linę
            {
                player2Rb.velocity = Vector2.zero;
                player2Rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
            else if (!newP2Pull && p2Pulling && !p2Movement.isAnchored) // Jeśli gracz 2 przestaje wciągać linę i nie bedzie kucał
            {
                player2Rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }
            p1Pulling = newP1Pull;
            p2Pulling = newP2Pull;
            bool isPulling = p1Pulling || p2Pulling; // Sprawdzenie, czy którykolwiek gracz wciąga linę


            if (isPulling) // Jeśli wciągamy, lina się skraca

        {
            float dist = Vector2.Distance(player1Rb.position, player2Rb.position);
            currentLenght = Mathf.Max(currentLenght - pullSpeed * Time.deltaTime, minRopeLenght, dist - 0.25f);

            if (p1Pulling && player2Rb.position.y < player1Rb.position.y - 0.05f && dist >= currentLenght - 0.3f)
                player2Rb.velocity = new Vector2(player2Rb.velocity.x, pullSpeed + 2f);

            if (p2Pulling && player1Rb.position.y < player2Rb.position.y - 0.05f && dist >= currentLenght - 0.3f)
                player1Rb.velocity = new Vector2(player1Rb.velocity.x, pullSpeed + 2f);
        }
        else // Jeśli nie wciągamy, lina powoli się wydłuża
        {
            currentLenght += releaseSpeed * Time.deltaTime;
            currentLenght = Mathf.Min(currentLenght, maxRopeLenght);
        }

        ropeJoint.distance = currentLenght; // Ustawienie aktualnej długości liny w jointcie

        if (ropeRenderer != null) // Aktualizacja fizyki i wyglądu liny
        {
            ropeRenderer.maxRopeLenght = currentLenght;
        }
    }
}
