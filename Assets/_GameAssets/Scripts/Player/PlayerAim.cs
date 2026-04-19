using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [Header("Referanslar")]
    public Transform weaponPivot;        
    public SpriteRenderer bodyRenderer;  
    public SpriteRenderer weaponRenderer; 

    [Header("Derinlik Ayarları")]
    [Range(10, 180)] public float behindArcAngle = 90f; 

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main; 
    }

    // YENİ EKLENDİ: Ölüm olayını dinlemeye başla
    private void OnEnable()
    {
        Health.OnPlayerDeath += HandleDeath;
    }

    // YENİ EKLENDİ: Dinlemeyi bırak
    private void OnDisable()
    {
        Health.OnPlayerDeath -= HandleDeath;
    }

    // YENİ EKLENDİ: Fişek atıldığında silahı gizle ve scripti kapat
    private void HandleDeath()
    {
        if (weaponRenderer != null)
        {
            weaponRenderer.enabled = false; // Silah görselini gizle
        }
        this.enabled = false; // Update fonksiyonunun (nişan alma) çalışmasını durdur
    }

    void Update()
    {
        AimTowardsMouse();
    }

    private void AimTowardsMouse()
    {
        // ... (Eski kodların aynen kalıyor)
        Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(InputHandler.Instance.MousePosition);
        mouseWorldPosition.z = 0f;

        Vector3 aimDirection = (mouseWorldPosition - weaponPivot.position).normalized;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        weaponPivot.eulerAngles = new Vector3(0, 0, angle);

        if (angle > 90 || angle < -90)
        {
            bodyRenderer.flipX = true;
            weaponRenderer.flipY = true;
        }
        else 
        {
            bodyRenderer.flipX = false;
            weaponRenderer.flipY = false;
        }

        float halfArc = behindArcAngle / 2f;
        float startAngle = 90f - halfArc;
        float endAngle = 90f + halfArc;

        if (angle > startAngle && angle < endAngle)
        {
            weaponRenderer.sortingOrder = bodyRenderer.sortingOrder - 1; 
        }
        else 
        {
            weaponRenderer.sortingOrder = bodyRenderer.sortingOrder + 1; 
        }
    }
}