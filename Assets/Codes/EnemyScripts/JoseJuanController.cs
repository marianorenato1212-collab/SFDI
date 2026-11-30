using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoseJuanController : MonoBehaviour
{
    bool movingDirection = false;

    [SerializeField] float speed = 2f;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(
            (movingDirection ? 1 : -1) * speed,
            rb.velocity.y
        );
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerControl>().KillPlayer();
        }
        else if (other.gameObject.CompareTag("Edge") ||
                 other.gameObject.CompareTag("Enemy"))
        {
            movingDirection = !movingDirection;
        }
        else
        {
            movingDirection = !movingDirection;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
            // AddScore
        }
    }
}