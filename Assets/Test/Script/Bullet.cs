using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float speed = 20f;
    public int damage = 3;
    public float maxDistance = 5f;
    public Rigidbody2D rb;
    private Vector3 startPos;
    //public GameObject impactEffect;

    private Vector2 moveDir;

    public void Setup(Vector2 direction)
    {
        moveDir = direction.normalized;
        if(moveDir.x > 0)
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, -180);
        }
    }

    // Use this for initialization
    void Start()
    {
        startPos = transform.position;
        rb.velocity = moveDir * speed;
    }
    void Update()
    {
        // Move bullet forward
        //transform.Translate(Vector2.right * speed * Time.deltaTime);

        // Check if traveled beyond range
        if (Vector3.Distance(startPos, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if(hitInfo.transform.gameObject.tag == "Enemy")
        {
            damage = (int)Random.Range(3f, 5f);
            Enemy enemy = hitInfo.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            //Instantiate(impactEffect, transform.position, transform.rotation);

            Destroy(gameObject);
        }

    }

}