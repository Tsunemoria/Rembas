using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Veri Kaynağı")]
    public EnemyData enemyData;

    [Header("Menzilli Ayarları")]
    [Tooltip("Sadece menzilli düşmanlarda doldurun. Merminin çıkış noktası.")]
    public Transform firePoint; 

    private Transform player;
    private float nextDamageTime;
    private float nextFireTime; // YENİ: Mermi bekleme süresi
    private bool isPlayerAlive = true; 

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void OnEnable()
    {
        Health.OnPlayerDeath += StopChasing;
    }

    private void OnDisable()
    {
        Health.OnPlayerDeath -= StopChasing; 

        SpawnManager spawnManager = FindAnyObjectByType<SpawnManager>();
        if (spawnManager != null)
        {
            spawnManager.EnemyDied();
        }
    }

    private void StopChasing()
    {
        isPlayerAlive = false; 
    }

    void Update()
    {
        if (player != null && isPlayerAlive)
        {
            // YOL AYRIMI: Düşmanın verisinde "isRanged" tikli mi?
            if (enemyData.isRanged)
            {
                HandleRangedBehavior(); // Menzilliyse zekice davran
            }
            else
            {
                MoveTowardsPlayer();    // Değilse bodoslama koş
            }
        }
    }

    // --- YAKIN DÖVÜŞ MANTIĞI (ESKİ SİSTEM) ---
    private void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        transform.Translate(direction * enemyData.moveSpeed * Time.deltaTime);
    }

    // --- MENZİLLİ DÜŞMAN MANTIĞI (YENİ SİSTEM) ---
    private void HandleRangedBehavior()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        // 1. DURUM: Uzaksa oyuncuya doğru yürü
        if (distance > enemyData.stoppingDistance)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.Translate(direction * enemyData.moveSpeed * Time.deltaTime);
        }
        // 2. DURUM: Çok yakınsa tersi yöne (geri geri) kaç
        else if (distance <= enemyData.retreatDistance)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.Translate(-direction * enemyData.moveSpeed * Time.deltaTime); // Eksi işareti tersi yön demektir
        }
        // 3. DURUM: İkisinin arasındaysa (Tatlı noktadaysa) hiçbir Translate işlemi yapma, yani olduğu yerde durur.

        // --- ATEŞ ETME ---
        // Eğer durma mesafesinin içine girdiyse ve mermi süresi dolduysa
        if (distance <= enemyData.stoppingDistance && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + enemyData.fireRate;
        }
    }

    private void Shoot()
    {
        if (enemyData.projectilePrefab != null && firePoint != null)
        {
            // Yönü ve açıyı hesapla
            Vector2 shootDirection = (player.position - firePoint.position).normalized;
            float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
            Quaternion bulletRotation = Quaternion.Euler(0, 0, angle);

            // Mermiyi yarat
            GameObject bullet = Instantiate(enemyData.projectilePrefab, firePoint.position, bulletRotation);
            
            // YENİ EKLENDİ: Merminin içindeki scripte ulaşıp, EnemyData'daki hasarı merminin cebine koyuyoruz!
            EnemyBullet bulletScript = bullet.GetComponent<EnemyBullet>();
            if (bulletScript != null)
            {
                bulletScript.damage = (int)enemyData.damage; 
            }

            // Mermiyi it
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = shootDirection * enemyData.projectileForce;
            }
        }
    }

    // YAKIN DÖVÜŞ HASARI (Menzilli düşman köşeye sıkışıp oyuncuya değerse yine ısırabilsin diye burası ortak kaldı)
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && isPlayerAlive) 
        {
            if (Time.time >= nextDamageTime)
            {
                Health playerHealth = collision.gameObject.GetComponent<Health>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(enemyData.damage);
                }
                
                nextDamageTime = Time.time + enemyData.damageDelay; 
            }
        }
    }

    public void GrantScore()
    {
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(enemyData.scoreReward);
        }
    }
}