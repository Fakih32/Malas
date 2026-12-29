using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject starprefab;
    public Transform spawnpoint;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    IEnumerator spawningstars()
    {
        while (true)
        {
            Instantiate(starprefab, spawnpoint.position, Quaternion.identity);
            yield return new WaitForSeconds(1.5f);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        StartCoroutine(spawningstars());
        
    }
}
