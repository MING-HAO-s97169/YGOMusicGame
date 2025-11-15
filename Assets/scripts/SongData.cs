using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SongData : MonoBehaviour
{
    public SheetCreate sheetCreate; //ÃÐ­±
    public AudioClip audioClip; //­µ¼Ö
    // Start is called before the first frame update
    public void Click()
    {
        BeatScroller.Music = audioClip;
        BeatScroller.sheetCreate = sheetCreate;
        SceneManager.LoadScene(3);
    }
}
