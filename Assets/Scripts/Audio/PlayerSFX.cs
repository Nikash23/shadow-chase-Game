using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSFX : MonoBehaviour
{
    [SerializeField] private AudioClip footstepClip;
    [SerializeField] private AudioClip swingClip;
    [SerializeField] private float stepInterval = 0.35f;
    [SerializeField] private float minMoveSpeed = 0.5f;

    private Vector3 lastPos;
    private float stepTimer;

    private void Start()
    {
        lastPos = transform.position;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return; // no sounds while paused

        // speed is measured from the position change, so it does not depend on the movement script
        float speed = (transform.position - lastPos).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPos = transform.position;

        stepTimer -= Time.deltaTime;
        if (speed > minMoveSpeed && stepTimer <= 0f)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX2D(footstepClip, 0.8f);
            stepTimer = stepInterval;
        }

        if (Keyboard.current.fKey.wasPressedThisFrame && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX2D(swingClip);
    }
}
