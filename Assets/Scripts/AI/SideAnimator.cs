using UnityEngine;

public class SideAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite idleSprite;            // картинка, когда стоит
    [SerializeField] private string walkState = "Walk_Right";
    [SerializeField] private bool spritesFaceRight = true; // в листе враг смотрит вправо
    [SerializeField] private float animSpeed = 0.8f;
    [SerializeField] private float moveThreshold = 0.0005f;
    [SerializeField] private float stopDelay = 0.1f;

    private Vector3 lastPos;
    private float lastMoveTime = -10f;
    private bool facingRight = true;
    private bool playing;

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
            if (Mathf.Abs(delta.x) > moveThreshold * 0.5f)
                facingRight = delta.x > 0f;
        }

        // зеркалим картинку, а не объект (полоска здоровья не переворачивается)
        spriteRenderer.flipX = spritesFaceRight ? !facingRight : facingRight;

        bool moving = Time.time - lastMoveTime < stopDelay;

        if (moving)
        {
            if (!playing)
            {
                animator.enabled = true;
                animator.Play(walkState, 0, 0f);
                playing = true;
            }
            animator.speed = animSpeed;
        }
        else if (playing)
        {
            ShowIdle();
        }
    }

    private void ShowIdle()
    {
        animator.enabled = false;
        playing = false;
        if (idleSprite != null) spriteRenderer.sprite = idleSprite;
    }
}