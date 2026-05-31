using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [SerializeField] private int totalNotes = 3;
    [SerializeField] private bool requireNpcDialogue = true;
    [SerializeField] private GameObject exitDoor;

    private int notesCollected;
    private bool talkedToNpc;
    private bool questCompleted;

    public int NotesCollected => notesCollected;
    public int TotalNotes => totalNotes;
    public bool TalkedToNpc => talkedToNpc;
    public bool QuestCompleted => questCompleted;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateQuestUI();
    }

    public void NoteCollected(string noteTitle)
    {
        notesCollected++;
        NarrativeUI.Instance?.ShowToast($"Найдена записка: {noteTitle}");
        UpdateQuestUI();
        CheckCompletion();
    }

    public void NPCTalked()
    {
        talkedToNpc = true;
        UpdateQuestUI();
        CheckCompletion();
    }

    private void CheckCompletion()
    {
        bool notesDone = notesCollected >= totalNotes;
        bool dialogueDone = !requireNpcDialogue || talkedToNpc;

        if (questCompleted || !notesDone || !dialogueDone)
        {
            return;
        }

        questCompleted = true;
        if (exitDoor != null)
        {
            exitDoor.SetActive(false);
        }

        NarrativeUI.Instance?.ShowToast("Квест выполнен: выход открыт.");
        UpdateQuestUI();
    }

    private void UpdateQuestUI()
    {
        NarrativeUI.Instance?.SetQuestText(GetQuestText());
    }

    private string GetQuestText()
    {
        string dialogueStatus = requireNpcDialogue ? (talkedToNpc ? "поговорить с NPC: выполнено" : "поговорить с NPC: не выполнено") : "диалог не требуется";
        string exitStatus = questCompleted ? "Выход открыт" : "Выход закрыт";
        return $"Квест: собрать записки {notesCollected}/{totalNotes}; {dialogueStatus}. {exitStatus}.";
    }
}
