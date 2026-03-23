using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10f; // Her merminin vereceği hasar
    public float lifeTime = 3f; // Merminin ömrü

    void Start()
    {
        // Ekran dışına çıkan mermileri temizle
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    // Çarptığın şeyde Health script'i var mı?
    Health health = collision.GetComponent<Health>();

    if (health != null)
    {
        health.TakeDamage(10f);
        Destroy(gameObject);
    }
}
}
