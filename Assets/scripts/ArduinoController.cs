using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO.Ports;
public class ArduinoController : MonoBehaviour
{
    private SerialPort sp = new SerialPort("COM3", 9600);
    //Parity parity = Parity.None; //®ÄÅç¦ì
    //private int dataBits = 8;
    //StopBits stopBits = StopBits.One;
    public static int CMD;
    public int ValueFromArduino = 0;

    // Start is called before the first frame update
    void Start()
    {
        sp.Open();
        sp.ReadTimeout = 1;
    }
    void FixedUpdate()
    {
        if (sp.IsOpen)
        {
            try
            {
                ReadCom();
                print(ValueFromArduino);
                Move();
            }
            catch (System.Exception)
            {

            }
        }
    }
    // Update is called once per frame
    void Move()
    {
        if (ValueFromArduino == 1)
        {
            CMD = 1;
        }

        if (ValueFromArduino == 2)
        {
            CMD = 2;
        }

        if (ValueFromArduino == 3)
        {
            CMD = 3;
        }

        if (ValueFromArduino == 4)
        {
            CMD = 4;
        }
    }

    void ReadCom()
    {
        ValueFromArduino = sp.ReadByte();
    }

    public void CloseCom()
    {
        sp.Close();
    }
}
