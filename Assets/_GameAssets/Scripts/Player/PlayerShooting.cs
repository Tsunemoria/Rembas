using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System; // YENİ EKLENDİ: Fişek (Action) sistemini kullanabilmek için şart!
using Unity.Cinemachine;

public class PlayerShooting : MonoBehaviour
{
    // YENİ EKLENDİ: Silah değiştiğinde gökyüzüne atılacak sinyal fişeği
    public static event Action<int> OnWeaponChanged; 

    [Header("Bileşenler")]
    public AudioSource audioSource; // YENİ: Karakterin üzerindeki hoparlör

    [Header("Silah Envanteri")]
    public WeaponData[] weapons;
    public float damageMultiplier = 1f;
    private int currentWeaponIndex = 0;
    [Header("Geri Tepme Ayarları")]
    // ESKİ: public Rigidbody2D playerRb;
    public PlayerMovement playerMovement; // YENİ: Artık direkt hareket scriptimize bağlanıyoruz
    public CinemachineImpulseSource impulseSource; // YENİ: Sarsıntı motorumuz

    [Header("Görsel Efektler")]
    // ESKİ HALİ: public GameObject muzzleFlash;
    public ParticleSystem muzzleParticle; // YENİ HALİ: Artık direkt parçacık sistemini alıyoruz

    [Header("Görsel Referanslar")]
    public SpriteRenderer weaponRenderer;

    [Header("Ateş Ayarları")]
    public Transform firePoint;
    private float nextFireTime = 0f;

    

    private Dictionary<GameObject, List<GameObject>> bulletPools = new Dictionary<GameObject, List<GameObject>>();
    
    void Start()
    {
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

        WeaponData currentWeapon = weapons[currentWeaponIndex];

        if (InputHandler.Instance.FireInput && Time.time >= nextFireTime)
        {
            Shoot(currentWeapon);
            nextFireTime = Time.time + currentWeapon.fireRate;
        }
    }

    private void HandleWeaponSwitch()
    {
        if (InputHandler.Instance.PreviousWeaponInput)
        {
            currentWeaponIndex--;
            if (currentWeaponIndex < 0) currentWeaponIndex = weapons.Length - 1;
            Debug.Log("Silah Değişti: " + weapons[currentWeaponIndex].weaponName);

            UpdateWeaponVisual();
        }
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
        // Dağılımın yarısını buluyoruz
        float halfSpread = weapon.spreadAngle / 2f;

        if (muzzleParticle != null)
    {
        muzzleParticle.Play(); // Ateş edildiği an parçacıkları patlat!
    }

    // --- YENİ EKLENEN SES KODU ---
        if (audioSource != null && weapon.shootSound != null)
        {
            // PlayOneShot: Sesi üst üste bindirerek çalar (Makineli tüfekler için kusursuzdur)
            audioSource.PlayOneShot(weapon.shootSound); 
        }
        // -----------------------------
    // --- YENİ EKLENEN GERİ TEPME (RECOIL) KODU ---
        if (playerMovement != null)
        {
            Vector2 recoilDirection = -firePoint.right; 
            
            // DİKKAT: Artık 'recoilForce' değil, 'weapon.recoilForce' yazıyoruz!
            playerMovement.ApplyRecoil(recoilDirection, weapon.recoilForce);
        }
        if (impulseSource != null)
        {
            // Silahın özel titreme şiddetiyle (screenShakeIntensity) ekranı sars!
            impulseSource.GenerateImpulseWithForce(weapon.screenShakeIntensity);
        }

        for (int i = 0; i < weapon.pelletCount; i++)
        {
            GameObject bullet = GetBulletFromPool(weapon.bulletPrefab);
            if (bullet != null)
            {
                // 1. AÇI SAPMASI: Her mermi rastgele bir yöne sapar
                float randomAngle = UnityEngine.Random.Range(-halfSpread, halfSpread);
                Quaternion rotation = firePoint.rotation * Quaternion.Euler(0, 0, randomAngle);

                // 2. KONUM SAPMASI: Mermiler namludan tam aynı hizada çıkmaz, hafif ileri/geri rastgele yerleşir
                // Eğer tek mermi atıyorsak (Rifle) konumu bozma, çoklu mermi ise (Pompalı) boz.
                float randomPositionOffset = (weapon.pelletCount > 1) ? UnityEngine.Random.Range(-0.4f, 0.2f) : 0f;
                Vector3 spawnPosition = firePoint.position + (firePoint.right * randomPositionOffset);

                bullet.transform.position = spawnPosition;
                bullet.transform.rotation = rotation;
                bullet.SetActive(true);

                bullet.GetComponent<Bullet>().Setup(weapon.damage * damageMultiplier, weapon.bulletLifeTime);

                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                rb.linearVelocity = Vector2.zero; 

                // 3. HIZ SAPMASI: Mermilerin çıkış gücünü %75 ile %120 arasında rastgele değiştir
                float randomForceMultiplier = (weapon.pelletCount > 1) ? UnityEngine.Random.Range(0.75f, 1.20f) : 1f;
                float finalForce = weapon.bulletForce * randomForceMultiplier;

                // Mermiyi hesaplanan o rastgele ve dengesiz güçle fırlat!
                rb.AddForce(bullet.transform.right * finalForce, ForceMode2D.Impulse);
            }
        }
    }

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
        
        // YENİ EKLENDİ: Görsel değiştiği an fişeği de patlat ki UIManager görsün!
        OnWeaponChanged?.Invoke(currentWeaponIndex);
    }

    
}
