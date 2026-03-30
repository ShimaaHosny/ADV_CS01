using System;
using System.Collections.Generic;
using System.Text;

namespace ADV_Cs01
{
    public interface IWorker
    {
        void Work();
    }
    public class WorkerManager<T>
     where T : Person, IWorker
    {
        public void Run(T worker)
        {
            Console.WriteLine(worker.Name); 
            worker.Work();                  
        }
    }
    public class Employee : Person, IWorker
    {
        public void Work()
        {
            Console.WriteLine($"{Name} is working");
        }
    }
}
