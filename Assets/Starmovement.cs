using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Starmovement : MonoBehaviour
{
    public float speed = 5f;
    public Transform StartPoint;
    public Transform EndPoint;
    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.transform.position = StartPoint.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.position = Vector3.MoveTowards(this.gameObject.transform.position, EndPoint.position, speed * Time.deltaTime);
        if (this.gameObject.transform.position == EndPoint.position)
        {
            Destroy(this.gameObject);
        }
        
    }
}
