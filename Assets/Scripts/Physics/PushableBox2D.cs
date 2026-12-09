using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PushableBox2D : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 2f;
    private Rigidbody2D rb;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }
}
