using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Oyun/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject bulletPrefab; // Silahın atacağı mermi görseli
    
    [Header("Atış Ayarları")]
    public float fireRate = 0.2f;
    public float bulletForce = 20f;
    public float damage = 10f;
    public float bulletLifeTime = 2f; // Mermi kaç saniye sonra kaybolacak?

    [Header("Pompalı (Shotgun) Ayarları")]
    public int pelletCount = 1; // Rifle için 1, Shotgun için 3 veya 5 yapabiliriz
    public float spreadAngle = 0f; // Dağılma açısı (Rifle için 0, Shotgun için örn: 30)
    
    [Header("Görsel Ayarlar")]
    public Sprite weaponSprite; // YENİ EKLENEN SATIR: Silahın karakterin elindeki görseli
    [Header("Silah Hissiyatı")]
    public float recoilForce = 15f; // Her silahın kendi özel geri tepme gücü
    public float screenShakeIntensity = 1f; // YENİ: Ekran titreme şiddeti
    [Header("Ses Efektleri")]
    public AudioClip shootSound; // YENİ: Bu silahın ateş etme sesi

}
