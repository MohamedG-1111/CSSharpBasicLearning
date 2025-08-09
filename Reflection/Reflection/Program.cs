using System.Net;
using System.Net.Sockets;
using System.Reflection;

namespace Reflection
{
    public class Program
    {
        public static void MappingObjects(object src, object dst)
        {
            
            foreach (var property in src.GetType().GetProperties())
            {
                var targetProperty = dst.GetType().GetProperty(property.Name);
                if (targetProperty!=null)
                {
                    var value = property.GetValue(src);
                    targetProperty.SetValue(dst, value);
                }
            }
        }
        // عاوز نعمل فانكشن تطبع اي اوبجكت[Propetry] 
        public static void PrintObjectsDetails(object obj)
        {
            foreach(var property in obj.GetType().GetProperties())
            {
                Console.Write($"{property.Name} , {property.GetValue(obj)} | ");
            }
            Console.WriteLine("\n");
        }
        public enum gender
        {
            Male = 0,
            Female = 1
        }
        static void Main(string[] args)
        {
            #region GetType/GetExportedType
            //var assembly1 = Assembly.GetExecutingAssembly();
            //var types = assembly1.GetTypes();
            //foreach (var t in types)
            //{
            //    Console.WriteLine($"FullName : {t.FullName}" +
            //        $",BaseType : {t.BaseType}");
            //}
            //Console.WriteLine(" ==================== ");

            //var assembly2 = Assembly.GetExecutingAssembly();
            //var types2 = assembly2.GetExportedTypes();
            //foreach (var t in types2)
            //{
            //    Console.WriteLine($"FullName : {t.FullName}" +
            //        $",BaseType : {t.BaseType}");
            //}
            #endregion

            #region GetMemebersAllMembersInClasses
            //var type=typeof(DateTime);  
            //var members=type.GetMembers();
            //foreach (var member in members)
            //{
            //    Console.WriteLine(member);
            //    Thread.Sleep(100); 
            //}
            #endregion


            #region GetMemebersFilteringUsing[BindingFlags]
            //var type = typeof(DateTime);
            //var members = type.GetMembers(BindingFlags.Public| BindingFlags.Static);
            // var members = type.GetMembers(BindingFlags.NonPublic| BindingFlags.Static);
            //var members = type.GetMembers(BindingFlags.Instance| BindingFlags.Public);
            //var members = type.GetProperties(BindingFlags.Instance| BindingFlags.Public);
            //var members = type.GetMethods(BindingFlags.Instance| BindingFlags.Public);
            //foreach (var member in members)
            //{
            //    Console.WriteLine(member);
            //    Thread.Sleep(10);
            //}
            // Search for Mehods
            //var SearchDaysMehods = type.GetMethod("AddDays");
            //Console.WriteLine(SearchDaysMehods);
            //// Get parameter in this Method
            //foreach(var param in SearchDaysMehods.GetParameters())
            //{
            //    Console.WriteLine($"Item : {param} || type : {param.ParameterType}");
            //}
            //var type = typeof(int);
            //var types=type.GetMethods();

            //foreach ( var t in types )
            //{
            //    Console.WriteLine(t);
            //}
            //var MinMethod = type.GetMethod("Min");
            //foreach (var param in MinMethod.GetParameters())
            //{
            //    Console.WriteLine(param);
            //}
            //Console.WriteLine(MinMethod.Invoke(null, [3,4]));

            #endregion



            #region GetsDLLSfilesFromDifferentProjects
            //var assembly = Assembly.GetExecutingAssembly();
            //var path = Path.Combine(Path.GetDirectoryName(assembly.Location), "Extensions");
            ////Console.WriteLine(path);
            //var files = Directory.GetFiles(path, "*.dll");

            //foreach (var item in files)
            //{
            //    var Extensions = Assembly.LoadFrom(item);
            //    var types = Extensions.GetTypes();

            //    foreach (var t in types)
            //    {
            //        Console.WriteLine($"Class found: {t.FullName}"); // ✅ اطبع اسم كل كلاس

            //        if (t.Name == "EntryPoint")
            //        {

            //            if (t.GetMethod("PrintInfo") != null)
            //            {
            //                t.GetMethod("PrintInfo")?.Invoke(null, new object[] { "Mohamed", 23 });
            //                Console.WriteLine("\n\n ------------------------------- \n\n");
            //            }
            //            if (t.GetMethod("Excute") != null)
            //            {
            //                t.GetMethod("Excute")?.Invoke(null, null);
            //                Console.WriteLine("\n\n ------------------------------- \n\n");

            //            }
            //        }
            //        else
            //        {
            //            Console.WriteLine("NO");
            //        }
            //    }
            //}

            #endregion

            #region Mapping
            //Employee e1 = new Employee() { Id=10,Name="Mohamed",age=21,address="Kom Hamada"};
            //Employee e2 = new Employee();
            //Product product1 = new Product() { Id = 12, Name = "Tomata", Category = "VEG", price = 12.5m };
            //Product product2 = new Product();
            // عاوز e2 تساوي e1
            #region FirstWay
            //e2.Id = e1.Id;
            //e2.Name= e1.Name;
            //e2.address = e1.address;
            //e2.age = e1.age;
            //Console.WriteLine(e1);
            //Console.WriteLine(" ----------------------------------------- ");
            //Console.WriteLine(e2);
            //Employee e3 = new Employee();
            // e3=e2 Do same Thing 
            // Solution Using Reflection Mapping
            #endregion

            #region SecondWay
            //Console.WriteLine("Before Mapping : ");
            //Console.WriteLine($"----------- {e1}");
            //Console.WriteLine($"----------- {e2}");
            //MappingObjects(e1, e2);
            //Console.WriteLine("After Mapping : ");
            //Console.WriteLine($"----------- {e1}");
            //Console.WriteLine($"----------- {e2}");
            #endregion

            #region UsingAllReflection
            //MappingObjects(e1, e2);
            //PrintObjectsDetails(e2);
            //PrintObjectsDetails(e1);
            //Console.WriteLine("Before : ");
            //PrintObjectsDetails(product1);
            //PrintObjectsDetails(product2);
            //MappingObjects(product1, product2);
            //Console.WriteLine("After : ");
            //PrintObjectsDetails(product1);
            //PrintObjectsDetails(product2);
            //MappingObjects(e1, product2);
            //PrintObjectsDetails(product2);
            #endregion


            #endregion

            #region declareByReflection
            //var i = new Int32();
            //i = 4;
            //Console.WriteLine(i);
            //var i =(int) Activator.CreateInstance(typeof(int));
            //i = 4;
            //Console.WriteLine(i);
            //var dt = (DateTime)Activator.CreateInstance(typeof(DateTime), 2025 ,07 , 25);
            //Console.WriteLine(dt);

            #endregion

        }
    }
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string address { get; set; }
        public int age { get; set; }
        public override string ToString()
        {
            return $"ID : {Id} ,Name : {Name} ,Address : {address} , Age : {age}";
        }
    }
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal price { get; set; }
        public override string ToString()
        {
            return $"ID : {Id} ,Name : {Name} ,Category : {Category} , price : {price}";
        }
    }
}
