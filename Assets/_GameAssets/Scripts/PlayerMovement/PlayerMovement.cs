using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Ayarlar")]
    public float moveSpeed = 5f;

    [Header("Bileşenler")]
    public Rigidbody2D rb;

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
    }
}
