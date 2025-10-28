using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class ZoneTrigger : MonoBehaviour
{
    [SerializeField] UnityEvent onTriggerEnter, onTriggerExit;


    void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player") { return; }

        onTriggerEnter.Invoke();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag != "Player") { return; }

        onTriggerExit.Invoke();
    }
}
