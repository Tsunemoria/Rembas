using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Ayarlar")]
    public float moveSpeed = 5f;

    [Header("Bileşenler")]
    public Rigidbody2D rb;
    public Animator animator; // YENİ EKLENDİ: Karakterin animasyon kontrolcüsü

    private void OnEnable()
    {
        Health.OnPlayerDeath += DisableMovement;
    }

    // YENİ EKLENDİ: Obje kapanırsa dinlemeyi bırak (Hafıza dostu kod)
    private void OnDisable()
    {
        Health.OnPlayerDeath -= DisableMovement;
    }

    // YENİ EKLENDİ: Fişek atıldığında çalışacak fonksiyon
    private void DisableMovement()
    {
        this.enabled = false; // Scripti kapatır, WASD okumayı anında keser!
        rb.linearVelocity = Vector2.zero; // Varsa son kalan itme gücünü sıfırlar
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Singleton üzerinden veriye doğrudan erişim
        Vector2 movement = InputHandler.Instance.MoveInput;
        
        // Sadece pozisyonu güncelliyoruz, artık rotasyona (açıya) dokunmuyoruz
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);

        // YENİ EKLENDİ: Hareket vektörünün uzunluğunu (0 veya 1 olur) Animator'a "Speed" olarak gönderiyoruz
        if (animator != null)
        {
            animator.SetFloat("Speed", movement.magnitude);
        }
    }
}