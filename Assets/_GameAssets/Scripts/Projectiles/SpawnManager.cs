using UnityEngine;
using System.Collections.Generic;
using System;

// --- YENİ: ARAYÜZDEN TABLOYU GİRMENİ SAĞLAYACAK YAPILAR ---

[System.Serializable]
public class WaveEnemyConfig
{
    public EnemyData enemyData; // Hangi düşman?
    public int amountToSpawn;   // Bu dalgada bundan kaç tane çıkacak?
}

[System.Serializable]
public class WaveConfig
{
    public string waveName; // Örn: "Wave 5 (Boss)"
    public float waveDuration = 60f; // Bu dalga kaç saniye sürecek?
    public float spawnInterval = 1f; // Düşmanlar kaç saniyede bir doğsun? (Damla damla)
    public List<WaveEnemyConfig> enemies; // Tablodaki düşman listesi
}

public class SpawnManager : MonoBehaviour
{
    public static event Action<int> OnWaveChanged;
    public static event Action<int> OnEnemyCountChanged;
    public static event Action<float> OnTimerChanged;

    [Header("Dalga (Wave) Ayarları")]
    [Tooltip("Excel tablosundaki dalgaları buraya gireceksin")]
    public List<WaveConfig> waves; 
    private int currentWaveIndex = 0;

    [Header("Performans Sınırları")]
    public int maxActiveEnemies = 50; // KURAL 3: Sahnede aynı anda max 50 zombi!
    public int poolSizePerEnemy = 20;

    private Dictionary<EnemyData, List<GameObject>> enemyPools;
    private Transform enemiesParentFolder; 
    public Transform player;

    // --- Durum Değişkenleri ---
    private float waveTimer;
    private float spawnTimer;
    private int currentActiveEnemies;
    
    // O anki dalgada doğmayı bekleyen zombilerin sırası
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
        
        // Tüm dalgalardaki tüm farklı düşman tiplerini bul
        foreach (var wave in waves)
        {
            foreach (var waveEnemy in wave.enemies)
            {
                if (waveEnemy.enemyData != null)
                    uniqueEnemies.Add(waveEnemy.enemyData);
            }
        }

        // Onlar için havuz oluştur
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
        // Tüm dalgalar bittiyse (Oyunu kazandın durumu)
        if (waveIndex >= waves.Count) 
        {
            Debug.Log("TÜM DALGALAR BİTTİ! OYUN KAZANILDI!");
            return; 
        }
        
        currentWaveIndex = waveIndex;
        waveTimer = 0f;
        spawnTimer = 0f;
        
        WaveConfig currentWave = waves[currentWaveIndex];
        pendingEnemiesToSpawn.Clear();

        // KURAL 1: Tablodaki miktarları "Doğacaklar Sırasına" ekle
        foreach (var waveEnemy in currentWave.enemies)
        {
            for (int i = 0; i < waveEnemy.amountToSpawn; i++)
            {
                pendingEnemiesToSpawn.Add(waveEnemy.enemyData);
            }
        }

        // Sırayı karıştır (Hepsi aynı anda çıkmasın, rastgele dağılsınlar)
        ShuffleList(pendingEnemiesToSpawn);

        OnWaveChanged?.Invoke(currentWaveIndex + 1);
        OnEnemyCountChanged?.Invoke(currentActiveEnemies);
    }

    void Update()
    {
        if (currentWaveIndex >= waves.Count) return; 

        WaveConfig currentWave = waves[currentWaveIndex];

        // 1. Zamanlayıcı ve UI Güncellemesi
        waveTimer += Time.deltaTime;
        float timeLeft = Mathf.Max(0, currentWave.waveDuration - waveTimer);
        OnTimerChanged?.Invoke(timeLeft);

        // 2. Doğurma Mantığı (Zamana yayılmış "Damla Damla" doğma)
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentWave.spawnInterval)
        {
            spawnTimer = 0f;
            // EĞER SAHNEDE 50'DEN AZ ZOMBİ VARSA VE LİSTEDE DOĞACAK ZOMBİ KALDIYSA DOĞUR:
            if (currentActiveEnemies < maxActiveEnemies && pendingEnemiesToSpawn.Count > 0)
            {
                SpawnSingleEnemy();
            }
        }

        // 3. Süre dolunca yeni dalgaya geç (Eski zombiler yaşamaya devam eder!)
        if (waveTimer >= currentWave.waveDuration)
        {
            StartWave(currentWaveIndex + 1);
        }
    }

    void SpawnSingleEnemy()
    {
        // Sıradaki zombiyi al ve sıradan çıkar
        EnemyData dataToSpawn = pendingEnemiesToSpawn[0];
        pendingEnemiesToSpawn.RemoveAt(0);

        GameObject enemy = GetEnemyFromPool(dataToSpawn);
        
        if (enemy != null)
        {
            // KURAL 2: Kameranın sınırlarında doğur!
            enemy.transform.position = GetCameraSpawnPosition();
            enemy.SetActive(true);
            
            Health enemyHealth = enemy.GetComponent<Health>();
            if(enemyHealth != null)
            {
                enemyHealth.ResetHealth();
            }

            currentActiveEnemies++;
            OnEnemyCountChanged?.Invoke(currentActiveEnemies); 
        }
    }

    // --- KURAL 2 MANTIĞI: KAMERA DIŞINDA DOĞMA ---
    Vector2 GetCameraSpawnPosition()
    {
        Camera cam = Camera.main;
        if (cam == null) return player.position; // Güvenlik önlemi

        float height = 2f * cam.orthographicSize;
        float width = height * cam.aspect;
        float buffer = 2f; // Ekranın ne kadar dışında doğacakları (Güvenli mesafe)

        int side = UnityEngine.Random.Range(0, 4);
        Vector2 spawnPos = (Vector2)cam.transform.position;

        switch (side)
        {
            case 0: // Üstte doğma
                spawnPos.y += (height / 2f) + buffer;
                spawnPos.x += UnityEngine.Random.Range(-width / 2f, width / 2f);
                break;
            case 1: // Altta doğma
                spawnPos.y -= (height / 2f) + buffer;
                spawnPos.x += UnityEngine.Random.Range(-width / 2f, width / 2f);
                break;
            case 2: // Solda doğma
                spawnPos.x -= (width / 2f) + buffer;
                spawnPos.y += UnityEngine.Random.Range(-height / 2f, height / 2f);
                break;
            case 3: // Sağda doğma
                spawnPos.x += (width / 2f) + buffer;
                spawnPos.y += UnityEngine.Random.Range(-height / 2f, height / 2f);
                break;
        }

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
        OnEnemyCountChanged?.Invoke(currentActiveEnemies); 
    }

    // Listeyi karıştıran matematik fonksiyonu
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