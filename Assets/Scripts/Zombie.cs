using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Zombie : MonoBehaviour
{
    public float health = 50f;
    public float attackRange = 2f;
    public int damage = 10;
    public float attackCooldown = 1.5f;

    private Transform target;
    private NavMeshAgent agent;
    private float nextAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        FindTarget();
    }

    void FindTarget()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            target = player.transform;
        else
            target = GameObject.Find("Campfire").transform;
    }

    void Update()
    {
        if (target == null)
        {
            FindTarget();
            return;
        }

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= attackRange)
        {
            agent.isStopped = true;

            if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
    }

    void Attack()
    {
        if (target.CompareTag("Player"))
        {
            PlayerHealth ph = target.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);
        }
        else
        {
            CampfireHealth ch = target.GetComponent<CampfireHealth>();
            if (ch != null) ch.TakeDamage(damage);
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0) Die();
    }

    void Die()
    {
        if (CameraShake.instance != null)
            CameraShake.instance.Shake(0.1f, 0.1f);

        StartCoroutine(DeathEffect());
    }

    IEnumerator DeathEffect()
    {
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 startPos = transform.position;

        while (elapsed < 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.5f;

            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            transform.position = Vector3.Lerp(startPos, startPos + Vector3.down * 2f, t);

            yield return null;
        }

        Destroy(gameObject);
    }
}