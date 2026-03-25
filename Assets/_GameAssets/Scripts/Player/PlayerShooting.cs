using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Silah Envanteri")]
    public WeaponData[] weapons; // Q ve E ile aralarında geçiş yapacağımız silahlar
    private int currentWeaponIndex = 0;

    [Header("Görsel Referanslar")]
    // YENİ EKLENEN SATIR: Hiyerarşideki WeaponSprite objesinin kendisi
    public SpriteRenderer weaponRenderer;

    [Header("Ateş Ayarları")]
    public Transform firePoint;
    private float nextFireTime = 0f;

    // Mermi Havuzu (Farklı mermi tipleri için Sözlük yapısı)
    private Dictionary<GameObject, List<GameObject>> bulletPools = new Dictionary<GameObject, List<GameObject>>();

    void Start()
    {
        // Envanterdeki her silahın mermisi için başlangıçta havuz oluştur (15'er tane)
        foreach (WeaponData weapon in weapons)
        {
            if (!bulletPools.ContainsKey(weapon.bulletPrefab))
            {
                bulletPools[weapon.bulletPrefab] = new List<GameObject>();
                for (int i = 0; i < 15; i++)
                {
                    CreateNewBullet(weapon.bulletPrefab);
                }
            }
        }

        UpdateWeaponVisual();
    }

    void Update()
    {
        HandleWeaponSwitch();

        // Mevcut seçili silahı al
        WeaponData currentWeapon = weapons[currentWeaponIndex];

        // Ateş Etme Kontrolü
        if (InputHandler.Instance.FireInput && Time.time >= nextFireTime)
        {
            Shoot(currentWeapon);
            nextFireTime = Time.time + currentWeapon.fireRate;
        }
    }

    private void HandleWeaponSwitch()
    {
        // Önceki silaha geç (Q tuşu)
        if (InputHandler.Instance.PreviousWeaponInput)
        {
            currentWeaponIndex--;
            if (currentWeaponIndex < 0) currentWeaponIndex = weapons.Length - 1;
            Debug.Log("Silah Değişti: " + weapons[currentWeaponIndex].weaponName);

            UpdateWeaponVisual();
        }
        // Sonraki silaha geç (E tuşu)
        else if (InputHandler.Instance.NextWeaponInput)
        {
            currentWeaponIndex++;
            if (currentWeaponIndex >= weapons.Length) currentWeaponIndex = 0;
            Debug.Log("Silah Değişti: " + weapons[currentWeaponIndex].weaponName);

            UpdateWeaponVisual();
        }
    }

    private void Shoot(WeaponData weapon)
    {
        // Tekli veya çoklu (pompalı) atış hesaplaması
        float startAngle = -weapon.spreadAngle / 2f;
        float angleStep = weapon.pelletCount > 1 ? weapon.spreadAngle / (weapon.pelletCount - 1) : 0f;

        for (int i = 0; i < weapon.pelletCount; i++)
        {
            GameObject bullet = GetBulletFromPool(weapon.bulletPrefab);
            if (bullet != null)
            {
                // Merminin çıkış açısını ayarla (Pompalı ise her mermi farklı açıya gider)
                float currentAngle = startAngle + (angleStep * i);
                Quaternion rotation = firePoint.rotation * Quaternion.Euler(0, 0, currentAngle);

                bullet.transform.position = firePoint.position;
                bullet.transform.rotation = rotation;
                bullet.SetActive(true);

                // Mermiye hasar ve ömür bilgisini gönder
                bullet.GetComponent<Bullet>().Setup(weapon.damage, weapon.bulletLifeTime);

                // Mermiyi fırlat
                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                rb.linearVelocity = Vector2.zero; // Havuzdan gelen merminin eski hızını sıfırla
                rb.AddForce(bullet.transform.right * weapon.bulletForce, ForceMode2D.Impulse);
            }
        }
    }

    // --- Havuz (Pool) Yardımcı Metodları ---
    private GameObject GetBulletFromPool(GameObject prefab)
    {
        List<GameObject> pool = bulletPools[prefab];
        foreach (GameObject bullet in pool)
        {
            if (!bullet.activeInHierarchy)
            {
                return bullet;
            }
        }
        // Havuzda kalmadıysa yeni üret
        return CreateNewBullet(prefab);
    }

    private GameObject CreateNewBullet(GameObject prefab)
    {
        GameObject newBullet = Instantiate(prefab, transform.position, Quaternion.identity);
        newBullet.SetActive(false);
        bulletPools[prefab].Add(newBullet);
        return newBullet;
    }

    private void UpdateWeaponVisual()
    {
        if (weaponRenderer != null)
        {
            weaponRenderer.sprite = weapons[currentWeaponIndex].weaponSprite;
        }
    }
}
