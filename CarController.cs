using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{

    [SerializeField] private WheelCollider frontRightWheelCollider;
    [SerializeField] private WheelCollider frontLeftWheelCollider;
    [SerializeField] private WheelCollider backRightWheelCollider;
    [SerializeField] private WheelCollider backLeftWheelCollider;
    [SerializeField] private Transform frontRightWheelTransform;
    [SerializeField] private Transform frontLeftWheelTransform;
    [SerializeField] private Transform backRightWheelTransform;
    [SerializeField] private Transform backLeftWheelTransform;

    [SerializeField] UIManager uiManager;


    [SerializeField] private Transform carCentreOfMassTransform;
    [SerializeField] private float motorForce = 100f;
    [SerializeField] private float steeringAngle = 15f;
    [SerializeField] private float brakeForce = 1000f;

    private Rigidbody rigidbody;
    private float verticalInput;
    private float horizontalInput;
    private TouchInput touchInput;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        touchInput = FindObjectOfType<TouchInput>();
    }

    void Start()
    {      
        rigidbody.centerOfMass = carCentreOfMassTransform.localPosition;
    }

    public void SetUiManager(UIManager manager)
    {
        uiManager = manager;
    }
    
    void FixedUpdate()
    {
        MotorForce();
        UpdateWheels();
        GetInput();
        Steering();
        ApplyBrakes();
        PowerSteering();
    }

    void GetInput()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
        if (touchInput.accelerate == true)
        {
            verticalInput = 1;
        }
        if (touchInput.moveRight == true)
        {
            horizontalInput = 1;
        }
        if (touchInput.moveLeft == true)
        {
            horizontalInput = -1;
        }
    }

    void ApplyBrakes()
    {
        if (Input.GetKey(KeyCode.Space)|touchInput.brake == true)
        {
            frontRightWheelCollider.brakeTorque = brakeForce;
            frontLeftWheelCollider.brakeTorque = brakeForce;
            backLeftWheelCollider.brakeTorque = brakeForce;
            backRightWheelCollider.brakeTorque = brakeForce;
            rigidbody.drag = 1f;
        }
        else
        {
            frontRightWheelCollider.brakeTorque = 0f;
            frontLeftWheelCollider.brakeTorque = 0f;
            backLeftWheelCollider.brakeTorque = 0f;
            backRightWheelCollider.brakeTorque = 0f;
            rigidbody.drag = 0f;
        }
    }

    void MotorForce()
    {
        frontRightWheelCollider.motorTorque = motorForce * verticalInput; 
        frontLeftWheelCollider.motorTorque = motorForce * verticalInput;
    }

    void Steering()
    {
        frontRightWheelCollider.steerAngle = steeringAngle * horizontalInput;
        frontLeftWheelCollider.steerAngle = steeringAngle * horizontalInput;
    }

    void PowerSteering()
    {
        if (horizontalInput == 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, 0), Time.deltaTime);
        }
    }

    void UpdateWheels()
    {
        RotateWheel(frontRightWheelCollider, frontRightWheelTransform);
        RotateWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        RotateWheel(backRightWheelCollider, backRightWheelTransform); 
        RotateWheel(backLeftWheelCollider, backLeftWheelTransform);
    }

    void RotateWheel(WheelCollider wheelCollider, Transform transform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        transform.position = pos;
        transform.rotation = rot;
    }

    public float CarSpeed()
    {
        float speed = rigidbody.velocity.magnitude * 3.6f;
        return speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "TrafficVehicle")
        {
            StartCoroutine(GameOverDelay());
        }
    }

    IEnumerator GameOverDelay()
    {
        GetComponent<CarSound>().PlayHitSound();
        yield return new WaitForSeconds(1f);
        AudioManager.instance.StopLevel01Music();
        GetComponent<CarSound>().StopAllCarSounds();
        uiManager.GameOver();
    }

}
