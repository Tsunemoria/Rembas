using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class Health : MonoBehaviour
{
    public HealthBar healthBar;
    public float maxHealth = 100f;
    private float currentHealth;
    
    // YENİ: Zombinin çifte hasar alıp animasyonu bozmasını engeller
    private bool isDead = false; 

    [Header("Görsel & Animasyon")]
    public Animator animator; 
    public SpriteRenderer spriteRenderer; 
    public bool hasHitAnimation = true;   

    [Header("Ölüm Ayarları")]
    [Tooltip("Ölüm animasyonunun uzunluğu ne kadarsa buraya o saniyeyi gir (Örn: 1.2)")]
    public float deathDelay = 1f; 

    [Header("Olaylar")]
    public UnityEvent onDie;

    public static event Action OnPlayerDeath;

    void Start()
    {
        currentHealth = maxHealth;
        if(healthBar != null) healthBar.SetMaxHealth(maxHealth);
    }

    public void TakeDamage(float amount)
    {
        // YENİ: Eğer zaten ölüyse (animasyon oynuyorsa) hasar almaya devam etme!
        if (isDead) return; 

        currentHealth -= amount;
        if(healthBar != null) healthBar.SetHealth(currentHealth);    
        
        Debug.Log(gameObject.name + " hasar aldı! Kalan: " + currentHealth);

        if (!gameObject.CompareTag("Player") && TextManager.instance != null)
        {
            TextManager.instance.ShowDamageText((int)amount, transform.position);
        }

        if (currentHealth > 0)
        {
            if (animator != null && hasHitAnimation)
            {
                animator.SetTrigger("Hit");
            }

            if (spriteRenderer != null)
            {
                StartCoroutine(FlashRed());
            }
        }
        else
        {
            isDead = true;
            Die();
        }
    }

    private IEnumerator FlashRed()
    {
        Color originalColor = spriteRenderer.color; 
        spriteRenderer.color = Color.red;           
        yield return new WaitForSeconds(0.15f);     
        spriteRenderer.color = originalColor;       
    }

    private void Die()
    {
        if (animator != null) animator.SetTrigger("Dead");
        if (onDie != null) onDie.Invoke(); 

        if (gameObject.CompareTag("Player"))
        {
            gameObject.tag = "Untagged"; 
            
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            
            OnPlayerDeath?.Invoke(); 
        }
        else // EĞER ÖLEN BİR DÜŞMAN İSE
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            Enemy enemyScript = GetComponent<Enemy>();
            if (enemyScript != null) enemyScript.enabled = false; 

            // --- İŞTE YENİ VE KUSURSUZ SİSTEM BURASI ---
            // Zombi sahte bir kapanma değil, GERÇEKTEN öldü. SpawnManager'a sayıyı düşür diyoruz!
            if (SpawnManager.instance != null)
            {
                SpawnManager.instance.EnemyDied();
            }

            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(WaitAndDeactivate(deathDelay));
            }
        }
    }

    private IEnumerator WaitAndDeactivate(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false); // Destroy YERİNE Havuz mantığı kullanıldı
    }

    public void Heal(float amount)
{
    currentHealth += amount;
    if (currentHealth > maxHealth) currentHealth = maxHealth;
    if (healthBar != null) healthBar.SetHealth(currentHealth);
}

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;

        // YENİ: Zombi havuzdan yeni dalga için çağrıldığında bedenini ve zekasını geri aç!
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        Enemy enemyScript = GetComponent<Enemy>();
        if (enemyScript != null) enemyScript.enabled = true;
    }

    // --- AŞAĞIDAKİLER SENİN MEVCUT KODLARIN ---

    public void RestartSceneWithDelay(float delay)
    {
        StartCoroutine(WaitAndRestart(delay));
    }

    private IEnumerator WaitAndRestart(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SelfDestroy()
    {
        Destroy(gameObject, 1.5f); 
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}