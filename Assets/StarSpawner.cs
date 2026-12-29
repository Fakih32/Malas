using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject starprefab;
    public Transform spawnpoint;
    public Transform endPoint;
    public float spawnInterval = 1f;

    private Coroutine spawnCoroutine;

    void Start()
    {
        if (spawnpoint == null)
        {
            spawnpoint = transform;
        }

        if (endPoint == null)
        {
            GameObject endObj = GameObject.Find("End");
            if (endObj != null)
            {
                endPoint = endObj.transform;
            }
        }

        if (starprefab == null)
        {
            Debug.LogError("StarSpawner: starprefab is not assigned!", this);
            return;
        }

        spawnCoroutine = StartCoroutine(spawningstars());
    }

    IEnumerator spawningstars()
    {
        while (true)
        {
            SpawnStar();
            yield return new WaitForSeconds(Mathf.Max(0.05f, spawnInterval));
        }
    }

    private void SpawnStar()
    {
        Vector3 spawnPos = spawnpoint != null ? spawnpoint.position : transform.position;
        GameObject star = Instantiate(starprefab, spawnPos, Quaternion.identity);

        Starmovement movement = star.GetComponent<Starmovement>();
        if (movement != null)
        {
            movement.Initialize(spawnpoint, endPoint);
        }
    }
}
