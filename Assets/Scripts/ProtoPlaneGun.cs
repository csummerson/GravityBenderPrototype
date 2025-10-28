using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProtoPlaneGun : MonoBehaviour
{
    public ParticleSystem impactEffect;
    public float forceStrength;
    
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
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) {
            Debug.Log("Hit + " + hit.collider.name);
            Instantiate(impactEffect, hit.point, Quaternion.identity);

            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null) {
                Vector3 forceDir = (hit.point - ray.origin).normalized;
                rb.AddForce(forceDir * forceStrength, ForceMode.Impulse);
            }
        }
    }
}
