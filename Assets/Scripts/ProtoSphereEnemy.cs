using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProtoSphereEnemy : MonoBehaviour
{
    GameObject player;
    public GameObject bulletPrefab;
    public Transform bulletSpawnpoint;

    public float shootInterval = 1f;
    float shootTimer;
    
    
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform.position);

        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootInterval;
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnpoint.position, transform.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.velocity = bullet.transform.forward * 10;
    }
}
