using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    [Header("Düşman Tipleri")]
    public EnemyData[] enemyTypes; 

    [Header("Havuz (Pool) Ayarları")]
    public int poolSizePerEnemy = 10; 
    private Dictionary<EnemyData, List<GameObject>> enemyPools;

    // YENİ EKLENEN DEĞİŞKEN: Düşmanları tutacağımız ana klasör
    private Transform enemiesParentFolder; 

    [Header("Spawn Ayarları")]
    public Transform player;
    public float spawnRadius = 15f;

    [Header("Dalga (Wave) Ayarları")]
    public int enemiesPerWave = 5;
    public float waveDuration = 30f;
    public int extraEnemiesPerWave = 3;
    
    private float waveTimer;
    private int currentActiveEnemies;

    void Start()
    {
        // YENİ EKLENEN KOD: Oyun başladığında hiyerarşide "---Enemies---" adında boş bir obje yarat
        GameObject folderObj = new GameObject("---Enemies---");
        enemiesParentFolder = folderObj.transform; // Referansını al

        InitializePools();
        StartWave();
    }

    void Update()
    {
        waveTimer += Time.deltaTime;

        if (waveTimer >= waveDuration || currentActiveEnemies <= 0)
        {
            NextWave();
        }
    }

    void InitializePools()
    {
        enemyPools = new Dictionary<EnemyData, List<GameObject>>();

        foreach (EnemyData data in enemyTypes)
        {
            List<GameObject> pool = new List<GameObject>();
            for (int i = 0; i < poolSizePerEnemy; i++)
            {
                // GÜNCELLENEN KOD: transform yerine enemiesParentFolder yazdık
                GameObject obj = Instantiate(data.enemyPrefab, enemiesParentFolder);
                
                obj.SetActive(false);
                obj.GetComponent<Enemy>().enemyData = data; 
                pool.Add(obj);
            }
            enemyPools.Add(data, pool);
        }
    }

    GameObject GetEnemyFromPool(EnemyData data)
    {
        List<GameObject> pool = enemyPools[data];

        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }
        
        // GÜNCELLENEN KOD: Havuz yetmezse yeni üretileni de klasörün içine atıyoruz
        GameObject newObj = Instantiate(data.enemyPrefab, enemiesParentFolder);
        newObj.GetComponent<Enemy>().enemyData = data;
        newObj.SetActive(false);
        pool.Add(newObj);
        return newObj;
    }

    void StartWave()
    {
        waveTimer = 0f;
        currentActiveEnemies = 0;

        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnSingleEnemy();
        }
    }

    void SpawnSingleEnemy()
    {
        EnemyData randomType = enemyTypes[Random.Range(0, enemyTypes.Length)];
        GameObject enemy = GetEnemyFromPool(randomType);
        
        if (enemy != null)
        {
            enemy.transform.position = GetRandomSpawnPosition();
            enemy.SetActive(true);
            
            Health enemyHealth = enemy.GetComponent<Health>();
            if(enemyHealth != null)
            {
                enemyHealth.ResetHealth();
            }

            currentActiveEnemies++;
        }
    }

    Vector2 GetRandomSpawnPosition()
    {
        float randomAngle = Random.Range(0f, 360f);
        Vector2 spawnDirection = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle)).normalized;
        return (Vector2)player.position + (spawnDirection * spawnRadius);
    }

    public void EnemyDied()
    {
        currentActiveEnemies--;
        currentActiveEnemies = Mathf.Max(0, currentActiveEnemies); 
    }

    void NextWave()
    {
        foreach (var pool in enemyPools.Values)
        {
            foreach (GameObject obj in pool)
            {
                if (obj.activeInHierarchy)
                {
                    obj.SetActive(false);
                }
            }
        }

        enemiesPerWave += extraEnemiesPerWave; 
        StartWave();
    }

    private void OnDrawGizmos()
    {
        if (player != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(player.position, spawnRadius);
        }
    }
}