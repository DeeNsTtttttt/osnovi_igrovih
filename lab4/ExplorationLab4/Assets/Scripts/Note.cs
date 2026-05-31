using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Note : MonoBehaviour
{
    [Header("Note Data")]
    [SerializeField] private string noteTitle = "Записка";
    [SerializeField] [TextArea(3, 10)] private string noteContent = "Текст записки...";

    private bool playerInRange;
    private bool collected;
    private InteractableHighlight highlight;

    private void Awake()
    {
        highlight = GetComponent<InteractableHighlight>();
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        if (playerInRange && !collected && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other) || collected)
        {
            return;
        }

        playerInRange = true;
        highlight?.SetHighlighted(true);
        NarrativeUI.Instance?.SetPrompt($"E - прочитать: {noteTitle}");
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

    private void Interact()
    {
        collected = true;
        NoteData note = new NoteData(noteTitle, noteContent);

        Inventory.Instance?.AddNote(note);
        QuestManager.Instance?.NoteCollected(noteTitle);
        NarrativeUI.Instance?.ShowNote(note);
        NarrativeUI.Instance?.ClearPrompt();
        highlight?.SetHighlighted(false);

        gameObject.SetActive(false);
    }

    private bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<ExplorerController>() != null;
    }
}
