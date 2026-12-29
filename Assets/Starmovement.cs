using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Starmovement : MonoBehaviour
{
    public float speed = 5f;
    public Transform StartPoint;
    public Transform EndPoint;

    private Vector3 fallbackEndPosition;
    private bool isCollected;

    public void Initialize(Transform startPoint, Transform endPoint)
    {
        StartPoint = startPoint;
        EndPoint = endPoint;
    }

    public bool TryCollect()
    {
        if (isCollected)
        {
            return false;
        }

        isCollected = true;
        return true;
    }

    void Start()
    {
        if (StartPoint == null)
        {
            GameObject startObj = GameObject.Find("Start");
            if (startObj != null)
            {
                StartPoint = startObj.transform;
            }
        }

        if (StartPoint != null)
        {
            transform.position = StartPoint.position;
        }

        if (EndPoint == null)
        {
            GameObject endObj = GameObject.Find("End");
            if (endObj != null)
            {
                EndPoint = endObj.transform;
            }
        }

        fallbackEndPosition = EndPoint != null
            ? EndPoint.position
            : transform.position + Vector3.down * 8.5f;
    }

    void Update()
    {
        if (isCollected)
        {
            return;
        }

        Vector3 targetPosition = EndPoint != null ? EndPoint.position : fallbackEndPosition;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= 0.001f)
        {
            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlayStarMiss();
            }

            Destroy(gameObject);
        }
    }
}
