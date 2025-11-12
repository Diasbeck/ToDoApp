namespace ToDoApp;

public class Notebook
{
    public List<Note> Notes { get; set; }
    

    public Notebook(List<Note> notes)
    {
        Notes = notes;
    }

    public void AddNote(string text)
    {
        int newId = Notes.Count + 1;
        Notes.Add(new Note(newId, text));
    }

    public void RemoveNote(Note note)
    {
        Notes.Remove(note);
        for (int i = 0; i < Notes.Count; i++)
        {
            Notes[i].Id = i + 1;
        }
    }

    public void DisplayNotes()
    {
        if (Notes.Count == 0)
        {
            Console.WriteLine("Заметок нет");
        }
        else
        {
            foreach (var note in Notes)
            {
                Console.WriteLine($"{note.Id} : {note.Text}");
            }
        }
       
    }

    public Note? FindNoteById(int id)
    {
        foreach (var note in Notes)
        {
            if (note.Id == id)
            {
                return note;
            }
            
        }
        return null;
    }

    public void ChangeNote(Note note, string noteText)
    {
        note.Text = noteText;
    }
}