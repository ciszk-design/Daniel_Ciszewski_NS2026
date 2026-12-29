using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{

    public GameObject cam;
    public float parallaxEffect;
    private float startX, camStartX;

    void Start()
    {
        startX = transform.position.x;
        camStartX = cam.transform.position.x;
    }

    void LateUpdate()
    {
        float x = startX + (cam.transform.position.x - camStartX) * parallaxEffect;
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}


