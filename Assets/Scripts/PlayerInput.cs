using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public static float Horizontal;
    public static float Vertical;
    public static bool Brake;
    public static bool InvertHorizontal = true;
    public static bool InvertVertical = false;

    [SerializeField] private Joystick _joystick;

    private void Update()
    {
        Horizontal = Input.GetAxis("Horizontal");
        Vertical = Input.GetAxis("Vertical");
        Brake = Input.GetButton("Jump");
        
        if(_joystick != null)
        {
            Horizontal = _joystick.Horizontal;
            Vertical = _joystick.Vertical;
        }

        if(InvertHorizontal)
        {
            Horizontal *= -1;
        }

        if(InvertVertical)
        {
            Vertical *= -1;
        }
    }
}
