using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public string menuSceneName = "MainMenu";
    private bool isPaused = false;

    public GameObject jukeboxPanel;
   
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {

            if (jukeboxPanel != null && jukeboxPanel.activeSelf)
            {
                jukeboxPanel.SetActive(false);
                return;
            }


            if (isPaused) Resume();
            else Pause();
        }
    }


    public void Pause()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;

    }

    public void Resume()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive((false));
        Time.timeScale = 1f;
    }

    public void Kurwabacktomenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene((menuSceneName));
    }







}
