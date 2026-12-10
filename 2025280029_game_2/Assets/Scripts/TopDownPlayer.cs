
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TopDownPlayer : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float frameTime = 0.15f;
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    private Vector2 moveInput;
    private Vector2 facingDir = Vector2.down;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;

    public DialogueBox dialogueBox;
    public bool movementLocked = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        if (moveInput != Vector2.zero)
        {
            facingDir = moveInput;
        }
    }

    void Update()
    {
        if (dialogueBox.isOpen || movementLocked)
        {
            moveInput = Vector2.zero;
        }

        rb.linearVelocity = moveInput * moveSpeed;

        if (facingDir.y > 0)
        {
            currentSprites = upSprites;
        }
        else if (facingDir.y < 0)
        {
            currentSprites = downSprites;
        }
        else if (facingDir.x < 0)
        {
            currentSprites = leftSprites;
        }
        else
        {
            currentSprites = rightSprites;
        }

        if (moveInput != Vector2.zero)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex += 1;

                if (frameIndex >= currentSprites.Length)
                {
                    frameIndex = 0;
                }
            }
        }
        else
        {
            frameIndex = 0;
        }

        sr.sprite = currentSprites[frameIndex];
    }

    public void PushBack(Vector2 direction, float distance, float duration)
    {
        StartCoroutine(PushBackCoroutine(direction, distance, duration));
    }

    IEnumerator PushBackCoroutine(Vector2 direction, float distance, float duration)
    {
        movementLocked = true;
        moveInput = Vector2.zero;

        Vector2 startPosition = rb.position;
        Vector2 targetPosition = startPosition + direction.normalized * distance;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Vector2 newPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                Mathf.Clamp01(elapsed / duration)
            );

            rb.MovePosition(newPosition);

            yield return new WaitForFixedUpdate();
        }

        rb.MovePosition(targetPosition);
        rb.linearVelocity = Vector2.zero;

        movementLocked = false;
    }

    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;

        if (locked)
        {
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }
    }
}
