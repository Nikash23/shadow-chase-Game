using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Hangs on Player (this REPLACES the text of your existing PlayerController script).
// New: stamina. Running (Shift) drains stamina; when it is empty the fairy walks until it refills.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 25f;

    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float drainPerSecond = 30f;   // while running
    [SerializeField] private float regenPerSecond = 20f;   // while not running
    [SerializeField] private float regenDelay = 0.6f;      // pause before refilling starts
    [SerializeField] private float minStaminaToRun = 15f;  // after running out, need this much to run again
    [SerializeField] private Slider staminaBar;

    public float RunSpeed { get => runSpeed; set => runSpeed = value; }
    public float MaxStamina => maxStamina;

    private Rigidbody2D rb;
    private PlayerControls controls;
    private Vector2 moveInput;
    private bool isRunning;
    private Vector2 currentVelocity;

    private float stamina;
    private float regenTimer;
    private bool exhausted;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controls = new PlayerControls();

        // performed - value changed, canceled - keys released
        controls.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;

        controls.Gameplay.Run.performed += ctx => isRunning = true;
        controls.Gameplay.Run.canceled += ctx => isRunning = false;

        stamina = maxStamina;
        UpdateStaminaBar();
    }

    private void OnEnable() => controls.Gameplay.Enable();
    private void OnDisable() => controls.Gameplay.Disable();

    private void Update()
    {
        UpdateStaminaBar();
    }

    private void FixedUpdate()
    {
        bool moving = moveInput.sqrMagnitude > 0.01f;
        bool runningNow = isRunning && moving && !exhausted;

        if (runningNow)
        {
            stamina -= drainPerSecond * Time.fixedDeltaTime;
            regenTimer = regenDelay;
            if (stamina <= 0f)
            {
                stamina = 0f;
                exhausted = true;
            }
        }
        else
        {
            regenTimer -= Time.fixedDeltaTime;
            if (regenTimer <= 0f)
                stamina = Mathf.Min(maxStamina, stamina + regenPerSecond * Time.fixedDeltaTime);
            if (exhausted && stamina >= minStaminaToRun)
                exhausted = false;
        }

        float speed = runningNow ? runSpeed : walkSpeed;
        Vector2 target = moveInput.normalized * speed;
        float rate = moving ? acceleration : deceleration;

        currentVelocity = Vector2.MoveTowards(currentVelocity, target, rate * Time.fixedDeltaTime);
        rb.linearVelocity = currentVelocity;
    }

    // Called by UpgradeMenu: bigger stamina and a full refill
    public void SetMaxStamina(float value)
    {
        maxStamina = value;
        stamina = maxStamina;
        exhausted = false;
        UpdateStaminaBar();
    }

    private void UpdateStaminaBar()
    {
        if (staminaBar == null) return;
        staminaBar.maxValue = maxStamina;
        staminaBar.value = stamina;
    }
}
