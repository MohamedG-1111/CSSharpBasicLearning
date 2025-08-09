namespace Hashset__SortedSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region SortedSet
            //    int[] arr = {1,2,3,2,1,1,2,3,4,5,3,2,4,5};
            //    Console.WriteLine($"Before : {arr.Length}");
            //    SortedSet<int> ints = new SortedSet<int>(arr);
            //    Console.WriteLine($"Before : {ints.Count}");
            //    foreach (int i in ints)
            //    {
            //        Console.Write(i +" ");
            //    }
            //List<Person> list = new List<Person>()
            //{
            //    new Person(){Id=1,Name="Mohamed"},
            //    new Person(){Id=2,Name="Omar"},
            //    new Person(){Id=3,Name="Ali"},
            //    new Person(){Id=1,Name="Ahmed"}

            //};
            //   SortedSet<Person> persons = new SortedSet<Person>(list);
            //foreach (Person person in persons)
            //{
            //    Console.WriteLine(person);
            //}

            #endregion
            #region HashSet
            int[] arr = { 1, 2, 3, 2, 1, 1, 2, 3, 4, 5, 3, 2, 4, 5 };
            //HashSet<int> set = new HashSet<int>(arr);
            //foreach (int i in set)
            //    Console.WriteLine(i);
            List<Person> list = new List<Person>
        {
            new Person(1, "Ali"),
            new Person(2, "Mona"),
            new Person(3, "Khaled"),
            new Person(4, "Sara"),
            new Person(1, "Ali"),     // Duplicate
            new Person(2, "Mona"),    // Duplicate
            new Person(5, "Ziad"),
            new Person(2, "Mona")     // Duplicate
        };
            HashSet<Person> set = new HashSet<Person>(list);
            foreach(Person p in set)
            {
                Console.WriteLine(p);
            }

            #endregion
        }
    }
    class Person:IComparable
    {
       
        public int Id { get; set; }
        public string Name { get; set; }
        public Person()
        {

        }
        public Person(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }
        public int CompareTo(object? obj)
        {
            
            var p = obj as Person;
            if (p == null) return -1;
            if (Object.ReferenceEquals(this, p))
                return 0;
            return this.Id.CompareTo(p.Id);


        }

        public override string ToString()
        {
            return $"Id {Id} , Name {Name}";
        }

        public override bool Equals(object? obj)
        {
            var p= obj as Person;
            if (p == null) return false;
            return this.Id.Equals(p.Id) && this.Name.Equals(p.Name);
        }
        public override int GetHashCode()
        {
            int hash = 17;
            hash=hash* 23 + this.Id.GetHashCode();
            hash=hash*23+Name.GetHashCode();
            return hash;
        }

    }

}
