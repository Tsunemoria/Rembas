using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [Tooltip("Mermi sahneden dışarı çıkarsa kaç saniye sonra kendi kendini yok etsin?")]
    public float lifetime = 5f;
    
    [HideInInspector] // YENİ: Artık arayüzden gizledik, çünkü hasarı düşman ateş ederken verecek!
    public int damage; 

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Player"))
        {
            Health playerHealth = hitInfo.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage); // Hasarı EnemyData'dan gelen sayıyla vur!
            }
            Destroy(gameObject);
        }
        else if (hitInfo.CompareTag("Wall") || hitInfo.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
