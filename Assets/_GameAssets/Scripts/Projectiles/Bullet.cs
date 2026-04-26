using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float damage;
    private float lifeTimer;

    // Mermi her ateşlendiğinde PlayerShooting tarafından bu metod çağrılacak
    public void Setup(float weaponDamage, float lifeTime)
    {
        damage = weaponDamage;
        lifeTimer = lifeTime;
    }

    void Update()
    {
        // Merminin ömrünü Update içinde sayıyoruz (Object Pooling için en güvenli yol)
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0)
        {
            gameObject.SetActive(false); // Süre dolunca mermiyi havuza geri gönder
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Oyuncunun içinden geç (Zaten vardı)
        if (collision.CompareTag("Player")) return;

        // --- İŞTE YENİ HAYAT KURTARAN KİLİT ---
        // 2. Çarptığım şey BİR MERMİYSE (Kardeşimse) hiçbir şey yapma, içinden geç!
        if (collision.GetComponent<Bullet>() != null) return;
        // -------------------------------------

        Health targetHealth = collision.GetComponent<Health>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);

            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Knockback(transform.position); 
            }
        }

        // Düşmana (veya duvara) çarptığında mermiyi yok et
        gameObject.SetActive(false);
    }
}
