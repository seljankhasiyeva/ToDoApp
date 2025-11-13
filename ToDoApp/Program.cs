namespace ToDoApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("To-Do tetbiqi basladi.");
            Console.WriteLine();
            Console.WriteLine("Elave etme emeliyyatlari:");
            Console.WriteLine();
            TaskManager.Add(new TaskItem(0,"Linear algebra tekrarlamaq", true));
            TaskManager.Add(new TaskItem(1, "CFF konspektleri bitirmek", false));
            TaskManager.ShowTasks();
            Console.WriteLine("Tamamlama emeliyyati");
            int taskIdToComplete = 1;
            TaskManager.Complete(taskIdToComplete);
            TaskManager.ShowTasks();
            Console.WriteLine("Silme emeliyyati");
            int taskIdToRemove = 0;
            TaskManager.Remove(taskIdToRemove);
            TaskManager.ShowTasks();
            Console.WriteLine("Tetbiq sonlandi.");
        }
    }
}
