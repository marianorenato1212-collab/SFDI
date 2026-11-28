using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoseJuanController : MonoBehaviour
{
    bool movingDirection = false;
    [SerializeField] float speed;
    // Update is called once per frame
    void Update()
    {
        transform.Translate(((movingDirection ? -1 : 1)* Vector3.left * Time.deltaTime * speed));
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerControl>().KillPlayer();
        }

        if (other.gameObject.tag == "Edge" || other.gameObject.tag == "Enemy")
        {
            movingDirection = !movingDirection;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            Destroy(this.gameObject);
            //AddScore
        }
    }
}
