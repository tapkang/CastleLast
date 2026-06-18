using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Waypoints")]
    public List<Transform> waypoints;

    [Header("Enemy Prefabs")]
    public GameObject goblinPrefab;
    public GameObject orcPrefab;
    public GameObject knightPrefab;
    public GameObject trollPrefab;

    [Header("Wave Settings")]
    public float spawnInterval = 1.5f;
    public float timeBetweenWaves = 8f;
    public int maxWaves = 10;

    private int currentWave = 0;

    void Start()
    {
        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        while (currentWave < maxWaves)
        {
            if (GameManager.Instance.isGameOver) yield break;

            yield return new WaitForSeconds(timeBetweenWaves);

            currentWave++;
            GameManager.Instance.SetWave(currentWave);

            yield return StartCoroutine(SpawnWave(currentWave));
        }

        // 10웨이브 클리어
        GameManager.Instance.StageClear();
    }

    IEnumerator SpawnWave(int wave)
    {
        List<GameObject> spawnList = GetSpawnList(wave);

        foreach (GameObject prefab in spawnList)
        {
            if (GameManager.Instance.isGameOver) yield break;
            SpawnEnemy(prefab, wave);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    List<GameObject> GetSpawnList(int wave)
    {
        List<GameObject> list = new List<GameObject>();
        int baseCount = 3 + wave;

        if (wave >= 10)
        {
            // 웨이브 10: 보스 트롤 1마리 + 고블린
            list.Add(trollPrefab);
            for (int i = 0; i < 3; i++) list.Add(goblinPrefab);
        }
        else if (wave >= 5)
        {
            // 웨이브 5~9: 기갑 기사 포함
            for (int i = 0; i < baseCount; i++)
            {
                int r = Random.Range(0, 3);
                if (r == 0) list.Add(goblinPrefab);
                else if (r == 1) list.Add(orcPrefab);
                else list.Add(knightPrefab);
            }
        }
        else if (wave >= 3)
        {
            // 웨이브 3~4: 오크 포함
            for (int i = 0; i < baseCount; i++)
            {
                int r = Random.Range(0, 2);
                if (r == 0) list.Add(goblinPrefab);
                else list.Add(orcPrefab);
            }
        }
        else
        {
            // 웨이브 1~2: 고블린만
            for (int i = 0; i < baseCount; i++)
                list.Add(goblinPrefab);
        }

        return list;
    }

    void SpawnEnemy(GameObject prefab, int wave)
    {
        GameObject obj = Instantiate(prefab, waypoints[0].position, Quaternion.identity);
        Enemy enemy = obj.GetComponent<Enemy>();
        enemy.SetWaypoints(waypoints);

        // 웨이브마다 스탯 증가
        enemy.health = enemy.health + (wave - 1) * 15;
        enemy.maxHealth = enemy.health;
        enemy.speed = enemy.speed + (wave - 1) * 0.1f;
    }
}