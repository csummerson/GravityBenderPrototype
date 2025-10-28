using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    /*
    Some notes for myself when I ineveitably return to this for 0xDEC.
    I've found that using Forcemode.Acceleration and Forcemode.Impulse is vastly superior to most other alternative methods. 
    You don't have to worry about the mass on your player's rigidbody, and movement remains static for all possible masses.
    Good countermovement is critical for making motion feel tight on everything. I'll try and move the values I've most liked into the default code.
    Camera should never be directly attached to the player, simply rotate and anchor for it instead. (Otherwise you get jitter)
    In an effort to allow the player to jump higher than a human but without feeling floaty like it actually would on earth, give it extra gravity.
    Keep inputs in Update to prevent delay that comes from FixedUpdate.

    I am still looking for a solution for jumpForce and extraGravity that accounts for the planetary body, though this will likely just require certain adjustments
    that you find while working on gameplay. Some places can feel floaty like the moon, while others may be like OW's Giant's Deep where jumping is hard.
    
    Everything needs testing and balancing to make it FEEL good.

    Creating an unconventional movement system is going to have strange issues associated with it.
    */
    
    float camX, camY;
    float x, y;
    [HideInInspector] public bool jumping, grounded, jumped;

    [Header("Movement Settings")]
    public float movementForce = 1000;
    public float jumpForce = 7;
    public float extraGravity = 50;
    public float counterMovement = 700f;
    public float maxSpeed = 20f;

    [Header("Camera Settings")]
    public float mouseSensitivity = 2;
    public Transform cameraAnchor;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }


    void Update()
    {
        if (GameManager.Instance.IsPaused) { return; }

        MyInput();
        Look();
        Jump();
    }

    void MyInput() {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        jumping = Input.GetButton("Jump");
    }

    void Look() {
        camX -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        camX = Mathf.Clamp(camX, -90f, 90f);
        camY = Input.GetAxis("Mouse X") * mouseSensitivity;

        cameraAnchor.transform.localRotation = Quaternion.Euler(camX, 0, 0);

        Quaternion rotationChange = Quaternion.AngleAxis(camY, transform.up);
        Quaternion newRotation = rotationChange * rb.rotation;
        rb.MoveRotation(newRotation);
    }

    void Jump() {
        if (grounded && jumping && !jumped) {
            rb.AddForce(transform.up * jumpForce, ForceMode.VelocityChange);
            StartCoroutine(ResetJump());
        }
    }

    void FixedUpdate()
    {
        HandleMovement();
        CounterMovement();
    }

    void HandleMovement() {
        rb.AddRelativeForce(Vector3.down * extraGravity * Time.fixedDeltaTime, ForceMode.Acceleration);

        Vector3 localVelocity = transform.InverseTransformDirection(rb.velocity);
        float xMag = localVelocity.x;
        float zMag = localVelocity.z;

        if (x > 0 && xMag > maxSpeed) x = 0;
        if (x < 0 && xMag < -maxSpeed) x = 0;
        if (y > 0 && zMag > maxSpeed) y = 0;
        if (y < 0 && zMag < -maxSpeed) y = 0;

        Vector3 movementDir = new Vector3(x, 0f, y).normalized;
        Vector3 inputForce = movementDir * movementForce * Time.fixedDeltaTime;

        if (!grounded) {
            inputForce *= 0.5f;
        }

        rb.AddRelativeForce(inputForce, ForceMode.Acceleration);
    }

    void CounterMovement() {
        // repurposes Danidev's fps controller in the context of planetary motion
        Vector2 velRelative = FindRelativeToLook();
        
        float xMag = velRelative.x;
        float yMag = velRelative.y;

        if (!grounded || jumping) {
            return;
        }

        if ((Mathf.Abs(xMag) > 0.01f && Mathf.Abs(x) < 0.05f) || (xMag < -0.01f && x > 0) || (xMag > 0.01f && x < 0)) {
            rb.AddForce(-transform.right * xMag * counterMovement * Time.fixedDeltaTime, ForceMode.Acceleration);
        }

        if ((Mathf.Abs(yMag) > 0.01f && Mathf.Abs(y) < 0.05f) || (yMag < -0.01f && y > 0) || (yMag > 0.01f && y < 0)) {
            rb.AddForce(-transform.forward * yMag * counterMovement * Time.fixedDeltaTime, ForceMode.Acceleration);
        }
    }

    Vector2 FindRelativeToLook() {
        Vector3 localNormal = transform.up;

        Vector3 localForward = Vector3.ProjectOnPlane(transform.forward, localNormal).normalized;

        Vector3 localRight = Vector3.Cross(localNormal, localForward);

        float forwardVel = Vector3.Dot(rb.velocity, localForward);
        float rightVel = Vector3.Dot(rb.velocity, localRight);

        return new Vector2(rightVel, forwardVel);
    }

    void OnCollisionStay(Collision collision)
    {
        grounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        grounded = false;
    }

    IEnumerator ResetJump() {
        jumped = true;
        yield return new WaitForSeconds(0.5f);
        jumped = false;
    }
}