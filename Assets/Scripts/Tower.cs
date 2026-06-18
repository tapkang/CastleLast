using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TowerType { Basic, Sniper, Area, Slow }

public class Tower : MonoBehaviour
{
    [Header("Tower Type")]
    public TowerType towerType = TowerType.Basic;

    [Header("Stats")]
    public float range = 3f;
    public float fireRate = 1f;
    public int damage = 20;
    public int cost = 100;
    public bool isAreaAttack = false;
    public float areaRadius = 1.5f;

    [Header("Slow")]
    public bool isSlow = false;
    public float slowAmount = 0.5f;
    public float slowDuration = 2f;

    [Header("Projectile")]
    public GameObject projectilePrefab;

    private float fireCooldown = 0f;
    private Enemy targetEnemy;
    private GameObject rangeIndicator;
    private bool showingRange = false;

    void Update()
    {
        fireCooldown -= Time.deltaTime;
        FindTarget();

        if (targetEnemy != null && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = 1f / fireRate;
        }
    }

    void OnMouseDown()
    {
        if (showingRange)
        {
            HideRange();
            showingRange = false;
        }
        else
        {
            ShowRange();
            showingRange = true;
        }
    }

    void FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        float closestDist = Mathf.Infinity;
        targetEnemy = null;

        foreach (var hit in hits)
        {
            Enemy e = hit.GetComponent<Enemy>();
            if (e != null)
            {
                float dist = Vector3.Distance(transform.position, e.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    targetEnemy = e;
                }
            }
        }
    }

    void Shoot()
    {
        if (isAreaAttack)
        {
            AreaAttack();
        }
        else
        {
            if (projectilePrefab != null && targetEnemy != null)
            {
                GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                Projectile p = proj.GetComponent<Projectile>();
                if (p != null)
                {
                    p.SetTarget(targetEnemy, damage);
                    if (isSlow) p.SetSlow(slowAmount, slowDuration);
                }
            }
        }
    }

    void AreaAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, areaRadius);
        foreach (var hit in hits)
        {
            Enemy e = hit.GetComponent<Enemy>();
            if (e != null) e.TakeDamage(damage);
        }
    }

    public void ShowRange()
    {
        if (rangeIndicator != null) return;
        rangeIndicator = new GameObject("RangeIndicator");
        rangeIndicator.transform.SetParent(transform);
        rangeIndicator.transform.localPosition = Vector3.zero;

        LineRenderer lr = rangeIndicator.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(1, 1, 1, 0.5f);
        lr.endColor = new Color(1, 1, 1, 0.5f);
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.sortingOrder = 10;

        int segments = 36;
        lr.positionCount = segments + 1;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * 2 * Mathf.PI / segments;
            lr.SetPosition(i, transform.position + new Vector3(Mathf.Cos(angle) * range, Mathf.Sin(angle) * range, 0));
        }
    }

    public void HideRange()
    {
        if (rangeIndicator != null)
        {
            Destroy(rangeIndicator);
            rangeIndicator = null;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}