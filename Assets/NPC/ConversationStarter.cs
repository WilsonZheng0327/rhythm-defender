using UnityEngine;
using DialogueEditor;
using System.Collections;

public class ConversationStarter : MonoBehaviour
{
    [Header("Interaction Indicator")]
    [SerializeField] private GameObject indicatorObject;
    [SerializeField] private float heightOffset = 0.5f;
    [SerializeField] private float bobAmount = 0.05f;
    [SerializeField] private float bobSpeed = 2.0f;

    public string npcName;
    private bool playerInRange = false;
    private bool hasStartedConversation = false;
    private Vector3 initialPosition;

    private Animator animator;

    private void Awake()
    {
        if (string.IsNullOrEmpty(npcName))
            npcName = gameObject.name;

        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (indicatorObject != null)
        {
            indicatorObject.SetActive(false);
            initialPosition = new Vector3(0, heightOffset, 0);
            indicatorObject.transform.localPosition = initialPosition;
        }

        if (SceneTransitionManager.returningFromScene && SceneTransitionManager.targetNpcId == npcName)
        {
            SceneTransitionManager.returningFromScene = false;
            SceneTransitionManager.targetNpcId = "";
            Invoke(nameof(ForceStartConversation), 0.5f);
        }
    }

    private void Update()
    {
        if (!QuestManager.Instance.IsNPCUnlocked(npcName)) return;

        if (playerInRange && Input.GetKeyDown(KeyCode.F) && !hasStartedConversation)
        {
            StartConversation();
        }

        if (playerInRange && Input.GetKeyDown(KeyCode.P))
        {
            int stage = QuestManager.Instance.GetQuestStage(npcName);
            Debug.Log($"[ConversationStarter] Current stage for {npcName}: {stage}");
        }

        if (playerInRange && indicatorObject != null)
        {
            if (!indicatorObject.activeSelf)
                indicatorObject.SetActive(true);

            float newY = heightOffset + Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            indicatorObject.transform.localPosition = new Vector3(0, newY, 0);
        }
        else if (indicatorObject != null && indicatorObject.activeSelf)
        {
            indicatorObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void StartConversation()
    {
        if (!hasStartedConversation)
        {
            hasStartedConversation = true;

            var conversation = QuestManager.Instance.GetConversationForNPC(npcName);
            if (conversation == null)
            {
                Debug.LogWarning($"[ConversationStarter] No conversation found for {npcName}.");
                hasStartedConversation = false;
                return;
            }

            ConversationManager.OnConversationEnded += ConversationEnded;
            ConversationManager.Instance.StartConversation(conversation);
        }
    }

    private void ForceStartConversation()
    {
        if (!hasStartedConversation)
        {
            hasStartedConversation = true;

            var conversation = QuestManager.Instance.GetConversationForNPC(npcName);
            if (conversation == null)
            {
                Debug.LogWarning($"[ConversationStarter] No conversation found for {npcName}.");
                hasStartedConversation = false;
                return;
            }

            ConversationManager.OnConversationEnded += ConversationEnded;
            ConversationManager.Instance.StartConversation(conversation);
        }
    }

    public void ConversationEnded()
    {
        hasStartedConversation = false;
        ConversationManager.OnConversationEnded -= ConversationEnded;

        Debug.Log($"[ConversationStarter] Conversation ended for {npcName}.");

        if (npcName == "Huntress" && QuestManager.Instance.GetQuestStage(npcName) == 3)
        {
            if (animator != null)
            {
                animator.Play("boros_death");
                StartCoroutine(HideAfterDelay(2f));
            }
        }
        else if (npcName == "Ainz" && QuestManager.Instance.GetQuestStage(npcName) == 5)
        {
            Debug.Log("[ConversationStarter] Ainz quest stage is 5, playing death animation.");

            if (animator != null)
            {
                animator.Play("ainz_death");
                Debug.Log("[ConversationStarter] animator.Play('ainz_death') called for Ainz!");
                StartCoroutine(HideAfterDelay(2f));
            }
            else
            {
                Debug.LogWarning("[ConversationStarter] Animator not found for Ainz.");
            }
        }
    }

    private IEnumerator HideAfterDelay(float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.HideNPC(npcName);
        }

    }
}
