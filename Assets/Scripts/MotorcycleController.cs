using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MotorcycleController : MonoBehaviour
{
    public Button BrakeButton;

    public WheelJoint2D FrontWheel;
    public WheelJoint2D RearWheel;
    public Rigidbody2D RigidBody;
    public float Acceleration;
    public float RotationPower;

    private JointMotor2D _motor;

    private void Awake()
    {
        _motor = RearWheel.motor;
        BrakeButton.onClick.AddListener(() => Brake(RearWheel));
    }

    private void Update()
    {
        if (PlayerInput.Horizontal != 0)
        {
            if(FrontWheel != null)
            {
                FrontWheel.useMotor = false;
            }

            if (RearWheel != null)
            {
                RearWheel.useMotor = true;
                float direction = PlayerInput.Horizontal;
                float speed = Acceleration * direction;
                speed = PlayerInput.InvertHorizontal ? speed  : -speed;
                _motor.motorSpeed = RearWheel.jointSpeed;
                _motor.motorSpeed += speed * Time.deltaTime;
                RearWheel.motor = _motor;
            }
        }

        if(PlayerInput.Vertical != 0)
        {           
            RigidBody.MoveRotation(RigidBody.rotation += PlayerInput.Vertical * RotationPower * Time.deltaTime);
        }
    }

    public void Brake(WheelJoint2D wheel)
    {        
        if(wheel == null)
        {
            return;
        }

        wheel.useMotor = true;        
        _motor.motorSpeed = 0;
        wheel.motor = _motor;
    }
}
