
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

    void Awake()
    {
        originalLines = lines;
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

        if (exitTarget != null)
        {
            while (Vector2.Distance(transform.position,
                   exitTarget.position) > 0.03f)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    exitTarget.position,
                    exitSpeed * Time.deltaTime
                );

                yield return null;
            }
        }

        gameObject.SetActive(false);

        if (playerToUnlock != null)
        {
            playerToUnlock.SetMovementLocked(false);
        }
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
            dialogueBox.nearTalk = null;
        }
    }
}
