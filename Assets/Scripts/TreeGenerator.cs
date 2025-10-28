using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeGenerator : MonoBehaviour
{
    public GameObject treePrefab;
    public int treeSpawns = 100;

    public float planetRadius;
    public float spawnHeight;
    
    public bool inverted;

    void Start()
    {
        GenerateTrees();
    }

    void GenerateTrees() {
        for (int i = 0; i < treeSpawns; i++) {
            Vector3 randomDirection = Random.onUnitSphere;
            Vector3 treePosition = randomDirection * planetRadius;

            treePosition += randomDirection * spawnHeight;

            GameObject tree = Instantiate(treePrefab, treePosition, Quaternion.identity);

            if (!inverted) { 
                tree.transform.up = randomDirection;
            } else {
                tree.transform.up = -randomDirection;
            }
            tree.transform.localScale = new Vector3(1, Random.Range(0.5f, 3f), 1);
            tree.transform.parent = transform;
        }
    }
}
