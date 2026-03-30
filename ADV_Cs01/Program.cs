using System.Runtime.ConstrainedExecution;

namespace ADV_Cs01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q.1
            /*
            Generic Class : A generic class uses type parameters that are replaced with actual types when you create an instance.
            The type parameter T acts as a placeholder.
            We Use Generic Because :
            type safety , performance (no need for boxing/ unboxing of using object before generics) ,code reuse
             */
            #endregion
            #region Q.2
            var container = new Container<int>();
            container.Add(1);
            container.Add(2);
            Console.WriteLine(container.GetItem(0)); 
            Console.WriteLine(container.GetItem(1));
            #endregion
            #region Q.3
            /*
            Multiple Type Parameters:Generic classes can have multiple type parameters.
            Common examples: Dictionary<TKey, TValue>, Tuple<T1, T2>
             */
            var student = new Pair<int,string>(1, "Ali");
            Console.WriteLine($"Id : {student.Key} ,Name : {student.Value}");
            #endregion
            #region Q.4
            /*
            A generic method declares its own type parameter(s). 
            It can exist in both generic and non-generic classes. The compiler often infers the type argument. 
             */
            int num1 = 1, num2 = 2;
            Utilities.Swap(ref num1, ref num2); 
            Console.WriteLine($"num1={num1}, num2={num2}");
            string str1 = "Hello", str2 = "World";
            Utilities.Swap<string>(ref str1, ref str2);
            Console.WriteLine($"str1={str1}, str2={str2}");
            #endregion
            #region Q.5
            Console.WriteLine(Utilities.FindMax(10, 20));
            Console.WriteLine(Utilities.FindMax("a", "b"));
            #endregion
            #region Q.6
            /*
            Generic interfaces: define contracts with type parameters. Classes implementing them specify the actual types. 
             */
            #endregion
            #region Q.7
            /*
             struct constraint is used in generics to restrict a type parameter to value types only.
             */
            var items = new ItemStruct<int>();
            items.Add(10);
            items.Add(20);
            Console.WriteLine(items.GetItem(0)); 
            Console.WriteLine(items.GetItem(1));
            #endregion
            #region Q.8
            /*
             The class constraint is used in generics to restrict a type parameter to reference types only.
            This allows T to be null and enables reference comparison.
             */
            var obj1 = new ReferenceContainer<string>("Hello from class");
            obj1.Print();
            var obj2 = new ReferenceContainer<object>(null);
            obj2.Print();
            #endregion
            #region Q.9
            /*
             new() requires T to have a public parameterless constructor.
            This allows you to create instances of T inside the generic code.
             */
            var factory = new Factory<Person>();
            var person = factory.CreateInstance();

            Console.WriteLine(person.Name);
            #endregion
            #region Q.10
            /*
             Interface constraint: requires T to implement a specific interface.
            This enables calling interface methods on type parameter.
             */
            var carManager = new MovementManager<Car>();
            carManager.Start(new Car());

            var robotManager = new MovementManager<Robot>();
            robotManager.Start(new Robot());
            #endregion
            #region Q.11
            /*
             The base class constraint restricts a generic type parameter so that it must inherit from a specific base class.
             */
            var dogManager = new AnimalManager<Dog>();
            dogManager.Feed(new Dog { Name = "Dog" });

            var catManager = new AnimalManager<Cat>();
            catManager.Feed(new Cat { Name = "Cat" });
            #endregion
            #region Q.12
            /*
             You can combine multiple constraints for a single type parameter, and have different constraints for different type parameters.
             */
            var manager = new WorkerManager<Employee>();
            var emp = new Employee();
            emp.Name = "Ahmed";

            manager.Run(emp);
            #endregion
            #region Q.13
            /*
             returns the default value for type T: null for reference types, 0/false for value types.
             */
            #endregion
            #region Q.14
            var list = new SafeList<int>();
            list.Add(10);
            list.Add(20);
            Console.WriteLine(list.Get(0)); 
            Console.WriteLine(list.Get(5));//--> 0"default"
            #endregion
            #region Q.15
            /*
             Covariance allows you to use a more derived type than originally specified. Marked with out keyword.
            T can only appear in output positions.
             */
            #endregion
            #region Q.16
            /*
             Contravariance allows you to use a less derived type than originally specified.
            Marked with in keyword. T can only appear in input positions
             */
            #endregion
            #region Q.17
            /*
            Covariance (out) : Derived → Base,Output only (return),ex:IEnumerable<out T>,Producer of T
            Contravariance (in) : Base → Derived,Input only (parameter),ex:Action<in T>,Consumer of T
             */
            #endregion
            #region Q.18
            /*
             Each closed generic type has its own copy of static fields. List<int> and List<string> have separate static data!
             */
            #endregion
            #region Q.19
            /*
            Pattern 1: Inherit and Pass Type Parameter.
            Pattern 2: Inherit with Concrete Type.
            Pattern 3: Add New Type Parameter.
             */
            #endregion
            #region Q.20
            var cache = new Cache<string, string>();

            cache.Add("name", "Ahmed", 5);
            cache.Add("city", "Cairo");

            Console.WriteLine(cache.Get("name")); 
            Console.WriteLine(cache.Get("city")); 

            System.Threading.Thread.Sleep(6000);

            Console.WriteLine(cache.Get("name")); 
            Console.WriteLine(cache.Contains("name")); 
            Console.WriteLine(cache.Contains("city")); 

            cache.Remove("city");
            Console.WriteLine(cache.Contains("city")); 
            #endregion
        }
    }
}
