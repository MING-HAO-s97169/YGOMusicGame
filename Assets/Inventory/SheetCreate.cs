using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CreateAssetMenu(fileName = "Song_File",menuName = "AllSongs",order = 1)]
public class SheetCreate : ScriptableObject
{
    public string Song_name; //歌名

    public int Song_Time; //歌曲長度

    public float BPM; //BPM
    public List<float> Note_Time; //譜點
}
