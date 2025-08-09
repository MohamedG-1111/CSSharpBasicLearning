using System.Collections;

namespace EnumeratorWithGeneric
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Student[] ListOfStudent = new Student[5];
            ListOfStudent[0] = new Student() { Id = 100, Name = "Mohamed", Age = 20 };
            ListOfStudent[1] = new Student() { Id = 101, Name = "Ali", Age = 50 };
            ListOfStudent[2] = new Student() { Id = 102, Name = "Mostaf", Age = 21 };
            ListOfStudent[3] = new Student() { Id = 103, Name = "Ramy", Age = 45 };
            ListOfStudent[4] = new Student() { Id = 104, Name = "Sara", Age = 30 };
            MyCollection<Student> students = new MyCollection<Student>(ListOfStudent);
            foreach (Student student in students)
            {
                Console.WriteLine($"{student.Id}, {student.Name} ,{student.Age}");
            }
            Console.WriteLine(" ====================================== ");
            MyCollection<string> collection = new MyCollection<string>(["Ahmed", "Ali", "Mohamed"]);
            foreach (var item in collection)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine(" ====================================== ");

            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, -1};
            MyCollection<int>ArrayList = new MyCollection<int>(arr);
            foreach (var i in arr)
            {
                Console.WriteLine(i);
            }

            
        }
    }
    class MyCollection<T> : IEnumerable<T>
    {
        T[] items;
        public MyCollection()
        {
            
        }
        public T[] Items
        {
            get=>items;
            set => items = value;
        }
        public MyCollection(T[]items)
        {
            this.items = items;
        }
        public IEnumerator<T> GetEnumerator()
        {
            return new getIenumerator<T>(items);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
    class getIenumerator<T> : IEnumerator<T>
    {
        T[] items;
        private int index=-1;
        public getIenumerator(T[]items)
        {
            this.items= items;
        }
        public T Current
        {
            get
            {
                 if(index==-1 || items.Length==index)
                    throw new IndexOutOfRangeException();
                 return items[index];
            }
        }

        object IEnumerator.Current => Current ?? throw new IndexOutOfRangeException();

        public void Dispose()
        {
            
        }

        public bool MoveNext()
        {
         return ++index<items.Length;
        }

        public void Reset()
        {
            index = -1;
        }
    }
}
