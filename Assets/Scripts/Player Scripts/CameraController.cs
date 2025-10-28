using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform anchor;

    void LateUpdate()
    {
        transform.position = anchor.position;
        transform.rotation = anchor.rotation;
    }
}
