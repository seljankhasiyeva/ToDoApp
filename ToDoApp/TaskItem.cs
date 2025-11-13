using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp
{
    public class TaskItem : TaskBase
    {
        public TaskItem(int id, string title, bool isCompleted) : base(id, title, isCompleted) {}

        public override void Print()
        {
            string status = IsCompleted ? "Tamamlanib" : "Tamamlanmayib";
            Console.WriteLine($"ID: {Id}, Başlıq: {Title}, Status: {status}");
        }
    }
}
