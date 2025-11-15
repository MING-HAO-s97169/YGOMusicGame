/*#include <Servo.h>
#define XPIN A4
#define YPIN A5
int x_value = 127;
int y_value = 127;
void setup()
{
    // put your setup code here, to run once:
    pinMode(XPIN, INPUT);
    pinMode(YPIN, INPUT);
    Serial.begin(9600);
}
void loop()
{
    // put your main code here, to run repeatedly:
    int tmp_x_value = map(analogRead(XPIN), 0, 1023, 0, 255);
    int tmp_y_value = map(analogRead(YPIN), 0, 1023, 0, 255);
    if (tmp_x_value >= 220 && (tmp_y_value <= 220 || tmp_y_value >= 35))
    {        
        Serial.print(4);
        Serial.flush();
    }
    else if (tmp_x_value <= 35 && (tmp_y_value <= 220 || tmp_y_value >= 35))
    {        
        Serial.print(2);
        Serial.flush();
    }
    else if ((tmp_x_value <= 220 || tmp_x_value >= 35) && tmp_y_value >= 220)
    {        
        Serial.print(1);
        Serial.flush();
    }
    else if ((tmp_x_value <= 220 || tmp_x_value >= 35) && tmp_y_value <= 35)
    {        
        Serial.print(3);
        Serial.flush();
    }
}*/
