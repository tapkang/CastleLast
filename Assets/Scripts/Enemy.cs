using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 2f;
    public int health = 100;
    public int maxHealth = 100;
    public int reward = 20;
    public int damage = 1;

    [Header("Special")]
    public bool hasPhysicalResistance = false;
    public bool hasRegeneration = false;
    public float regenAmount = 5f;
    public float regenInterval = 1f;

    private float originalSpeed;
    private List<Transform> waypoints;
    private int waypointIndex = 0;
    private bool isDead = false;

    void Awake()
    {
        originalSpeed = speed;
    }

    void Start()
    {
        if (hasRegeneration)
            StartCoroutine(Regenerate());
    }

    public void SetWaypoints(List<Transform> points)
    {
        waypoints = points;
        transform.position = waypoints[0].position;
    }

    void Update()
    {
        if (isDead || waypoints == null) return;
        Move();
    }

    void Move()
    {
        if (waypointIndex >= waypoints.Count)
        {
            ReachEnd();
            return;
        }

        Transform target = waypoints[waypointIndex];
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
            waypointIndex++;
    }

    void ReachEnd()
    {
        isDead = true;
        GameManager.Instance.LoseLife(damage);
        Destroy(gameObject);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        if (hasPhysicalResistance) amount = amount / 2;
        health -= amount;
        if (health <= 0) Die();
    }

    public void ApplySlow(float slowAmount, float duration)
    {
        StopCoroutine("RemoveSlow");
        speed = originalSpeed * (1f - slowAmount);
        StartCoroutine(RemoveSlow(duration));
    }

    IEnumerator RemoveSlow(float duration)
    {
        yield return new WaitForSeconds(duration);
        speed = originalSpeed;
    }

    IEnumerator Regenerate()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(regenInterval);
            if (!isDead)
            {
                health = Mathf.Min(health + (int)regenAmount, maxHealth);
            }
        }
    }

    void Die()
    {
        isDead = true;
        GameManager.Instance.AddGold(reward);
        Destroy(gameObject);
    }
}