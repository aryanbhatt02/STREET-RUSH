using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level01Music : MonoBehaviour
{
    
    void Start()
    {
        AudioManager.instance.PlayLevel01Music();
        AudioManager.instance.Level01RainingMusic();
    }

    
}
