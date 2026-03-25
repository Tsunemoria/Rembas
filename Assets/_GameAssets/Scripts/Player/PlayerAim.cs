using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [Header("Referanslar")]
    public Transform weaponPivot;        
    public SpriteRenderer bodyRenderer;  
    public SpriteRenderer weaponRenderer; 

    [Header("Derinlik Ayarları")]
    // Tam yukarı (90 derece) merkezli, silahın arkaya geçeceği yayın genişliği
    // Örneğin 90 yaparsak, (90-45) ile (90+45) arası yani 45 ile 135 arası arkaya geçer.
    [Tooltip("Dar bir açı için 90 veya 60 yapmayı dene.")]
    [Range(10, 180)] public float behindArcAngle = 90f; 

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main; 
    }

    void Update()
    {
        AimTowardsMouse();
    }

    private void AimTowardsMouse()
    {
        Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(InputHandler.Instance.MousePosition);
        mouseWorldPosition.z = 0f;

        Vector3 aimDirection = (mouseWorldPosition - weaponPivot.position).normalized;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        weaponPivot.eulerAngles = new Vector3(0, 0, angle);

        // 1. Sağ/Sol (Flip) Kontrolü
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

        // 2. GÜNCELLENEN: Daraltılmış Dinamik Derinlik Kontrolü
        
        // Hesaplama: 90 derecenin sağına ve soluna yayın yarısı kadar açı ekle/çıkar
        float halfArc = behindArcAngle / 2f;
        float startAngle = 90f - halfArc;
        float endAngle = 90f + halfArc;

        // Açı bu dar aralıktaysa (Yani fare tam yukarılara yakınsa)
        if (angle > startAngle && angle < endAngle)
        {
            // Silahı bedenin arkasına at
            weaponRenderer.sortingOrder = bodyRenderer.sortingOrder - 1; 
        }
        else // Diğer tüm durumlarda (Sağ-Yukarı, Sol-Yukarı, Aşağılar vs.)
        {
            // Silahı bedenin önüne al
            weaponRenderer.sortingOrder = bodyRenderer.sortingOrder + 1; 
        }
    }
}