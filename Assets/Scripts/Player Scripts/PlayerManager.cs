using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum MovementMode { Planar, Spherical, Concave }

public class PlayerManager : MonoBehaviour
{
    NewtonianObject newtonianObject;
    OrbitalObject orbitalObject;
    PlayerController playerController;
    Rigidbody rb;

    
    public MovementMode currentMovementMode = MovementMode.Planar;

    Vector3[] directions;

    public float maxSurfaceDistance = 10f;
    public float maxSurfaceAngle = 15f;

    public GameObject[] gravitySurfaces = new GameObject[4];

    public bool useGravity = true;

    void Start()
    {
        newtonianObject = GetComponent<NewtonianObject>();
        orbitalObject = GetComponent<OrbitalObject>();
        playerController = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    public void SetOrbitalBody(GameObject body)
    {
        orbitalObject.primaryBody = body;
        newtonianObject.enabled = true;
        currentMovementMode = MovementMode.Spherical;
        useGravity = false;
    }

    public void RemoveOrbitalBody()
    {
        orbitalObject.primaryBody = null;
        newtonianObject.enabled = false;
        currentMovementMode = MovementMode.Planar;
        useGravity = true;
    }

    void FixedUpdate()
    {
        if (useGravity)
        {
            rb.AddForce(transform.up * -9.81f, ForceMode.Acceleration);
        }
    }

    public void SetGravitySurface(int i)
    {
        LayerMask gravityLayer = LayerMask.GetMask("Gravity Surface");
        //Collider col = gravitySurfaces[i].GetComponent<Collider>();
        RaycastHit hit;

        Physics.Raycast(transform.position, directions[i], out hit, Mathf.Infinity, gravityLayer);

        //rb.velocity = Vector3.zero;

        orbitalObject.targetUp = hit.normal;
    }

    public void Update()
    {
        GameManager.Instance.playerMovementMode = currentMovementMode;
        if (currentMovementMode == MovementMode.Planar)
        {
            orbitalObject.rotationDamp = 0.1f;
        }
        else if (playerController.grounded)
        {
            orbitalObject.rotationDamp = 0.2f;
        }
        else
        {
            orbitalObject.rotationDamp = 0.2f;
        }

        LayerMask gravityLayer = LayerMask.GetMask("Gravity Surface");

        directions = new Vector3[] {
            transform.up,
            transform.right,
            -transform.up,
            -transform.right
        };

        Color[] debugColors = new Color[] { Color.green, Color.red, Color.blue, Color.yellow };

        for (int i = 0; i < directions.Length; i++)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, directions[i], out hit, maxSurfaceDistance, gravityLayer) && Vector3.Angle(-directions[i], hit.normal) <= maxSurfaceAngle)
            {
                gravitySurfaces[i] = hit.collider.gameObject;
            }
            else
            {
                gravitySurfaces[i] = null;
            }

            Debug.DrawRay(transform.position, directions[i] * maxSurfaceDistance, debugColors[i]);
        }
    }
}
