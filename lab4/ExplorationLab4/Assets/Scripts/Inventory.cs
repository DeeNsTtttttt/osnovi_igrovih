using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    private readonly List<NoteData> notes = new List<NoteData>();

    public IReadOnlyList<NoteData> Notes => notes;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            NarrativeUI.Instance?.ToggleInventory();
        }
    }

    public void AddNote(NoteData note)
    {
        if (note == null || HasNote(note.title))
        {
            return;
        }

        notes.Add(note);
        NarrativeUI.Instance?.ShowToast($"Записка добавлена в инвентарь: {note.title}");
    }

    private bool HasNote(string title)
    {
        foreach (NoteData note in notes)
        {
            if (note.title == title)
            {
                return true;
            }
        }

        return false;
    }
}
