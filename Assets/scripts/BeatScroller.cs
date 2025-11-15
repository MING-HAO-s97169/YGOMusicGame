using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BeatScroller : MonoBehaviour
{
    public static int Score; //分數
    public static int MissScore; //失分
    public GameObject ScoreText; //最終分數文字
    public GameObject Beat; //打擊點Prefab
    public static SheetCreate sheetCreate; //樂譜
    public static AudioClip Music; //音樂檔
    private AudioSource audioSource; //音樂撥放器
    private bool TempoStarted; //開始撥放
    private RectTransform rectTransform;
    // Start is called before the first frame update
    void Start()
    {
        Score = 0;
        MissScore = 0;
        ScoreText.SetActive(false);
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = Music;
        rectTransform = GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(sheetCreate.Song_Time, 150);
        for (int i = 0; i < sheetCreate.Note_Time.Count; ++i)
        {
            Instantiate(Beat,this.transform);
            transform.GetChild(i).gameObject.transform.localPosition = new Vector2(sheetCreate.Note_Time[i], 0);
        }
        /*for (int j = 0; j < sheetCreate.Note_Time.Count; ++j)
        {
            this.transform.GetChild(j).gameObject.transform.localPosition = new Vector2(sheetCreate.Note_Time[j], 0);
        }*/
        Invoke(nameof(PlayMusic), 2f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(1);
        }
        if (Score + MissScore >= sheetCreate.Note_Time.Count)
        {
            ScoreText.SetActive(true);
            ScoreText.GetComponent<TextMeshProUGUI>().text = "Score:" + Score + "/" + sheetCreate.Note_Time.Count;
        }
        else
        { 
            transform.position -= new Vector3((sheetCreate.BPM/60) * Time.deltaTime, 0f, 0);
        }           
    }
    void PlayMusic()
    {
        audioSource.Play();
    }
}
