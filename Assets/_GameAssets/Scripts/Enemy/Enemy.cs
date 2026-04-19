using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Veri Kaynağı")]
    public EnemyData enemyData;

    private Transform player;
    private float nextDamageTime;
    private bool isPlayerAlive = true; // YENİ EKLENDİ

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    // YENİ EKLENDİ: Fişeği dinlemeye başla
    private void OnEnable()
    {
        Health.OnPlayerDeath += StopChasing;
    }

    // GÜNCELLENDİ: Hem dinlemeyi bırak, hem SpawnManager'a haber ver
    private void OnDisable()
    {
        Health.OnPlayerDeath -= StopChasing; 

        SpawnManager spawnManager = FindAnyObjectByType<SpawnManager>();
        if (spawnManager != null)
        {
            spawnManager.EnemyDied();
        }
    }

    // YENİ EKLENDİ: Fişek atıldığında çalışacak fonksiyon
    private void StopChasing()
    {
        isPlayerAlive = false; 
        // Not: Eğer zombilerin "Idle" (Bekleme) animasyonu varsa, ileride buraya
        // GetComponent<Animator>().SetTrigger("Idle"); ekleyebilirsin.
    }

    void Update()
    {
        // GÜNCELLENDİ: Artık sadece oyuncu yaşıyorsa takip edecek
        if (player != null && isPlayerAlive)
        {
            MoveTowardsPlayer();
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        transform.Translate(direction * enemyData.moveSpeed * Time.deltaTime);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && isPlayerAlive) // Oyuncu ölüyse vurma!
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