using UnityEngine;

[RequireComponent(typeof(Collider))]
public class NPC : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private string npcName = "Хранитель";
    [SerializeField] [TextArea(2, 5)] private string greeting = "Ты нашел записи? В них спрятана история этого места.";
    [SerializeField] private string firstAnswer = "Я соберу все записки.";
    [SerializeField] private string secondAnswer = "Что мне делать дальше?";
    [SerializeField] [TextArea(2, 5)] private string firstReaction = "Тогда возвращайся, когда история будет полной.";
    [SerializeField] [TextArea(2, 5)] private string secondReaction = "Ищи светящиеся страницы. Они подскажут, почему дверь закрыта.";

    private bool playerInRange;
    private InteractableHighlight highlight;

    private void Awake()
    {
        highlight = GetComponent<InteractableHighlight>();
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            NarrativeUI.Instance?.ShowDialogue(this, npcName, greeting, firstAnswer, secondAnswer);
            QuestManager.Instance?.NPCTalked();
            NarrativeUI.Instance?.ClearPrompt();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other))
        {
            return;
        }

        playerInRange = true;
        highlight?.SetHighlighted(true);
        NarrativeUI.Instance?.SetPrompt($"E - поговорить: {npcName}");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other))
        {
            return;
        }

        playerInRange = false;
        highlight?.SetHighlighted(false);
        NarrativeUI.Instance?.ClearPrompt();
    }

    public string SelectAnswer(int index)
    {
        return index == 0 ? firstReaction : secondReaction;
    }

    private bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<ExplorerController>() != null;
    }
}
