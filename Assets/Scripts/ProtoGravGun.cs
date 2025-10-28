using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProtoGravGun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform bulletSpawnpoint;
    public float defaultBulletSpeed = 40f;

    GameObject player;

    public bool aligned = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (GameManager.Instance.IsPaused) { return; }

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot() {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        GameObject bullet;
        Rigidbody rb;
        
        if (aligned) {
            Vector3 orbitalUp = player.transform.up;
            Vector3 projectedForward = Vector3.ProjectOnPlane(ray.direction, orbitalUp).normalized;
            if (projectedForward == Vector3.zero) {
                projectedForward = transform.forward;
            }
            Quaternion bulletRotation = Quaternion.LookRotation(projectedForward, orbitalUp);
            bullet = Instantiate(bulletPrefab, bulletSpawnpoint.position, bulletRotation);
            rb = bullet.GetComponent<Rigidbody>();
        } else {
            bullet = Instantiate(bulletPrefab, bulletSpawnpoint.position, transform.rotation);
            rb = bullet.GetComponent<Rigidbody>();
        }
        
        OrbitalObject playerOrbital = player.GetComponent<OrbitalObject>();
        if (playerOrbital != null) {
            bullet.GetComponent<OrbitalObject>().primaryBody = playerOrbital.primaryBody;
            GameObject primaryBody = playerOrbital.primaryBody;
            if (primaryBody != null) {
                float distance = Vector3.Distance(primaryBody.transform.position, bullet.transform.position);
                float primaryMass = primaryBody.GetComponent<NewtonianObject>().GetMass();

                float orbitalVelocity = Mathf.Sqrt(Constants.G * primaryMass / distance);

                defaultBulletSpeed = orbitalVelocity;
            }
        }

        rb.velocity = bullet.transform.forward * defaultBulletSpeed;
    }
}
