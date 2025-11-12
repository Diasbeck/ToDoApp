namespace ToDoApp;

public class Note
{
    public int Id { get; set; }
    public string Text { get; set; }

    public Note(int id, string text)
    {
        Id = id;
        Text = text;
    }

    public Note() {}
}