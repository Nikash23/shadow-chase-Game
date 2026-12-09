using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite idleSprite;          // картинка, когда стоит
    [SerializeField] private float animSpeed = 0.6f;     // скорость шага
    [SerializeField] private float moveThreshold = 0.0005f;
    [SerializeField] private float stopDelay = 0.1f;

    private Vector3 lastPos;
    private float lastMoveTime = -10f;
    private string dir = "Down";
    private string currentState = "";

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        lastPos = transform.position;
        ShowIdle();
    }

    private void LateUpdate()
    {
        Vector2 delta = transform.position - lastPos;
        lastPos = transform.position;

        if (delta.magnitude > moveThreshold)
        {
            lastMoveTime = Time.time;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                dir = delta.x > 0 ? "Right" : "Left";
            else
                dir = delta.y > 0 ? "Up" : "Down";
        }

        bool moving = Time.time - lastMoveTime < stopDelay;

        if (moving)
        {
            string state = "Walk_" + dir;
            if (!animator.enabled)
            {
                animator.enabled = true;
                currentState = "";
            }
            if (state != currentState)
            {
                animator.Play(state, 0, 0f);
                currentState = state;
            }
            animator.speed = animSpeed;
        }
        else if (animator.enabled)
        {
            ShowIdle();
        }
    }

    private void ShowIdle()
    {
        animator.enabled = false;      // выключаем анимацию, пока стоим
        currentState = "";
        if (idleSprite != null) spriteRenderer.sprite = idleSprite;
    }
}