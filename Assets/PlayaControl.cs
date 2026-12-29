using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayaControl : MonoBehaviour
{
    public GameObject Player;
    public static PlayaControl instance;
    public float speed = 5f;
    public BoxCollider2D boxCollider;

    void Awake()
    {
        instance = this;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Star"))
        {
            return;
        }

        Starmovement star = other.GetComponent<Starmovement>();
        if (star != null && !star.TryCollect())
        {
            return;
        }

        Debug.Log("Collision Detected with: " + other.gameObject.name);

        if (Scores.instance != null)
        {
            Scores.instance.AddScore(1);
        }

        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayStarCatch();
        }

        Destroy(other.gameObject);
    }

    void input_movement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector3 movement = new Vector3(horizontalInput, 0f, 0f) * speed * Time.deltaTime;
        GameObject target = Player != null ? Player : gameObject;
        target.transform.Translate(movement);
    }

    void Start()
    {
    }

    void Update()
    {
        input_movement();
    }
}
