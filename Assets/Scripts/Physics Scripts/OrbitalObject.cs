using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


[RequireComponent(typeof(NewtonianObject))]
public class OrbitalObject : MonoBehaviour
{
    public GameObject primaryBody;

    public float rotationDamp = 0.3f;

    public bool inverted;

    public Vector3 targetUp = Vector3.up;

    private void FixedUpdate()
    {
        if (primaryBody != null)
        {
            RotateTowardPrimary();
        }
        else
        {
            AlignWithGround();
        }
    }

    void RotateTowardPrimary()
    {
        Vector3 targetDirection;

        NewtonianObject inversionCheck = primaryBody.GetComponent<NewtonianObject>();
        if (inversionCheck != null && inversionCheck.torn)
        {
            targetDirection = (primaryBody.transform.position - transform.position).normalized;
        }
        else
        {
            targetDirection = (transform.position - primaryBody.transform.position).normalized;
        }

        Quaternion target = Quaternion.FromToRotation(transform.up, targetDirection) * transform.rotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, rotationDamp);
    }

    void AlignWithGround()
    {
        Vector3 currentUp = transform.up;
        
        float dot = Vector3.Dot(currentUp, targetUp);
        
        Quaternion delta;
        if (dot < -0.999f)
        {
            delta = Quaternion.AngleAxis(180f, transform.forward);
        }
        else
        {
            delta = Quaternion.FromToRotation(currentUp, targetUp);
        }

        Quaternion toGround = delta * transform.rotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, toGround, rotationDamp);
    }

    void ChangeAlignment(Vector3 newUp)
    {
        targetUp = newUp;
    }
}
