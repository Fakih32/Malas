using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayaControl : MonoBehaviour
{
    public GameObject Player;
    public static PlayaControl instance;
    public float speed = 5f;
     public BoxCollider2D boxCollider;
    
    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
    }
    private void OnTriggerEnter2D(Collider2D other) {
        Debug.Log("Collision Detected with: " + other.gameObject.name); 
        if (other.gameObject.CompareTag("Star"))
        {
            Scores.instance.score += 1;
            Destroy(other.gameObject);
        }
    }
void input_movement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
       

        Vector3 movement = new Vector3(horizontalInput, 0f, 0f) * speed * Time.deltaTime;
        Player.transform.Translate(movement);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        input_movement();
        
    }
}
