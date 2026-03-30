using System;
using System.Collections.Generic;
using System.Text;

namespace ADV_Cs01
{
    public interface IMovable
    {
        void Move();
    }

    public class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    public class Robot : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Robot is moving");
        }
    }

    public class MovementManager<T> where T : IMovable
    {
        public void Start(T item)
        {
            item.Move();
        }
    }
}
