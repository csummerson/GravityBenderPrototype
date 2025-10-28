using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewtonianObject : MonoBehaviour
{
    [HideInInspector]
    public Rigidbody rb;

    public bool attractObjects, isStaticObject;

    public float staticMass = 100;
    
    public static List<NewtonianObject> newtonianObjects;

    public bool torn = false;

    public bool useGravityZones;

    public Collider[] gravZones;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null) {
            isStaticObject = true;
        } else {
            rb.useGravity = false;
        }

        if (attractObjects) {
            gameObject.tag = "Celestial";
        }
    }

    void OnEnable()
    {
        if (newtonianObjects == null) {
            newtonianObjects = new List<NewtonianObject>();
        }
        newtonianObjects.Add(this);        
    }

    void OnDisable()
    {
        newtonianObjects.Remove(this);       
    }

    void FixedUpdate() {
        if (!attractObjects) return;

        foreach (var target in newtonianObjects) {
            Vector3 displacement = transform.position - target.transform.position;

            if (target != this && displacement.magnitude >= 0.01f && !target.isStaticObject) {
                Vector3 direction = displacement.normalized;
                float distance = displacement.magnitude;

                if (useGravityZones && gravZones != null && gravZones.Length > 0)
                {
                    bool inZone = false;
                    foreach (var zone in gravZones)
                    {
                        if (zone.bounds.Contains(target.transform.position))
                        {
                            inZone = true;
                            break;
                        }
                    }
                    if (!inZone) continue;
                }

                float myMass = GetMass();
                float targetMass = target.GetMass();

                myMass = torn ? -myMass : myMass;
                targetMass = target.torn ? -targetMass : targetMass;

                float forceMagnitude = Constants.G * (myMass * targetMass) / MathF.Pow(distance, 2);
                Vector3 forceVector = forceMagnitude * direction;

                target.rb.AddForce(forceVector);
            }
        }
    }

    public float GetMass() {
        if (isStaticObject) {
            return staticMass;
        } else {
            return rb.mass;
        }
    }
}
