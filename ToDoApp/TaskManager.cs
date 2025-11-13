using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ToDoApp
{
    public static class TaskManager
    {
        private static TaskItem[] tasks = new TaskItem[0];
        public static void Add(TaskItem newTask)
        {
            int newLength = tasks.Length + 1;
            TaskItem[] newTasks= new TaskItem[newLength];
            int nextId = (tasks.Length == 0) ? 1 : tasks[tasks.Length - 1].Id + 1;
            newTask.Id = nextId;
            for(int i=0; i<tasks.Length; i++)
            {
                newTasks[i] = tasks[i];
            }
            newTasks[newLength-1] = newTask;
            tasks = newTasks;
            Console.WriteLine($"ID:{newTask.Id} , '{newTask}' ugurla elave olundu.");
        }

        public static void Remove(int taskId)
        {
            int indexToRemove = -1;
            for (int i = 0; i < tasks.Length; i++)
            {
                if (tasks[i].Id == taskId)
                {
                    indexToRemove = i;
                    break;
                }
            }
            if (indexToRemove == -1)
            {
                Console.WriteLine("Xeta bas verdi! Gosterilen ID-de tapsiriq tapilmadi.");
                return;
            }
            int newLength = tasks.Length - 1;
            TaskItem[] newTasks=new TaskItem[newLength];
            for(int i=0,j=0; i<newLength;i++)
            {
                if(i !=indexToRemove)
                {
                    newTasks[j] = tasks[i];
                    j++;
                }
                tasks= newTasks;
                Console.WriteLine("Tapsiriq ugurla silindi.");
            }
        }

        public static void ShowTasks()
        {
            Console.WriteLine("Butun tapsiriqlar:");
            Console.WriteLine();
            if(tasks.Length==0)
            {
                Console.WriteLine("Siyahida hec biur tapsiriq yoxdur");
                return;
            }
            foreach (TaskItem item in tasks)
            {
                item.Print();
            }
        }
        
        public static void Complete(int taskId)
        {
            bool found = false;
            string? completedTitle = null;
            for(int i = 0;i < tasks.Length;i++)
            {
                tasks[i].Id = taskId;
                completedTitle = tasks[i].Title;
                found = true;
            }

            if(!found)
            {
                Console.WriteLine("Tapsiriq ugurla tamamlandi.");
            }
            else
            {
                Console.WriteLine("Xeta! Tamamlama emeliyyati bas tutmadi.");
            }
        }
    }
}
