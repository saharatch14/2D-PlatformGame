using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public int health = 100;
    public float moveSpeed = 3f;
    public float chaseRange = 8f;
    public float attackRange = 1.5f;
    public float attackCooldown = 2f;
    public float damage = 10f;

    [Header("Combat State")]
    public float combatResetTime = 5f; // time before returning to idle
    private float combatTimer = 0f;
    private bool inCombat = false;

    private Transform player;
    private Rigidbody2D rb;
    private float cooldownTimer = 0f;
    private Vector2 movement;

    private Vector2 startPosition; // For returning to origin
    private bool returning = false;

    //public GameObject deathEffect;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= chaseRange)
        {
            inCombat = true;
            combatTimer = combatResetTime;
        }

        if (inCombat)
        {
            HandleCombat(distance);
        }
        else
        {
            ReturnToStart();
        }

        // Decrease combat timer
        if (inCombat)
        {
            combatTimer -= Time.deltaTime;
            if (combatTimer <= 0f)
            {
                inCombat = false;
                movement = Vector2.zero;
            }
        }

        if (cooldownTimer > 0)
            cooldownTimer -= Time.deltaTime;
    }

    void HandleCombat(float distance)
    {
        if (distance <= attackRange)
        {
            if (cooldownTimer <= 0f)
            {
                Attack();
                cooldownTimer = attackCooldown;
                combatTimer = combatResetTime; // reset timer on attack
            }
            movement = Vector2.zero;
        }
        else if (distance <= chaseRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            movement = direction;
        }
        else
        {
            // If player escaped chase range, start countdown to exit combat
            movement = Vector2.zero;
        }
    }

    void FixedUpdate()
    {
        if (!returning)
            rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void Attack()
    {
        PlayerHealth playerProp = player.GetComponent<PlayerHealth>();
        if (playerProp != null)
        {
            playerProp.TakeDamage(damage);
        }
        Debug.Log("Enemy attacked player!");
    }

    void ReturnToStart()
    {
        Vector2 direction = (startPosition - rb.position);
        if (direction.magnitude > 0.1f)
        {
            returning = true;
            Vector2 moveDir = direction.normalized;
            rb.MovePosition(rb.position + moveDir * (moveSpeed * 0.75f) * Time.fixedDeltaTime);
        }
        else
        {
            returning = false;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        inCombat = true;
        combatTimer = combatResetTime;

        if (health <= 0)
        {
            Die();
        }
    }
    public void OnAware()
    {
        inCombat = true;
        combatTimer = combatResetTime;
        Debug.Log($"{name} is now aware of the player!");
    }

    void Die()
    {
        //Instantiate(deathEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

}