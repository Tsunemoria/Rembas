using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance { get; private set; }

    private PlayerInput controls;
    public Vector2 MoveInput { get; private set; }
    public Vector2 MousePosition { get; private set; }
    public bool FireInput { get; private set; }
    
    // YENİ EKLENEN DEĞİŞKENLER
    public bool NextWeaponInput { get; private set; }
    public bool PreviousWeaponInput { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

        controls = new PlayerInput();
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    void Update()
    {
        MoveInput = controls.Player.Move.ReadValue<Vector2>();
        MousePosition = Mouse.current.position.ReadValue();
        FireInput = controls.Player.Fire.IsPressed();

        // YENİ EKLENEN OKUMALAR:
        // Sadece o karede (frame) tuşa basıldıysa true döner, basılı tutulursa false olur.
        NextWeaponInput = controls.Player.NextWeapon.WasPressedThisFrame();
        PreviousWeaponInput = controls.Player.PreviousWeapon.WasPressedThisFrame();
    }
}