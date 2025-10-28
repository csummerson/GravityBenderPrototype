using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsBullet : MonoBehaviour
{
    private Vector3 previousPosition;

    public ParticleSystem impactEffect;

    public LayerMask ignoreMask;

    public float despawnTime = 30f;

    void Start()
    {
        previousPosition = transform.position;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Physics.IgnoreCollision(GetComponent<Collider>(), player.GetComponent<Collider>());
        StartCoroutine(Despawner());
    }

    void FixedUpdate()
    {
        RaycastHit hit;
        Vector3 direction = transform.position - previousPosition;

        if (Physics.Raycast(previousPosition, direction.normalized, out hit, Vector3.Distance(previousPosition, transform.position) + 0.5f, ~ignoreMask, QueryTriggerInteraction.Ignore))
        {
            Impact();
        }

        previousPosition = transform.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        Impact();
    }

    void Impact()
    {
        Instantiate(impactEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    IEnumerator Despawner()
    {
        yield return new WaitForSeconds(despawnTime);
        Impact();
    }
}
