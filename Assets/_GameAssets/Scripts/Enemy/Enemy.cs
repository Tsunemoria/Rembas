using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Hareket Özellikleri")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectionRange = 10f; 

    [Header("Saldırı Ayarları")]
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float damageInterval = 1f; 
    private float nextDamageTime = 0f; 

    private Transform player;
    private Rigidbody2D rb;
    private bool isPlayerDetected = false; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // "Player" tag'ine sahip objeyi bul
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // Eğer oyuncu yoksa (öldüyse) işlem yapma
        if (player == null) 
        {
            rb.linearVelocity = Vector2.zero; // Dur
            return;
        }

        // Oyuncu henüz fark edilmediyse mesafeyi kontrol et
        if (!isPlayerDetected)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer <= detectionRange)
            {
                isPlayerDetected = true; 
            }
        }
        
        // Fark edildiyse kovalamaya başla
        if (isPlayerDetected)
        {
            FollowPlayer();
        }
    }

    void FollowPlayer()
    {
        // Oyuncuya doğru yön vektörü al
        Vector2 direction = (player.position - transform.position).normalized;
        
        // Hareket ettir
        rb.linearVelocity = direction * moveSpeed; 

        // Oyuncuya doğru bakmasını sağla
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }

    // --- EKSİK OLAN HASAR VERME KISMI BURASI ---
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Çarptığım şey Player mı ve hasar verme vaktim geldi mi?
        if (collision.gameObject.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            // Oyuncunun üzerindeki genel Health scriptine ulaş
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
                // Bir sonraki hasar vaktini belirle
                nextDamageTime = Time.time + damageInterval;
            }
        }
    }

    // Editörde menzili görebilmek için
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}