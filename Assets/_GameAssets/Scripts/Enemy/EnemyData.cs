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
    public float damageDelay = 1f; // Düşman dokunduğu sürece kaç saniyede bir hasar vuracak?
}
