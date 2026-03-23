using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    // Dışarıdan erişim için statik referans
    public static InputHandler Instance { get; private set; }

    private PlayerInput controls;
    public Vector2 MoveInput { get; private set; }
    public Vector2 MousePosition { get; private set; }
    public bool FireInput { get; private set; }

    private void Awake()
    {
        // Singleton Kontrolü
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        
        // Sahne değiştiğinde silinmesini istemiyorsan:
        // DontDestroyOnLoad(gameObject);

        controls = new PlayerInput();
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    void Update()
    {
        MoveInput = controls.Player.Move.ReadValue<Vector2>();
        MousePosition = Mouse.current.position.ReadValue();
        FireInput = controls.Player.Fire.IsPressed();
    }
}
