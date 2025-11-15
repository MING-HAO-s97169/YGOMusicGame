using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public TextMeshProUGUI start; //∂}©l¡‰
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("ShowHideStart", 0.5f, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {
            SceneManager.LoadScene(1);
        }
    }
    void ShowHideStart()
    {
        if (start.text == "")
        {
            start.text = "Press any key to continue";
        }
        else
        {
            start.text = "";
        }
    }
}
