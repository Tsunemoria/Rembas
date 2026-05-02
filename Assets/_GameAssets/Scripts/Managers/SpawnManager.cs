using UnityEngine;
using System.Collections.Generic;
using System;

[System.Serializable]
public class WaveEnemyConfig
{
    public EnemyData enemyData; 
    public int amountToSpawn;   
}

[System.Serializable]
public class WaveConfig
{
    public string waveName; 
    public float waveDuration = 60f; 
    public float spawnInterval = 1f; 
    public List<WaveEnemyConfig> enemies; 
}

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager instance;

    private void Awake()
    {
        instance = this;
    }
    public static event Action<int> OnWaveChanged;
    public static event Action<int> OnEnemyCountChanged;
    public static event Action<float> OnTimerChanged;
    public static event Action OnGameWon;

    [Header("Dalga (Wave) Ayarları")]
    public List<WaveConfig> waves; 
    private int currentWaveIndex = 0;

    [Header("Performans Sınırları")]
    public int maxActiveEnemies = 50; 
    public int poolSizePerEnemy = 20;

    [Header("Harita Sınırları (Zombi Doğma Sınırı)")]
    public float minX = -20f;
    public float maxX = 20f;
    public float minY = -15f;
    public float maxY = 15f;

    private Dictionary<EnemyData, List<GameObject>> enemyPools;
    private Transform enemiesParentFolder; 
    public Transform player;

    // --- Durum Değişkenleri ---
    private float waveTimer;
    private float spawnTimer;
    
    private int currentActiveEnemies; // Performans için: Ekranda kaç tane var?
    private int totalEnemiesLeftToKill; // UI İçin: Öldürülecek kaç tane kaldı? (YENİ)
    
    private List<EnemyData> pendingEnemiesToSpawn = new List<EnemyData>();

    void Start()
    {
        GameObject folderObj = new GameObject("---Enemies---");
        enemiesParentFolder = folderObj.transform; 

        InitializePools();
        StartWave(0);
    }

    void InitializePools()
    {
        enemyPools = new Dictionary<EnemyData, List<GameObject>>();
        HashSet<EnemyData> uniqueEnemies = new HashSet<EnemyData>();
        
        foreach (var wave in waves)
        {
            foreach (var waveEnemy in wave.enemies)
            {
                if (waveEnemy.enemyData != null)
                    uniqueEnemies.Add(waveEnemy.enemyData);
            }
        }

        foreach (EnemyData data in uniqueEnemies)
        {
            List<GameObject> pool = new List<GameObject>();
            for (int i = 0; i < poolSizePerEnemy; i++)
            {
                GameObject obj = Instantiate(data.enemyPrefab, enemiesParentFolder);
                obj.SetActive(false);
                obj.GetComponent<Enemy>().enemyData = data; 
                pool.Add(obj);
            }
            enemyPools.Add(data, pool);
        }
    }

    void StartWave(int waveIndex)
    {
        if (waveIndex >= waves.Count) 
        {
            Debug.Log("TÜM DALGALAR BİTTİ! OYUN KAZANILDI!");
            return; 
        }
        
        currentWaveIndex = waveIndex;
        waveTimer = 0f;
        spawnTimer = 0f;
        
        WaveConfig currentWave = waves[currentWaveIndex];

        // --- HATA BURADAYDI: İŞTE ÇÖZÜM ---
        // Eğer önceki dalgadan doğmaya vakit bulamamış ve kuyrukta kalmış zombiler varsa,
        // onları kuyruktan sildiğimiz için oyuncunun "Öldürme Hedefi" listesinden de düşmeliyiz!
        totalEnemiesLeftToKill -= pendingEnemiesToSpawn.Count;
        totalEnemiesLeftToKill = Mathf.Max(0, totalEnemiesLeftToKill); 
        
        // Şimdi kuyruğu güvenle temizleyebiliriz
        pendingEnemiesToSpawn.Clear();
        // ----------------------------------

        // Yeni dalgadaki zombi sayısını hesapla
        int newEnemiesInThisWave = 0;
        foreach (var waveEnemy in currentWave.enemies)
        {
            for (int i = 0; i < waveEnemy.amountToSpawn; i++)
            {
                pendingEnemiesToSpawn.Add(waveEnemy.enemyData);
                newEnemiesInThisWave++;
            }
        }

        // Yeni dalgayı hedefe ekle
        totalEnemiesLeftToKill += newEnemiesInThisWave;

        ShuffleList(pendingEnemiesToSpawn);

        OnWaveChanged?.Invoke(currentWaveIndex + 1);
        OnEnemyCountChanged?.Invoke(totalEnemiesLeftToKill); 
    }

    void Update()
    {
        if (currentWaveIndex >= waves.Count) return; 

        WaveConfig currentWave = waves[currentWaveIndex];

        // 1. Zamanlayıcı ve UI Güncellemesi
        waveTimer += Time.deltaTime;
        float timeLeft = Mathf.Max(0, currentWave.waveDuration - waveTimer);
        OnTimerChanged?.Invoke(timeLeft);

        // 2. Doğurma Mantığı
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentWave.spawnInterval)
        {
            spawnTimer = 0f;
            if (currentActiveEnemies < maxActiveEnemies && pendingEnemiesToSpawn.Count > 0)
            {
                SpawnSingleEnemy();
            }
        }

        // 3. Dalga Atla Mantığı (Süre bittiyse VEYA her şeyi öldürdüysen)
        bool isTimeUp = waveTimer >= currentWave.waveDuration;
        bool isWaveCleared = (totalEnemiesLeftToKill <= 0); // YENİ: Temizleme kontrolü çok basitleşti!
        bool isBossWave = ((currentWaveIndex + 1) % 5 == 0);
        
        bool canProgress = false; // Sonraki dalgaya geçme iznimiz var mı?

        // Kuralları Koyuyoruz:
        if (isBossWave)
        {
            // Boss dalgasındaysak SADECE bölüm temizlendiğinde geç (süreyi umursama!)
            canProgress = isWaveCleared;
        }
        else
        {
            // Normal dalgaysa süre bitince VEYA temizlenince geç
            canProgress = (isTimeUp || isWaveCleared);
        }

        // Eğer geçiş izni verildiyse:
        if (canProgress)
        {
            // Eğer biten dalga bir Boss dalgasıysa Upgrade menüsünü aç
            if (isBossWave)
            {
                UpgradeManager upgradeMenu = FindAnyObjectByType<UpgradeManager>();
                if (upgradeMenu != null)
                {
                    upgradeMenu.OpenUpgradeMenu(); // Oyunu dondur ve menüyü aç!
                }
            }

            StartWave(currentWaveIndex + 1); // Sonraki dalgayı başlat
        }
    } // Update fonksiyonunun bitiş parantezi 

    void SpawnSingleEnemy()
    {
        EnemyData dataToSpawn = pendingEnemiesToSpawn[0];
        pendingEnemiesToSpawn.RemoveAt(0);

        GameObject enemy = GetEnemyFromPool(dataToSpawn);
        
        if (enemy != null)
        {
            enemy.transform.position = GetCameraSpawnPosition();
            enemy.SetActive(true);
            
            Health enemyHealth = enemy.GetComponent<Health>();
            if(enemyHealth != null)
            {
                enemyHealth.ResetHealth();
            }

            // Sadece performansı takip et, UI'ı GÜNCELLEME! (Çünkü doğması hedefi değiştirmez)
            currentActiveEnemies++;
        }
    }

    Vector2 GetCameraSpawnPosition()
    {
        Camera cam = Camera.main;
        if (cam == null) return player.position; 

        float height = 2f * cam.orthographicSize;
        float width = height * cam.aspect;
        float buffer = 2f; 

        int side = UnityEngine.Random.Range(0, 4);
        Vector2 spawnPos = (Vector2)cam.transform.position;

        switch (side)
        {
            case 0: 
                spawnPos.y += (height / 2f) + buffer;
                spawnPos.x += UnityEngine.Random.Range(-width / 2f, width / 2f);
                break;
            case 1: 
                spawnPos.y -= (height / 2f) + buffer;
                spawnPos.x += UnityEngine.Random.Range(-width / 2f, width / 2f);
                break;
            case 2: 
                spawnPos.x -= (width / 2f) + buffer;
                spawnPos.y += UnityEngine.Random.Range(-height / 2f, height / 2f);
                break;
            case 3: 
                spawnPos.x += (width / 2f) + buffer;
                spawnPos.y += UnityEngine.Random.Range(-height / 2f, height / 2f);
                break;
        }

        spawnPos.x = Mathf.Clamp(spawnPos.x, minX, maxX);
        spawnPos.y = Mathf.Clamp(spawnPos.y, minY, maxY);

        return spawnPos;
    }

    GameObject GetEnemyFromPool(EnemyData data)
    {
        List<GameObject> pool = enemyPools[data];
        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy) return obj;
        }
        
        GameObject newObj = Instantiate(data.enemyPrefab, enemiesParentFolder);
        newObj.GetComponent<Enemy>().enemyData = data;
        newObj.SetActive(false);
        pool.Add(newObj);
        return newObj;
    }

    public void EnemyDied()
    {
        currentActiveEnemies--;
        currentActiveEnemies = Mathf.Max(0, currentActiveEnemies); 

        // YENİ: Düşman öldüğünde "Kalan Kotaları" azalt ve UI'ı güncelle!
        totalEnemiesLeftToKill--;
        totalEnemiesLeftToKill = Mathf.Max(0, totalEnemiesLeftToKill);
        
        OnEnemyCountChanged?.Invoke(totalEnemiesLeftToKill); 
    }

    void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = UnityEngine.Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}