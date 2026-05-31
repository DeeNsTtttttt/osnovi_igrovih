using UnityEngine;

public class NarrativeUI : MonoBehaviour
{
    public static NarrativeUI Instance { get; private set; }

    private enum WindowMode
    {
        None,
        Note,
        Inventory,
        Dialogue
    }

    private WindowMode mode;
    private NoteData currentNote;
    private NPC currentNpc;
    private string prompt;
    private string questText;
    private string toast;
    private float toastUntil;
    private string dialogueName;
    private string dialogueLine;
    private string answerA;
    private string answerB;
    private bool dialogueAnswered;

    private ExplorerController playerController;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        playerController = FindFirstObjectByType<ExplorerController>();
    }

    private void Update()
    {
        if (mode != WindowMode.None && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseWindow();
        }
    }

    public void SetPrompt(string value)
    {
        prompt = value;
    }

    public void ClearPrompt()
    {
        prompt = string.Empty;
    }

    public void SetQuestText(string value)
    {
        questText = value;
    }

    public void ShowToast(string value)
    {
        toast = value;
        toastUntil = Time.unscaledTime + 3f;
    }

    public void ShowNote(NoteData note)
    {
        currentNote = note;
        OpenWindow(WindowMode.Note);
    }

    public void ToggleInventory()
    {
        if (mode == WindowMode.Inventory)
        {
            CloseWindow();
        }
        else
        {
            OpenWindow(WindowMode.Inventory);
        }
    }

    public void ShowDialogue(NPC npc, string npcName, string line, string firstAnswer, string secondAnswer)
    {
        currentNpc = npc;
        dialogueName = npcName;
        dialogueLine = line;
        answerA = firstAnswer;
        answerB = secondAnswer;
        dialogueAnswered = false;
        OpenWindow(WindowMode.Dialogue);
    }

    private void OpenWindow(WindowMode newMode)
    {
        mode = newMode;
        Time.timeScale = 0f;
        playerController?.SetControlLocked(true);
    }

    private void CloseWindow()
    {
        mode = WindowMode.None;
        Time.timeScale = 1f;
        playerController?.SetControlLocked(false);
    }

    private void OnGUI()
    {
        DrawHud();

        if (mode == WindowMode.Note)
        {
            DrawNoteWindow();
        }
        else if (mode == WindowMode.Inventory)
        {
            DrawInventoryWindow();
        }
        else if (mode == WindowMode.Dialogue)
        {
            DrawDialogueWindow();
        }
    }

    private void DrawHud()
    {
        GUIStyle label = MakeLabel(18, TextAnchor.UpperLeft, Color.white);
        GUI.Label(new Rect(18, 18, Screen.width - 36, 30), questText ?? string.Empty, label);

        if (!string.IsNullOrEmpty(prompt) && mode == WindowMode.None)
        {
            GUIStyle promptStyle = MakeLabel(22, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.2f));
            GUI.Label(new Rect(Screen.width / 2f - 220f, Screen.height - 90f, 440f, 42f), prompt, promptStyle);
        }

        if (Time.unscaledTime < toastUntil && !string.IsNullOrEmpty(toast))
        {
            GUIStyle toastStyle = MakeLabel(18, TextAnchor.MiddleCenter, Color.white);
            GUI.Box(new Rect(Screen.width / 2f - 260f, 58f, 520f, 42f), string.Empty);
            GUI.Label(new Rect(Screen.width / 2f - 250f, 64f, 500f, 32f), toast, toastStyle);
        }

        GUIStyle hintStyle = MakeLabel(15, TextAnchor.UpperLeft, new Color(0.85f, 0.85f, 0.85f));
        GUI.Label(new Rect(18, Screen.height - 58f, 460f, 40f), "E - взаимодействие | I - инвентарь | Esc - закрыть окно", hintStyle);
    }

    private void DrawNoteWindow()
    {
        DrawModal("Записка", currentNote != null ? currentNote.title : "Без названия", currentNote != null ? currentNote.content : string.Empty);
    }

    private void DrawInventoryWindow()
    {
        Rect rect = CenterRect(620, 420);
        GUI.Box(rect, "Инвентарь записок");
        GUIStyle itemStyle = MakeLabel(17, TextAnchor.MiddleLeft, Color.white);

        var notes = Inventory.Instance != null ? Inventory.Instance.Notes : null;
        if (notes == null || notes.Count == 0)
        {
            GUI.Label(new Rect(rect.x + 28, rect.y + 62, rect.width - 56, 32), "Записок пока нет.", itemStyle);
        }
        else
        {
            for (int i = 0; i < notes.Count; i++)
            {
                Rect buttonRect = new Rect(rect.x + 28, rect.y + 58 + i * 42, rect.width - 56, 34);
                if (GUI.Button(buttonRect, notes[i].title))
                {
                    currentNote = notes[i];
                    mode = WindowMode.Note;
                }
            }
        }

        if (GUI.Button(new Rect(rect.x + rect.width - 128, rect.y + rect.height - 48, 100, 30), "Закрыть"))
        {
            CloseWindow();
        }
    }

    private void DrawDialogueWindow()
    {
        Rect rect = CenterRect(680, 360);
        GUI.Box(rect, "Диалог");

        GUIStyle nameStyle = MakeLabel(22, TextAnchor.UpperLeft, new Color(1f, 0.9f, 0.45f));
        GUIStyle lineStyle = MakeLabel(18, TextAnchor.UpperLeft, Color.white);

        GUI.Label(new Rect(rect.x + 28, rect.y + 42, rect.width - 56, 30), dialogueName, nameStyle);
        GUI.Label(new Rect(rect.x + 28, rect.y + 82, rect.width - 56, 92), dialogueLine, lineStyle);

        if (!dialogueAnswered)
        {
            if (GUI.Button(new Rect(rect.x + 28, rect.y + 198, rect.width - 56, 38), answerA))
            {
                dialogueLine = currentNpc != null ? currentNpc.SelectAnswer(0) : string.Empty;
                dialogueAnswered = true;
            }

            if (GUI.Button(new Rect(rect.x + 28, rect.y + 244, rect.width - 56, 38), answerB))
            {
                dialogueLine = currentNpc != null ? currentNpc.SelectAnswer(1) : string.Empty;
                dialogueAnswered = true;
            }
        }
        else if (GUI.Button(new Rect(rect.x + rect.width - 128, rect.y + rect.height - 48, 100, 30), "Закрыть"))
        {
            CloseWindow();
        }
    }

    private void DrawModal(string header, string title, string content)
    {
        Rect rect = CenterRect(650, 420);
        GUI.Box(rect, header);

        GUIStyle titleStyle = MakeLabel(23, TextAnchor.UpperLeft, new Color(1f, 0.9f, 0.45f));
        GUIStyle contentStyle = MakeLabel(18, TextAnchor.UpperLeft, Color.white);
        contentStyle.wordWrap = true;

        GUI.Label(new Rect(rect.x + 28, rect.y + 44, rect.width - 56, 36), title, titleStyle);
        GUI.Label(new Rect(rect.x + 28, rect.y + 92, rect.width - 56, rect.height - 154), content, contentStyle);

        if (GUI.Button(new Rect(rect.x + rect.width - 128, rect.y + rect.height - 48, 100, 30), "Закрыть"))
        {
            CloseWindow();
        }
    }

    private Rect CenterRect(float width, float height)
    {
        return new Rect(Screen.width / 2f - width / 2f, Screen.height / 2f - height / 2f, width, height);
    }

    private GUIStyle MakeLabel(int size, TextAnchor alignment, Color color)
    {
        return new GUIStyle(GUI.skin.label)
        {
            fontSize = size,
            alignment = alignment,
            normal = { textColor = color },
            wordWrap = true
        };
    }
}
