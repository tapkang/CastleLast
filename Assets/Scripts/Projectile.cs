using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 8f;
    private Enemy target;
    private int damage;
    private bool hasSlow = false;
    private float slowAmount;
    private float slowDuration;

    public void SetTarget(Enemy enemy, int dmg)
    {
        target = enemy;
        damage = dmg;
    }

    public void SetSlow(float amount, float duration)
    {
        hasSlow = true;
        slowAmount = amount;
        slowDuration = duration;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 dir = (target.transform.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.transform.position) < 0.1f)
        {
            target.TakeDamage(damage);
            if (hasSlow) target.ApplySlow(slowAmount, slowDuration);
            Destroy(gameObject);
        }
    }
}