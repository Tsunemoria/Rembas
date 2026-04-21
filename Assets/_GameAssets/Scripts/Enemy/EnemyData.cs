using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Oyun/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public GameObject enemyPrefab;
    public float maxHealth = 100f;
    public float moveSpeed = 3f;
    
    [Header("Hasar Ayarları")]
    public float damage = 10f;
    public float damageDelay = 1f;
    public int scoreReward = 10;

    [Header("Menzilli Düşman Ayarları")]
    public bool isRanged; // Bu kutu işaretliyse düşman menzilli davranır
    public GameObject projectilePrefab; // Atılacak Mermi
    public float stoppingDistance = 5f; // Durup ateş edeceği mesafe
    public float retreatDistance = 3f;  // Geri kaçacağı mesafe
    public float fireRate = 1.5f;       // Ateş etme hızı
    public float projectileForce = 10f; // Merminin uçuş hızı
}
