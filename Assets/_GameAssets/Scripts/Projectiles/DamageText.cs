using UnityEngine;
using TMPro; // TextMeshPro kütüphanesi

public class DamageText : MonoBehaviour
{
    // YENİ: Hem 3D hem de UI TextMeshPro'yu kapsayan "TMP_Text" kullanıyoruz!
    private TMP_Text textMesh; 
    
    [Header("Animasyon Ayarları")]
    public float lifetime = 0.8f; 
    public float floatSpeed = 2.5f; 
    
    private float timer;
    private Color originalColor;

    void Awake()
    {
        // YENİ: Kendi üstündeki veya altındaki (çocuklarındaki) text'i otomatik bul!
        textMesh = GetComponentInChildren<TMP_Text>(); 

        if (textMesh != null)
        {
            originalColor = textMesh.color;
        }
        else
        {
            Debug.LogError("DİKKAT: DamageText_Prefab üzerinde TextMeshPro bileşeni yok!");
        }
    }

    public void Setup(int damageAmount)
    {
        if (textMesh == null) return; 

        textMesh.text = damageAmount.ToString();
        textMesh.color = originalColor; 
        timer = lifetime;
        
        // --- YENİ VE KESİN ÇÖZÜM BURADA ---
        // Yazıyı zombinin X ve Y konumunda hafif rastgele dağıtıyoruz, 
        // ama Z eksenini kesinlikle -1 yapıyoruz ki arkaplanın ve zombinin ÖNÜNE geçsin!
        Vector3 currentPos = transform.position;
        currentPos.x += Random.Range(-0.5f, 0.5f);
        currentPos.y += Random.Range(0f, 0.5f);
        currentPos.z = -1f; 
        
        transform.position = currentPos;
    }

    void Update()
    {
        if (textMesh == null) return;

        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        timer -= Time.deltaTime;
        float alpha = timer / lifetime; 
        textMesh.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

        if (timer <= 0)
        {
            gameObject.SetActive(false); 
        }
    }
}