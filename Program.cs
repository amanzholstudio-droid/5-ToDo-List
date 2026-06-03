class Data
{
    private List<string> _tasks = new List<string>();
    public List<string> Tasks => _tasks;
}

class ToDo
{
    private readonly Data _baseData = new Data();
    public void AddTask(string task)
    {
        _baseData.Tasks.Add(task);
        Console.WriteLine($"\n[Success] Task added: \"{task}\"");
    }

    public void RemoveTask(int index)
    {
        if (index >= 0 && index < _baseData.Tasks.Count)
        {
            string removedTask = _baseData.Tasks[index];
            _baseData.Tasks.RemoveAt(index);
            Console.WriteLine($"\n[Success] Task removed: \"{removedTask}\"");
        }

        else Console.WriteLine("\n[Error] Invalid task number. Nothing removed.");
    }

    public void ShowAllTask()
    {
        Console.WriteLine("\n--- Your Tasks ---");

        if (_baseData.Tasks.Count == 0)
        {
            Console.WriteLine("Your ToDo list is empty");
            return;
        }

        for (int i = 0; i < _baseData.Tasks.Count; i++)
        {
            Console.WriteLine($"{i}. {_baseData.Tasks[i]}");
        }
    }

    public void Menu()
    {
        Console.WriteLine($"Welcome TODO List");
        Console.WriteLine("1 - Add Task");
        Console.WriteLine("2 - Remove Task (by Number)");
        Console.WriteLine("3 - Show Task");
        Console.WriteLine("0 - Exit");
    }

    public int Input()
    {
        while (true)
        {
            Console.Write("Please choose: ");
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value; // Возвращаем значение только если это число
            }
            Console.WriteLine("Error: Please enter a valid number.");
        }
    }

    public void Operation()
    {
        while (true)
        {
            Menu();
            int choose = Input();

            switch (choose)
            {
                case 0:
                    Console.WriteLine("Exit");
                    return;

                case 1:
                    Console.Write("\nEnter task description: ");
                    string task = Console.ReadLine();

                    // Защита от пустого ввода
                    if (string.IsNullOrWhiteSpace(task))
                    {
                        Console.WriteLine("Task cannot be empty!");
                    }
                    else
                    {
                        AddTask(task);
                    }
                    break;

                case 2:
                    if (_baseData.Tasks.Count == 0)
                    {
                        Console.WriteLine("\nNo tasks to remove.");
                        break;
                    }

                    ShowAllTask(); // Сначала показываем список, чтобы пользователь видел индексы
                    Console.Write("\nEnter the number of the task to remove: ");

                    if (int.TryParse(Console.ReadLine(), out int index))
                    {
                        RemoveTask(index);
                    }
                    else
                    {
                        Console.WriteLine("Invalid index format.");
                    }
                    break;

                case 3:
                    ShowAllTask();
                    break;

                default:
                    Console.WriteLine("Invalid command");
                    break;

            }
        }
    }
}


class Program
{
    static void Main()
    {
        ToDo toDo = new ToDo();
        toDo.Operation();
    }
}