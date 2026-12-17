using bullet.fx.pack;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtTarget : MonoBehaviour
{
    [SerializeField] GameObject point;

    private void LateUpdate()
    {
        if (point.GetComponent<Demo>().nearest != null)
        {
            transform.forward = point.GetComponent<Demo>().nearest.transform.position;
        }
        
    }
}
