using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;


public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    // Profesyonel dokunuş: Ölünce ne olacağını Unity içinden seçebileceğiz
    public UnityEvent onDie; 

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log(gameObject.name + " hasar aldı! Kalan: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        onDie.Invoke(); // "Ben öldüm, üzerime ne tanımlandıysa onu yap" der.
    }

    public void SelfDestroy()
{
    Destroy(gameObject);
}

public void RestartScene()
{
    // Mevcut aktif sahneyi bul ve yeniden yükle
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}

// Object Pooling için canı sıfırlama fonksiyonu
    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }

}
