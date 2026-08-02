using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchInput : MonoBehaviour
{

    public bool accelerate;
    public bool brake;
    public bool moveLeft;
    public bool moveRight;

    public void AccelerateButtonDown()
    {
        accelerate = true;
    }

    public void AccelerateButtonUp()
    {
        accelerate = false;
    }

    public void BreakButtonDown()
    {
        brake = true;
    }

    public void BreakButtonUp()
    {
        brake= false;
    }

    public void MoveLeftButtonDown()
    {
        moveLeft = true;
    }

    public void MoveLeftButtonUp()
    {
        moveLeft = false;
    }

    public void MoveRightButtonDown()
    {
        moveRight = true;
    }

    public void MoveRightButtonUp()
    {
        moveRight = false;
    }


}

