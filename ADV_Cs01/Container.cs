using System;
using System.Collections.Generic;
using System.Text;

namespace ADV_Cs01
{
    public class Container<T>
    {
        private readonly List<T> _items = new List<T>();
        public void Add(T item) { 
        _items.Add(item);
        }
        public T GetItem(int index)
        {
            if (index < 0 || index >= _items.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            return _items[index];
        }
    }
    public class ReferenceContainer<T> where T : class
    {
        public T Value { get; set; }

        public ReferenceContainer(T value)
        {
            Value = value;
        }

        public void Print()
        {
            if (Value == null)
                Console.WriteLine("Value is null");
            else
                Console.WriteLine(Value.ToString());
        }
    }

    public class Factory<T> where T : new()
    {
        public T CreateInstance()
        {
            return new T(); 
        }
    }
    public class Person
    {
        public string Name { get; set; }
        public Person()
        {
            Name = "Default";
        }
    }

}
