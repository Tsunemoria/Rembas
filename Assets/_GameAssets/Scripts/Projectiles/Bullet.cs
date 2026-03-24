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
        Health health = collision.GetComponent<Health>();

        if (health != null)
        {
            health.TakeDamage(damage); // Silahın belirlediği hasarı vur
            gameObject.SetActive(false); // Çarpınca mermiyi kapat (havuza yolla)
        }
    }
}
