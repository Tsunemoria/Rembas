using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Veri Kaynağı")]
    public EnemyData enemyData;

    private Transform player;
    private float nextDamageTime;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player != null)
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
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                // Senin Health scriptine ulaşıp hasar veriyoruz
                Health playerHealth = collision.gameObject.GetComponent<Health>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(enemyData.damage);
                }
                
                nextDamageTime = Time.time + enemyData.damageDelay; 
            }
        }
    }

    // Obje havuza geri döndüğünde (kapatıldığında) çalışır
    private void OnDisable()
    {
        // Dalga (Wave) kontrolü için SpawnManager'a "ben öldüm" diyoruz
        // Unity'nin yeni versiyonlarına uygun, daha performanslı arama yöntemi:
        SpawnManager spawnManager = FindAnyObjectByType<SpawnManager>();
        
        if (spawnManager != null)
        {
            spawnManager.EnemyDied();
        }
    }

    // Düşman öldüğünde bu metod çalışacak ve skoru yollayacak
    public void GrantScore()
    {
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(enemyData.scoreReward);
        }
    }
}