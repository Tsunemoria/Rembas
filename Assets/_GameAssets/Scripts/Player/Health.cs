using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Görsel & Animasyon")]
    public Animator animator; 
    public SpriteRenderer spriteRenderer; 
    public bool hasHitAnimation = true;   

    // --- İŞTE EKSİK OLAN SATIR BURASIYDI ---
    [Header("Ölüm Ayarları")]
    public float deathDelay = 5f; // Gecikme süresi (Inspector'dan değişebilir)
    // ---------------------------------------

    [Header("Olaylar")]
    public UnityEvent onDie;

    public static event Action OnPlayerDeath;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        
        Debug.Log(gameObject.name + " hasar aldı! Kalan: " + currentHealth);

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
        onDie.Invoke(); 

        if (gameObject.CompareTag("Player"))
        {
            gameObject.tag = "Untagged"; 
            
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            
            // YENİ EKLENDİ: Fişeği ateşle! (OnPlayerDeath'i dinleyen herkese haber yolla)
            OnPlayerDeath?.Invoke(); 

            RestartSceneWithDelay(deathDelay);
        }
    }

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

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }
}
