using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Ayarlar")]
    public float moveSpeed = 5f;
    public float recoilDecay = 15f; // YENİ: Geri tepmenin ne kadar sürede duracağını belirler (Yüksek = Hızlı durur)

    [Header("Bileşenler")]
    public Rigidbody2D rb;
    public Animator animator; 

    private Vector2 activeRecoil = Vector2.zero; // YENİ: Anlık geri tepme gücünü aklında tutar

    private void OnEnable()
    {
        Health.OnPlayerDeath += DisableMovement;
    }

    private void OnDisable()
    {
        Health.OnPlayerDeath -= DisableMovement;
    }

    private void DisableMovement()
    {
        this.enabled = false; 
        rb.linearVelocity = Vector2.zero; 
    }

    // YENİ EKLENDİ: Ateş etme kodumuzun bu koda "Geriye Git!" diyebilmesi için özel fonksiyon
    public void ApplyRecoil(Vector2 direction, float force)
    {
        activeRecoil = direction * force; // Geri tepme gücünü kaydet
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 movement = InputHandler.Instance.MoveInput;
        
        // 1. Geri tepmeyi her karede hızla sıfıra doğru erit (Sürtünme hissi verir)
        activeRecoil = Vector2.Lerp(activeRecoil, Vector2.zero, recoilDecay * Time.fixedDeltaTime);

        // 2. Oyuncunun WASD hareketi ile Silahın Geri Tepmesini BİRLEŞTİR!
        Vector2 totalMovement = (movement.normalized * moveSpeed) + activeRecoil;
        
        // 3. İkisinin toplamını uygula
        rb.MovePosition(rb.position + totalMovement * Time.fixedDeltaTime);

        if (animator != null)
        {
            animator.SetFloat("Speed", movement.magnitude);
        }
    }
}