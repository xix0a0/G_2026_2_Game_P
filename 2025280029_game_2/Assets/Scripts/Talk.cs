
using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;
    public string choice1;
    public string choice2;
    public UnityEvent onChoice1;
    public UnityEvent onChoice2;
    public GameObject prompt;
    public DialogueBox dialogueBox;

    public bool useAdreaHouseProgress = false;
    public DialogueLine[] linesAfterAdreaHouse;
    private DialogueLine[] originalLines;

    public UnityEvent onDialogueEnd;
    public GameObject npcToShow;
    public TopDownPlayer playerToPush;
    public Vector2 playerPushDirection = Vector2.down;
    public float pushDistance = 1f;
    public float pushDuration = 0.4f;

    public bool walkOutAfterDialogue = false;
    public Transform exitTarget;
    public float exitSpeed = 2f;
    public TopDownPlayer playerToUnlock;
    public Sprite[] backWalkSprites;
    public float walkFrameTime = 0.15f;

    private SpriteRenderer npcSpriteRenderer;
    private int walkFrameIndex = 0;
    private float walkFrameTimer = 0f;

    void Awake()
    {
        originalLines = lines;
        npcSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Say()
    {
        if (useAdreaHouseProgress)
        {
            if (StoryProgress.Instance != null &&
                StoryProgress.Instance.visitedAdreaHouse)
            {
                if (linesAfterAdreaHouse != null &&
                    linesAfterAdreaHouse.Length > 0)
                {
                    lines = linesAfterAdreaHouse;
                }
            }
            else
            {
                lines = originalLines;
            }
        }

        dialogueBox.Open(this);
    }

    public void ShowNpcAndPushPlayer()
    {
        if (StoryProgress.Instance == null ||
        !StoryProgress.Instance.visitedAdreaHouse)
        {
            return;
        }
        if (npcToShow != null)
        {
            npcToShow.SetActive(true);
        }

        if (playerToPush != null)
        {
            playerToPush.PushBack(
                playerPushDirection,
                pushDistance,
                pushDuration
            );
        }
    }

    public void ExitNpc()
    {
        if (walkOutAfterDialogue)
        {
            StartCoroutine(ExitNpcCoroutine());
        }
    }


    IEnumerator ExitNpcCoroutine()
    {
        if (playerToUnlock != null)
        {
            playerToUnlock.SetMovementLocked(true);
        }

        walkFrameIndex = 0;
        walkFrameTimer = 0f;

        if (exitTarget != null)
        {
            while (Vector2.Distance(transform.position,
                   exitTarget.position) > 0.03f)
            {
                // NPC를 집 안쪽으로 이동
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    exitTarget.position,
                    exitSpeed * Time.deltaTime
                );

                // 뒷모습 걷기 애니메이션
                if (npcSpriteRenderer != null &&
                    backWalkSprites != null &&
                    backWalkSprites.Length > 0)
                {
                    walkFrameTimer -= Time.deltaTime;

                    if (walkFrameTimer <= 0f)
                    {
                        walkFrameTimer = walkFrameTime;
                        walkFrameIndex++;

                        if (walkFrameIndex >= backWalkSprites.Length)
                        {
                            walkFrameIndex = 0;
                        }
                    }

                    npcSpriteRenderer.sprite =
                        backWalkSprites[walkFrameIndex];
                }

                yield return null;
            }
        }

        if (playerToUnlock != null)
        {
            playerToUnlock.SetMovementLocked(false);
        }

        gameObject.SetActive(false);
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(true);
            dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);
            if (dialogueBox.nearTalk == this)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}
