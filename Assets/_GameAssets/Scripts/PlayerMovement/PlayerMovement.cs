using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Ayarlar")]
    public float moveSpeed = 5f;

    [Header("Bileşenler")]
    public Rigidbody2D rb;
    public Camera mainCam;

    void FixedUpdate()
    {
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        // Singleton üzerinden veriye doğrudan erişim
        Vector2 movement = InputHandler.Instance.MoveInput;
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    private void HandleRotation()
    {
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(InputHandler.Instance.MousePosition);
        
        Vector2 lookDir = (Vector2)mouseWorldPos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        
        rb.rotation = angle;
    }
}
