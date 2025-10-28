using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleDestroyer : MonoBehaviour
{
    ParticleSystem system;

    void Start()
    {
        system = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if (!system.isPlaying) {
            Destroy(gameObject);
        }
    }
}
