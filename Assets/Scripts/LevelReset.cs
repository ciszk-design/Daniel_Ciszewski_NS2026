using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelReset : MonoBehaviour
{
 
    public KeyCode resetKey = KeyCode.R;
    public float holdTime = 2f;   //Ile trzeba sekundn trzymać do resetu poziomu

    private float holdTimer = 0f; //
  
        void Update() 
    {
        if (Input.GetKey(resetKey)) //Jeżeli trzymamy przycisk to timer się zwiększa
        {
            holdTimer += Time.unscaledDeltaTime;
            if (holdTimer >= holdTime)
            {
                RestartLevel();
            }
        }
        else //Jeżeli nie trzymamy przycisku to timer resetuje się
        {
            holdTimer = 0f; 
        }

    }
    void RestartLevel()
    {   // Funkcja restartująca poziom
        Scene CurrentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(CurrentScene.name);
        Time.timeScale = 1f;
    }
}

