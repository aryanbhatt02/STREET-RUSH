using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vehicle : MonoBehaviour
{

    [SerializeField] float speed = 5f;

    void Start()
    {
        
    }

    
    void FixedUpdate()
    {
        transform.Translate(0f, 0f, speed * Time.deltaTime);
    }
}
