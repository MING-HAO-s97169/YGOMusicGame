using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BeatObject : MonoBehaviour
{
    private Sprite Imagesprite;
    private int RandomKey;
    public bool CanBePressed;
    public Sprite[] image;
    public KeyCode[] key;
    public KeyCode KeyPress;
    private int[] CMD = new int[] { 1, 2, 3, 4 };
    // Start is called before the first frame update
    void Start()
    {
        RandomKey = Random.Range(0, 4);
        CanBePressed = false;
        KeyPress = key[RandomKey];
        Imagesprite = image[RandomKey];
        GetComponent<Image>().sprite = Imagesprite;
    }

    // Update is called once per frame
    void Update()
    {
        if (CanBePressed && ((Input.GetKeyDown(KeyPress) || CMD[RandomKey] == ArduinoController.CMD)))
        {
           BeatScroller.Score++;
           Destroy(this.gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Button"))
        {
            CanBePressed = true;
        }
        if (collision.CompareTag("Miss"))
        {
            BeatScroller.MissScore++;
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Button"))
        {
            CanBePressed = false;
        }
    }
}
