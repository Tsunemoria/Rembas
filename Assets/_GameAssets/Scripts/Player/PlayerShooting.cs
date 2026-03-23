using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Ayarlar")]
    public GameObject bulletPrefab;     // Mermi görseli/objesi
    public Transform firePoint;        // Merminin çıkacağı nokta
    public float bulletForce = 20f;    // Mermi hızı
    public float fireRate = 0.2f;      // İki mermi arasındaki süre (küçüldükçe hızlanır)

    private float nextFireTime = 0f;   // Bir sonraki ateş edebilme zamanı

    void Update()
    {
        // 1. New Input System üzerinden ateş etme tuşuna basılıyor mu?
        // 2. Şu anki zaman, ateş etme izni verilen zamandan büyük mü?
        if (InputHandler.Instance.FireInput && Time.time >= nextFireTime)
        {
            Shoot();
            // Bir sonraki ateş zamanını belirle
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // Mermiyi oluştur
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        
        // Merminin Rigidbody'sine ulaş ve onu "ileri" (Y ekseni) doğru fırlat
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
    }
}
