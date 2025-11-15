using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateBeat : MonoBehaviour
{
    public SheetCreate sheetCreate; //樂譜
    public GameObject Sheet; //樂譜UI
    public float SheetPosition; //樂譜UI位置
    public float BeatPosition; //譜點位置
    // Start is called before the first frame update
    void Start()
    {
        sheetCreate = BeatScroller.sheetCreate;
    }

    // Update is called once per frame
    void Update()
    {
        SheetPosition = Sheet.GetComponent<RectTransform>().anchoredPosition.x - 150;
        if (Input.GetKeyDown(KeyCode.K))
        {
            BeatPosition = ((float)SheetPosition * -1f);
            sheetCreate.Note_Time.Add(BeatPosition); 
        }
    }
}
