using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSelectorJukebox : MonoBehaviour
{
    public GameObject musicMenuPanel;
    public KeyCode openKey1 = KeyCode.F;
    public KeyCode openKey2 = KeyCode.Return;
    public GameObject outline;

    private int playerNear = 0;

    void Start()
    {
        if (musicMenuPanel != null)
            musicMenuPanel.SetActive(false);
        if (outline != null)
            outline.SetActive(false);
    }

    private bool IsPlayer(Collider2D other)
    {
        return other.CompareTag("Player")
            || (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (IsPlayer(other))
        {
            playerNear++;
            if (outline != null)
                outline.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other))
        {
            playerNear--;
            if (playerNear <= 0)
            {
                playerNear = 0;
                if (musicMenuPanel != null)
                    musicMenuPanel.SetActive(false);
                if (outline != null)
                    outline.SetActive(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerNear > 0)
        {
            if (Input.GetKeyDown(openKey1) || Input.GetKeyDown(openKey2))
            {
                if (musicMenuPanel != null)
                {
                    if (musicMenuPanel.activeSelf == true)
                    {
                        musicMenuPanel.SetActive(false);
                    }
                    else
                    {
                        musicMenuPanel.SetActive(true);
                    }
                }
            }
        }
    }

    public void SelectTrack(AudioClip track)
    {
        SoundManager.PlayCustomMusic(track);

        if (musicMenuPanel != null)
        {
            musicMenuPanel.SetActive(false);
        }
    }
}
