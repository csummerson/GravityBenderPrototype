using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProtoGunController : MonoBehaviour
{
    ProtoPlaneGun planeGun;
    ProtoGravGun gravGun;
    ProtoTornGun tornGun;

    public Material[] gunMats;
    public GameObject indicator;


    void Start()
    {
        planeGun = GetComponent<ProtoPlaneGun>();
        gravGun = GetComponent<ProtoGravGun>();
        tornGun = GetComponent<ProtoTornGun>();
        planeGun.enabled = true;
        gravGun.enabled = false;
        tornGun.enabled = false;

        indicator.GetComponent<MeshRenderer>().material = gunMats[0];
    }

    void Update()
    {
        if (GameManager.Instance.IsPaused) { return; }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            planeGun.enabled = true;
            gravGun.enabled = false;
            tornGun.enabled = false;
            indicator.GetComponent<MeshRenderer>().material = gunMats[0];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            planeGun.enabled = false;
            gravGun.enabled = true;
            tornGun.enabled = false;
            indicator.GetComponent<MeshRenderer>().material = gunMats[1];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            planeGun.enabled = false;
            gravGun.enabled = false;
            tornGun.enabled = true;
            indicator.GetComponent<MeshRenderer>().material = gunMats[2];
        }
    }
}
