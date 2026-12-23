using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSelectorJukebox : MonoBehaviour
{


    public GameObject musicMenuPanel;
    public KeyCode openKey = KeyCode.F;



    
    
    void Start()
    {
        if (musicMenuPanel != null)
            musicMenuPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(openKey))
        {
            if (musicMenuPanel != null)
            {
                musicMenuPanel.SetActive(!musicMenuPanel.activeSelf);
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
