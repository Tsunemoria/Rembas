using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    [Header("Düşman Tipleri")]
    // Artık tek bir prefab değil, ScriptableObject'lerimizi buraya liste olarak vereceğiz
    public EnemyData[] enemyTypes; 

    [Header("Havuz (Pool) Ayarları")]
    public int poolSizePerEnemy = 10; // HER BİR düşman tipi için başlangıçta kaç tane üretilsin?
    
    // Hangi EnemyData'nın hangi düşman listesine (havuza) sahip olduğunu tutan sözlük
    private Dictionary<EnemyData, List<GameObject>> enemyPools;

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

        // Inspector'dan verdiğimiz her bir düşman tipi için ayrı bir havuz oluştur
        foreach (EnemyData data in enemyTypes)
        {
            List<GameObject> pool = new List<GameObject>();
            for (int i = 0; i < poolSizePerEnemy; i++)
            {
                // Düşmanı, kendi SO'sunun içindeki prefab'a bakarak üret
                GameObject obj = Instantiate(data.enemyPrefab, transform);
                obj.SetActive(false);
                
                // Düşmana hangi veriyi kullanacağını garanti olarak söyleyelim
                obj.GetComponent<Enemy>().enemyData = data; 
                pool.Add(obj);
            }
            enemyPools.Add(data, pool);
        }
    }

    GameObject GetEnemyFromPool(EnemyData data)
    {
        // Seçilen düşman tipinin havuzunu bul
        List<GameObject> pool = enemyPools[data];

        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }
        
        // Havuzda boşta kalmadıysa yenisini üret ve havuza ekle
        GameObject newObj = Instantiate(data.enemyPrefab, transform);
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
        // ÖNEMLİ: Listeden RASTGELE bir düşman tipi seç
        EnemyData randomType = enemyTypes[Random.Range(0, enemyTypes.Length)];
        
        // Seçilen tipe ait havuzdan düşman çek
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

    // Bu metod Unity editöründe sahneye özel çizimler yapmamızı sağlar
    private void OnDrawGizmos()
    {
        // Oyuncu atanmışsa (NullReference hatası almamak için) çizimi yap
        if (player != null)
        {
            // Çizgi rengini mavi yap
            Gizmos.color = Color.blue;
            
            // Oyuncunun merkezinden 'spawnRadius' yarıçapında boş bir çember çiz
            Gizmos.DrawWireSphere(player.position, spawnRadius);
        }
    }
}