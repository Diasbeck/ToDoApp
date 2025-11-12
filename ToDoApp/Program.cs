using ToDoApp;


List<Note> notes = new List<Note>();
Notebook notebook = new Notebook(notes);



while (true)
{
    Console.WriteLine("1 добавить заметку, 2 удалить заметку, 3 показать заметки, 4 Изменить заметку, 5 выйти");
    string inputChoice = Console.ReadLine()!;
    switch (inputChoice)
    {
        case "1" :
            Console.WriteLine("Введите заметку");
            string input = Console.ReadLine()!;
            notebook.AddNote(input);
            Console.WriteLine("Заметка добавлена!");
            break;
        case "2" :
            Console.WriteLine("Введите ID заметки");
            int intInput = int.Parse(Console.ReadLine()!);
            Note? foundId = notebook.FindNoteById(intInput);
            if (foundId != null)
            {
                notebook.RemoveNote(foundId);
                Console.WriteLine("Заметка удалена!");
            }
            else
            {
                Console.WriteLine("Данный ID не был найден");
            }
            
            break;
        case "3" :
            Console.WriteLine("Выводим заметки на экран");
            notebook.DisplayNotes();
            break;
        case "4" :
            Console.WriteLine("Введите ID заметки");
            int intIpt = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Введите новый текст заметки");
            string strIpt = Console.ReadLine()!;
            Note? fndId = notebook.FindNoteById(intIpt);
            if (fndId != null)
            {
                notebook.ChangeNote(fndId, strIpt);
                Console.WriteLine("Заметка была изменена!");
            }
            else
            {
                Console.WriteLine("Данный ID не был найден");
            }
            break;
        case "5" :
            Console.WriteLine("Выход из программы");
            return;
        default:
            Console.WriteLine("Введите корректный запрос");
            break;
            
    }
}