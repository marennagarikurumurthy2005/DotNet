// Console.WriteLine("Hello, World!");
// Console.Write("Hello");
// Console.Write("World");

// Console.WriteLine("HI this is Kurumurthy Marennagari");

// // Task1
// Console.WriteLine("==============================");
// Console.WriteLine("This is C# first application");
// Console.WriteLine("=================================");
// Console.WriteLine("Hi this is Kurumurthy ");
// Console.WriteLine("Started learning C#");

//  variables
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Xml;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

// int Number = 20;
// char a = 'M';
// string names = "Kurumurthy";
// float f = 9894.5f;
// double d = 738545.8;
// decimal d1 = 74947m;

// Console.WriteLine($"{Number},{a},{names},{f},{f},{d},{d1}");


// Console.WriteLine("Enter Student Details");
// string name = Console.ReadLine()!;
// Console.WriteLine(name);
// string age = Console.ReadLine()!;
// Console.WriteLine(age);
// string standard = Console.ReadLine()!;
// Console.WriteLine(standard);

// const bool T = true;
// const bool F = false;

// bool flag = false;
// flag = true;
// Console.WriteLine(flag);


// Console.WriteLine("Student Details:");
// Console.WriteLine($"Name {name}");
// Console.WriteLine(Convert.ToInt32(age));
// Console.WriteLine(standard);


// Console.WriteLine("Salary Calculator");
// Console.Write("Name: ");
// string name = Console.ReadLine()!;
// // Console.WriteLine();
// Console.Write("Salary: ");
// string salary = Console.ReadLine()!;
// // Console.WriteLine();
// Console.Write("Bonus");
// string bonus = Console.ReadLine()!;
// // Console.WriteLine();

// Console.WriteLine($"Name {name}");
// Console.WriteLine($"total {Convert.ToInt32(salary)+Convert.ToInt32(bonus)}");
// Console.WriteLine($"per 15 days {(Convert.ToInt32(salary)+Convert.ToInt32(bonus))/2}");


// Console.WriteLine("============================");
// Console.WriteLine("Enter Employee Details");
// Console.WriteLine("==========================++");
// Console.Write("Name: ");
// string name = Console.ReadLine()!;
// Console.Write("Item Purchase: ");
// string item = Console.ReadLine()!;
// Console.Write("Enter Item Price: ");
// decimal price = Convert.ToDecimal(Console.ReadLine()!);
// Console.Write("Enter number of Items: ");
// int number = Convert.ToInt32(Console.ReadLine()!);
// decimal total = price*number;
// decimal after_dis;

// if (price > 500)
// {
// after_dis =total -  total*0.10m;   
// }
// else
// {
// after_dis =total -  total*0.05m;
// }



// Console.WriteLine(name);
// Console.WriteLine(item);
// Console.WriteLine(total);
// Console.WriteLine(after_dis);


// int num = 0;
//  if (num % 2 == 0 && num!=0)
// {
//     Console.WriteLine("Eveen");
// }
// else if (num==0)
// {
//     Console.WriteLine("Number is 0");
// }
// else
// {
//     Console.WriteLine("Odd");
// }

// int num1 = Convert.ToInt32(Console.ReadLine()!);
// int num2 = Convert.ToInt32(Console.ReadLine()!);
// string op = Console.ReadLine()!;
// switch (op)
// {
//     case "+":
//     Console.WriteLine(num1+num2);
//     break;

//     case "-":
//     Console.WriteLine(num1-num2);
//     break;
//     case "*":
//     Console.WriteLine(num1*num2);
//     break;
//     case "/":
//     Console.WriteLine(num1/num2);
//     break;
//     default:
//     Console.WriteLine("Invalid operator");
//     break;

// }

// for(int i=0; i<=10; i++)
// {
//     Console.WriteLine($"The Number is {i}");
// }

// int i = 0;
// int n = 1;
// while (n <= 10)
// {
//     Console.WriteLine(n);
//     i++;
//     n+=i;
// }

// int n = 10;

// do
// {
//     Console.WriteLine(n);
//     n+=1;
// } while (n <= 20);

// int[] numbers = {10,20,30};
// int [] numbers = new int[10];
// numbers= [10,20,30,40];

// Console.WriteLine(numbers);


// int[] arr = new int[5];
// for (int i = 0; i < arr.Length; i++)
// {
//     int number = Convert.ToInt32(Console.ReadLine()!);
//     arr[i]=number;
// }
// Console.WriteLine($"Your array is {string.Join(" ",arr)}");
// foreach(int Num in arr)
// {
//    Console.WriteLine(Num); 
// }4

// string name = "Kurumurthy";
// string sur = "Marennagari";
// Console.WriteLine(name.ToUpper());
// Console.WriteLine(name.ToLower());
// Console.WriteLine(name.EndsWith('y'));
// Console.WriteLine(name.StartsWith('m'));
// Console.WriteLine(name.Contains("murthy"));
// Console.WriteLine(name.Length);
// Console.WriteLine(name+""+sur);

// Console.WriteLine(name.Length);
// Console.WriteLine(name.Substring(4,6));

// string name = "Kurumurthy";
// string revname = "";

// for(int i = 0; i < name.Length; i++)
// {

//   revname=name[i]+revname;  
// }
// Console.WriteLine(revname);

// static void Method()
// {
//     Console.WriteLine("Method called");
// }
// Method();

// static string Method(int a, int b)
// {
//     int c = a+b;
//     Console.WriteLine(c);
//     return "Kurumurthy";
// }
// string m = Method(5,20);
// Console.WriteLine(m);
// using Sample;
// namespace Sample
// {
//     class Details
// {
//     string name = "Murthy";
//     public static void Method(Details details)
//     {
//         Console.WriteLine(details.name);
//     }
// }

// }

// class Program
// {
//     public static void Main(string[] args)
//     {
//         Details obj = new Details();
//         Details.Method(obj);
//     }
// }

// using Sample;

// namespace Sample
// {
//     public class Data{

//         string name = "Kurumurthy";
//         string college = "College";

//         public static void DisplayName(Data data)
//         {
//             Console.WriteLine(data.name);
//         }
//         public void DisplayCollege()
//         {
//             Console.WriteLine(college);
//         }

//         public static int Marks(int a, int b)
//         {
//             return a+b;
//         }

//     }
// }

// class Calling
// {
//   public static void Main(String[] args)
//     {
//         Data obj = new Data();
//         Data.DisplayName(obj);
//         obj.DisplayCollege();
//         int marks = Data.Marks(10,20);
//         Console.WriteLine(marks);
//     }  
// }

// using Sample;
// namespace Sample
// {
//    class Data
//     {
//         // string name = "";
//         // int marks;
//         // public void Details()
//         // {
//         //     Console.WriteLine(name);
//         //     Console.WriteLine(marks);
//         // }


//         // public static void Main(string[] args)
//         // {
//         //     Data obj = new Data();
//         //     obj.name = "Kurumurthy";
//         //     obj.marks = 20;
//         //     obj.Details();
//         // }

//         // string name = "";
//         // int marks;

//         // string name2 = "";
//         // int age;
//         // public Data(string Name,int Marks)
//         // {
//         //    name = Name;
//         //    marks = Marks; 
//         //    Console.WriteLine("Constructor called first");
//         // }

//         // public Data(Data newdata)
//         // {
//         //     name2 = newdata.name;
//         //     age = newdata.marks;
//         //     Console.WriteLine(name2);
//         //     Console.WriteLine(age);
//         // }

//         // public void Details()
//         // {
//         //     Console.WriteLine(name);
//         //     Console.WriteLine(marks);
//         // }

//         // public static void Main()
//         // {
//         //     Data obj = new Data("Kurumurthy",29);
//         //     obj.Details();
//         //     Data obj2 = new Data(obj);


//         // }


//         private string name = "";
//         public string Name
//         {
//             get{ return name;}
//             set{ name = value;}
//         }
//     } 

//     class Program
//     {
//         public static void Main(String[] args)
//         {
//         //  Console.WriteLine(args[0]);   
//         // foreach(string arg in args)
//         //     {
//         //         Console.WriteLine(arg);
//         //     }
//         Data obj = new Data();
//         obj.Name = "Murthy";
//         Console.WriteLine(obj.Name);
//         }
//     }
// }



// access modifiers
// using Program;
//  namespace Program
// {
//     class Demo
//     {
//         // protected string name = "Murthy";
//         internal string name = "Murthy";
//     }
//     class Below : Demo
//     {

//         // public static void Calls(Below below)
//         public  void Calls()

//         {
//         //    Demo obj = new Demo(); 
//            Console.WriteLine(name);
//         }
//     }
//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//           Below obj = new Below();
//           obj.Calls();
//         // Below.Calls(obj);

//         }
//     }
// }

// namespace Program
// {
//     class One
//     {
//         // public string name{get;set;} = "";
//         public string name {get;} = "";
//         // public void Sett()
//         // {
//         //     name = "Murthy";
//         // }
//     }
//     class Two
//     {
//         public static void Main(String[] args)
//         {
//             One obj = new One();
//             // obj.Sett();
//             // obj.name = "Murthy"; 
//             // Console.WriteLine(obj.name);

//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     class One
//     {
//       public string name = "Kurumurthy";

//       public int age = 10;

//     //   public int Age{get{return age;} private set{age = value;}}
//       public decimal balance{get; private set;} = 56;

//       public void Deposite(decimal amount)
//         {
//           if (amount > 0){
//                 balance+=amount;
//             }  
//         }
//         public void Withdraw(decimal amount)
//         {
//             if (amount>0 && amount < balance)
//             {
//                 balance-=amount;
//             }
//         }


//     }
//     class Two
//     {
//         public static void Main(String[] args)
//         {
//             One obj = new One();
//             Console.WriteLine(obj.balance);
//             obj.Deposite(100);
//             Console.WriteLine(obj.balance);
//             obj.Withdraw(50);
//             Console.WriteLine(obj.balance);
//         }
//     }

// }


// namespace FirstCsharpApp
// {
//     class One
//     {
//         public string name {get; set;} = "";
//         public int age {get; set;}

//         public void Display()
//         {
//             Console.WriteLine($"{name},{age}");
//         }
//     }
//     class Two : One
//     {
//         public int num {get;set;}
//     }

//     class Three
//     {

//         public static void Main(String[] args)
//         {
//            Two obj = new Two();
//            obj.name = "Murthy";
//            obj.age = 21;
//            obj.num = 568;
//            obj.Display();
//            Console.WriteLine(obj.num);
//         }
//     }

// }


// namespace FirstCsharpApp
// {
//     class Animal
//     {
//         public virtual void MakeSound(){
//             Console.WriteLine("Animal Sound");

//         }
//     }
//     class Dog : Animal
//     {
//         public override void MakeSound()
//         {
//             Console.WriteLine("Dog sound");
//         }
//     }
//     class Cat : Animal
//     {
//         public override void MakeSound()
//         {
//             Console.WriteLine("cat sounds");
//         }
//     }

//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             Animal obj = new Animal();
//             obj.MakeSound();
//             Animal obj1 = new Dog();
//             Animal obj2 = new Cat();
//             obj1.MakeSound();
//             obj2.MakeSound();
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     abstract class One
//     {
//         abstract public void Display();
//     }

//     class Two : One
//     {
//         public override void Display()
//         {
//             Console.WriteLine("This is two");
//         }
//     }

//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             Two obj = new Two();
//             obj.Display();
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     abstract class Payment
//     {
//         abstract public void Pay(decimal amount);
//     }

//     class UPI:Payment
//     {
//         public override void Pay(decimal amount)
//         {
//             Console.WriteLine($"{amount} paid through UPI");
//         }
//     }
//     class Cash : Payment
//     {
//         public override void Pay(decimal amount)
//         {
//             Console.WriteLine($"{amount} paid through Cash");
//         }
//     }
//     class Money
//     {
//         public static void Main(String[] args)
//         {
//             Payment obj1 = new UPI();
//             Payment obj2 = new Cash();
//             obj1.Pay(1000);
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     interface Payment
//     {
//         void Pay(decimal amount);
//     }
//     class UPI : Payment
//     {
//         public void Pay(decimal amount)
//         {
//            Console.WriteLine($"{amount} paid through UPI"); 
//         }
//     }
//     class Cash : Payment
//     {
//         public void Pay(decimal amount)
//         {
//            Console.WriteLine($"{amount} paid through Cash"); 
//         }
//     }

//     public class Money
//     {
//         public static void Main(String[] args)
//         {
//             Payment obj = new UPI();
//             Payment obj2 = new Cash();
//             obj.Pay(10000);
//         }
//     }

// }


// namespace FirstCsharpApp
// {
//     class One
//     {
//         public int num;
//         public One(){
//             Console.WriteLine("Con1");
//             num = 10;
//             // int date = 10;   
//         }

//     }
//     class Two:One{
//         public Two(){
//             System.Console.WriteLine(5);
//             Console.WriteLine("Con2");
//             System.Console.WriteLine("con3");
//             System.Console.WriteLine(3);
//             One obj = new One();
//             System.Console.WriteLine(4);
//             // System.Console.WriteLine(obj.num);
//             // System.Console.WriteLine();

//         }   
//     }
//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             System.Console.WriteLine(2);
//             Two obj = new Two();
//             System.Console.WriteLine(1);
//         }
//     }
// }


// 1 abstract parent - 100+2 abstrcat method -> 100 child { implemnt} (abstrcat parent inherit)


// base keyword

// namespace FirstCsharpApp
// {
//     class One
//     {   
//         string Name;
//         public One(string name)
//         {
//             System.Console.WriteLine(name);
//             this.Name = name;
//             System.Console.WriteLine(Name);
//         }

//     }
//     class Two:One
//     {
//        public Two(int num, string name) : base(name)
//         {
//             System.Console.WriteLine(num);
//         } 
//     }
//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             Two obj = new Two(10,"Murthy");
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     abstract class One
//     {
//         public virtual void Med()
//         {
//             System.Console.WriteLine(1);
//         }
//     }
//     class Two:One
//     {
//         public new void Med()
//         {
//           System.Console.WriteLine(2);  
//         }
//     } 
//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             One obj = new Two();
//             obj.Med();
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     public interface INotification
//     {
//         public void Send(string msg);
//     }
//     public interface Getting
//     {
//         public void Fail();
//     }
//     public class Multi : Getting, INotification
//     {
//         public void Send(string msg)
//         {
//             System.Console.WriteLine(msg);
//         }
//         public void Fail()
//         {
//             System.Console.WriteLine("Failed");
//         }
//     }

//     public class Whatsapp : INotification
//     {
//         public void Send(string msg)
//         {
//             System.Console.WriteLine(msg);
//         }
//     }
//     public class Insta : INotification
//     {
//         public void Send(string msg)
//         {
//             System.Console.WriteLine(msg);
//         }
//     }
//     public class Notification
//     {
//         public void Notify(INotification notification,string msg)
//         {
//             notification.Send(msg);
//         }
//     }
//     public class Final
//     {
//         public static void Main(String[] args)
//         {
//             Notification obj = new Notification();
//             INotification ref1 = new Whatsapp();
//             INotification ref2 = new Insta();
//             obj.Notify(ref1,"Whatsapp");
//             obj.Notify(ref2,"Insta");
//             Multi ref4 = new Multi();
//             ref4.Fail();
//             ref4.Send("Its Ok");
//         }
//     }
// }

//creating arr 
// int[] arr = new int[10];

// creating list

// List<int> names = new List<int>();
// // add,update,remove,access
// names.Add(10);
// names.Add(20);
// System.Console.WriteLine(names.Count);
// System.Console.WriteLine(string.Join(",",names));


// int[] arr = new int[2];
// arr = [1,2,3];
// System.Console.WriteLine(arr);
// foreach (int num in arr){
//     System.Console.WriteLine(num);
// }


// List<int> nums = new List<int>();
// for(int i = 0; i <= 10; i++)
// {
//     nums.Add(i);
// }
// System.Console.WriteLine(string.Join(",",nums));

// Dictionary<string,int> dici = new Dictionary<string, int>();
// for(int i = 0; i <= 10; i++)
// {
//     dici.Add($"{i}",i);
// }

// foreach(var data in dici)
// {
//     System.Console.WriteLine(data);   
// }
// if (dici.TryGetValue("10",out int num))
// {
//     System.Console.WriteLine(num);
// }
// else
// {
//     System.Console.WriteLine("key not found");
// }

// HashSet<int> num = new HashSet<int>();
// for(int i = 0; i <= 1; i++)
// {
//     num.Add(10);
//     num.Add(20);
//     num.Add(50);
//     num.Add(30);
//     num.Add(10);
// }
// foreach(int data in num)
// {
//     System.Console.WriteLine(data);
// }


// Queue<string> names = new Queue<string>();
// names.Enqueue("Murthy");
// names.Enqueue("Someone");
// names.Enqueue("all");
// names.Enqueue("Why");
// foreach(string name in names)
// {
//     System.Console.WriteLine(name);
// }
// string deleted = names.Dequeue();
// foreach(string name in names)
// {
//     System.Console.WriteLine(name);
// }

// System.Console.WriteLine(names.Peek());
// System.Console.WriteLine(deleted);
// names.Clear();
// foreach(string name in names)
// {
//     System.Console.WriteLine(name);
// }
// names.Dequeue();


// Stack<string> names = new Stack<string>();
// names.Push("Friends");
// names.Push("Love");
// names.Push("Ocean");
// names.Push("dreams");
// names.Push("Art");
// names.Push("Artist");

// names.Clear();

// foreach(string name in names)
// {
//     System.Console.WriteLine(name);
// }   
// string deleted = names.Pop();
// foreach(string name in names)
// {
//     System.Console.WriteLine(name);
// }
// System.Console.WriteLine(deleted);


// namespace FirstCsharpApp
// {
//     class Creating
//     {
//         public void Dynamic<T>(T value)
//         {
//             System.Console.WriteLine(value);
//         }
//     }
//     class Visual
//     {
//         public static void Main(String[] args)
//         {
//             Creating obj = new Creating();
//             obj.Dynamic<int>(24);
//             obj.Dynamic<string>("Murthy");
//             obj.Dynamic<string>("Jersey No $0");
//             obj.Dynamic<decimal>(9.3m);
//             obj.Dynamic<bool>(true);
//             obj.Dynamic<float>(19.09f);

//     }
// }
// }  

// namespace FirstCsharpApp{
//     class One<Gat>
//     {
//         public Gat Something;
//         public void Med()
//         {
//             System.Console.WriteLine(Something);
//         }
//     }
//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             One<string> strobj = new One<string>();
//             One<int> intobj = new One<int>();
//             strobj.Something = "Murthy";
//             intobj.Something=15;
//             strobj.Med();
//             intobj.Med();
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     class One<T> where T : class
//     {
//         public T Value;
//         public void Med()
//         {
//             System.Console.WriteLine(Value);
//         }
//     }
//     class Two
//     {
//         public static void Main(String[] args)
//         {
//               One<String> obj = new One<string>();
//               obj.Value = "Murthy";
//               obj.Med();

//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     class One<T> where T : struct
//     {
//         public T Value;
//         public void Med()
//         {
//             System.Console.WriteLine(Value);
//         }
//     }
//     class Two
//     {
//         public static void Main(String[] args)
//         {
//               One<int> obj = new One<int>();
//               obj.Value = 10;
//               obj.Med();

//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     class One<T> where T : new()
//     {
//         // public T Value;
//         public T Med()
//         {
//             return new T();
//         }
//     }
//     class Three
//     {
//         public Three()
//         {
//             System.Console.WriteLine("Hello world");
//         }
//     }
//     class Two
//     {
//         public static void Main(String[] args)
//         {
//             // Three obj2 = new Three();

//               One<Three> obj = new One<Three>();
//             //   obj.Value = "Murthy";
//               obj.Med();

//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     class Animal
//     {
//         public void Med()
//         {
//             System.Console.WriteLine(10);
//         }
//     }
//     class Dog : Animal
//     {

//     }
//     class Cat : Animal
//     {

//     }

//     class AnimalSound<T> where T : Animal
//     {
//         public void Sound(T value)
//         {
//             value.Med();
//         }
//     }

//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             AnimalSound<Dog> obj = new AnimalSound<Dog>();
//             obj.Sound(new Dog());
//             // AnimalSound<Cat> obj2 = new AnimalSound<Cat>();
//             // obj2.Sound(new Cat());

//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     interface IEmployee
//     {
//         void Display();
//     }
//     class Developer : IEmployee
//     {
//         public Developer()
//         {

//         }
//          public void Display()
//         {
//             System.Console.WriteLine("Developer");
//         }
//     }

//     class EmployeeManager<T> where T:class, IEmployee, new()
//     {
//         T employee(T value)
//         {
//             return new T();
//         }
//     }

//     class Calling
//     {
//         public static void Main(String[] args)
//         {
//             EmployeeManager<Developer> obj = new EmployeeManager<Developer>();


//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     class One
//     {
//         string name{get;set;} = "";
//         public One(string Name)
//         {
//             name = Name;
//         }
//     }
//     class Two
//     {
//         public void Employee(IEnumerable<One> oneo)
//         {
//             foreach (One one in oneo)
//             {
//                 System.Console.WriteLine(one);
//             }
//         }
//     }

//     class Calling
//     {
//         public static void Main(String[] arg)
//         {
//             Two obj = new Two();


//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     class One
//     {
//         public string Name{get;set;} = "";
//         public One(string name)
//         {
//             Name = name;
//         }
//     }
//     class Two
//     {
//         static void Display(IEnumerable<One> ones)
//         {
//             foreach(One d in ones)
//             {
//                 System.Console.WriteLine(d.Name);
//             }
//         }
//         public static void Main(String[] args)
//         {
//             List<One> data = new List<One>()
//             {
//                 new One("Murthy"),
//                 new One("Salaar"),
//                 new One("Data")
//             };
//             Display(data);
//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     class One : IComparable<One>
//     {
//         string name{get;set;}="";
//         int age{get;set;}
//         public One(string Name, int Age)
//         {
//             name = Name;
//             age = Age;
//         }

//         public int CompareTo(One ? other)
//         {
//             if (other == null){
//                 return 1;

//             }
//             else
//             {
//                 return age.CompareTo(other.age);
//             }
//         }

//         public static void Main(String[] arg)
//         {
//             List<One> data = new List<One>()
//             {
//               new One("Murthy",24),
//               new One("Thanu",40),
//               new One("evaro",000)  
//             };
//             data.Sort();
//             foreach(One one in data)
//             {
//                 System.Console.WriteLine($"{one.name}-{one.age}");
//             }
//         }
//     }

// }


// namespace FirstCsharpApp
// {
//     class One
//     {
//         public string Name{get;set;} = "";
//         public int Age{get;set;}
//         public int Salary{get; set;}
//         public One(string name, int age,int salary)
//         {
//             Name = name;
//             Age = age;
//             Salary = salary;
//         }    

//     }
//     class Two : IComparer<One>
//     {
//         public int Compare(One? x,One? y)
//         {
//             if(x==null || y == null)
//             {
//                 return 0;
//             }
//             else return x.Salary.CompareTo(y.Salary);
//         }



//     }
//     class Three
//     {
//         public static void Main(String[] arge)
//         {
//             List<One> data = new List<One>()
//         {
//             new One("Murthy",21,45678),
//             new One("She",21,45678),
//             new One("SomeOne",21,45678)
//         };
//         data.Sort(new Two());
//         foreach(One dat in data)
//             {
//                 System.Console.WriteLine($"{dat.Name}-{dat.Age}-{dat.Salary}");
//             }
//         }

//     }
// }

// namespace FirstCsharpApp
// {
//     class One
//     {
//         public static void Main(String[] args)
//         {
//             ICollection<int> data = new List<int>()
//             {
//                 10, 20, 30, 40, 50
//             };

//             foreach(int num in data)
//             {
//                System.Console.WriteLine(num); 
//             }
//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     delegate void MyDelegate();
//     class One
//     {
//         public static void SayHello()
//         {
//             System.Console.WriteLine("Hello World");
//         }

//         public static void Main(String[] args)
//         {
//             MyDelegate action = SayHello;
//             action();
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     delegate void MyDelegate(string Name);
//     class One
//     {
//         public static string Name{get;set;} = "";
//         public static  void PayBill(string name)
//         {
//             Name = name;
//             System.Console.WriteLine($"Called {Name}");
//         }
//         public static void Main(String[] args)
//         {
//             MyDelegate action = PayBill;
//             action("Rajesh");
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     delegate int MyDelegate(int a, int b);
//     class One
//     {
//         static int PayBill(int price, int GST)
//         {
//            return price+GST; 
//         }
//         static void Main(String[] args)
//         {
//             MyDelegate action = PayBill;
//             int total = action(100,20);
//             System.Console.WriteLine(total);

//         }
//     }
// }

// namespace FirstCsharpApp
// {

//     delegate void MyDelegate();
//     class One
//     {
//         static void PayBill(string name,
//         )
//     }
// }

// Built-in-deleligates

// Action <string> action = name =>
// {
//   System.Console.WriteLine($"And all set {name}");  
// };
// action("Murthy");

// Action action1 = () =>{System.Console.WriteLine("Column");};

// Action <string,int> action2 =  (name,num)=>{
//     System.Console.WriteLine(name);
//     System.Console.WriteLine(num);
// };
// action2("Murthy",24);

// Func<int, int, string> first = (a, b) =>
// {
//     int c = a+b;
//     return $"{c}";
// };
// string knite = first(10,20);
// System.Console.WriteLine(knite);

//Predicate<int> iseven = (number) => number%2==0;

// Predicate<int> Resume = (nu) => nu%2==0;
// System.Console.WriteLine(Resume(10));
// System.Console.WriteLine(Resume(101));

// List<int> data = new List<int>()
// {
//     10, 20, 30, 40, 50
// };

// List<int> new_data = data.FindAll(num => num>25);
// foreach(int num in new_data)
// {
//     System.Console.WriteLine(num);
// }


// List<int> salaries = new List<int>()
// {
//     10,20,30,11,35,21,32,15,17,19
// };
// List<int> Required = salaries
//     .Where(salary => salary>15)
//     .ToList();
// foreach(int num in Required)
// {
//     System.Console.WriteLine(num);
// }

// var hikes = salaries.Select(num => num*2);

// foreach(int num in hikes)
// {
//     System.Console.WriteLine(num);
// }

// namespace FirstCsharpApp
// {
//     class Employee
//     {
//         public int Num { get; set; }
//         public string Name { get; set; } = "";
//         public int Age { get; set; }
//         public int Salary { get; set; }
//         public Employee(int num, string name, int age, int salary)
//         {
//             Name = name;
//             Age = age;
//             Num = num;
//             Salary = salary;
//         }
//     }
//     class Two
//     {
//         public static void Main(String[] args)
//         {
//             List<Employee> employees = new List<Employee>
// {
//     new Employee(1, "Murthy", 22, 50000),
//     new Employee(2, "Rahul", 28, 30000),
//     new Employee(3, "Arun", 23, 70000),
//     new Employee(4, "Kiran", 30, 25000),
//     new Employee(5, "Suresh", 28, 60000)
// };

//             // var result = employees
//             //     .Where(e => e.Salary > 30000)
//             //     .OrderBy(e => e.Name)
//             //     .Select(e => e.Name);

//             //     foreach(string name in result)
//             // {
//             //     System.Console.WriteLine(name);
//             // }
//             // var result = employees.First(employee => employee.Salary>60000);
//             // System.Console.WriteLine(result.Name);
//             // var result = employees.FirstOrDefault(e => e.Age>40);
//             // if (result != null)
//             // {
//             //     System.Console.WriteLine(result.Name);

//             // }
//             // else
//             // {
//             //     System.Console.WriteLine("Nothing");
//             // }

//             // Employee employee = employees.Single(e => e.Num==6);
//             // System.Console.WriteLine(employee.Name);

//             // Employee? employee = employees.SingleOrDefault(e => e.Num==1);
//             // if (employee != null)
//             // {
//             //     System.Console.WriteLine(employee.Name);
//             // }
//             // else
//             // {
//             //     System.Console.WriteLine("Nothing");
//             // }
//             // var employee = employees.Any(e => e.Salary>50000);
//             // System.Console.WriteLine(employee);
//             // var employee = employees.All(e => e.Salary>50000);
//             // System.Console.WriteLine(employee);
//             // var employee = employees.GroupBy(e => e.Age);
//             // foreach(var group in employee)
//             // {   
//             //     System.Console.WriteLine("Group");
//             //     foreach(var data in group)
//             //     {
//             //         System.Console.WriteLine(data.Name);
//             //     }
//             // }
//             // var employee = employees
//             //     .OrderBy(e => e.Age)
//             //     .ThenBy(e => e.Name)
//             //     .ThenBy(e => e.Salary);
//             //     // .OrderByDescending(e => e.Num);

//             // foreach (var item in employee)
//             // {
//             //     System.Console.WriteLine(item.Name);
//             // }
//             //     List<int> nums = new List<int>()
//             //     {
//             //         10, 20, 30, 50, 30, 40, 20, 10
//             //     };
//             //     var data = nums.Distinct();
//             //     // foreach (var item in data)
//             //     // {
//             //     //     System.Console.WriteLine(item);
//             //     // }
//             //     var refine = data
//             //         .Skip(2)
//             //         .Take(2);
//             //     foreach(var sa in refine)
//             // {
//             //     System.Console.WriteLine(sa);
//             // }

//             // var dicdata = employees.ToDictionary(e => e.Num);
//             // for(int i = 1; i <= dicdata.Count; i++)
//             // {
//             //     // System.Console.WriteLine(i);
//             //     System.Console.WriteLine(dicdata[i]);
//             //     System.Console.WriteLine(dicdata[i].Name);

//             // }
//             // var data = 
//             //     from e in employees
//             //     where e.Salary>50000
//             //     orderby e.Name
//             //     select e.Name;

//             // foreach(var soc in data)
//             // {
//             //     System.Console.WriteLine(soc);
//             // }

//             // List<int> nums = new List<int>()
//             // {
//             //     10, 20, 30, 40, 50
//             // };
//             // var nuns = nums.Where(n => n>25).ToList();
//             // nums.Add(35);
//             // foreach(int num in nuns)
//             // {
//             //     System.Console.WriteLine(num);
//             // }
//             // List<int> nums = new List<int>()
//             // {
//             //     10, 20, 30, 40, 50
//             // };
//             // var nuns = nums.Where(n => n>25);
//             // nums.Add(35);
//             // foreach(int num in nuns)
//             // {
//             //     System.Console.WriteLine(num);
//             // }



//         }




//     }

// }


// namespace FirstCsharpApp
// {
//     class One
//     {
//         // static async Task Main(String[] args)
//         // {
//         //     System.Console.WriteLine("Main Started");
//         //     Task task = GetData();
//         //     System.Console.WriteLine("Doing other work");
//         //     await task;
//         //     System.Console.WriteLine("Completed");

//         // }
//         // static async Task GetData()
//         // {
//         //     System.Console.WriteLine("Im Doing well");

//         //     await Task.Delay(3000);

//         //     System.Console.WriteLine("Thread returned");
//         // }


//         static async Task Main(String[] args)
//         {
//             // System.Console.WriteLine("Thread started");
//             // string name = Console.ReadLine()!;
//             // Task<int> task = Getdata(name);
//             // System.Console.WriteLine("still loading");
//             // var result = await task;
//             // System.Console.WriteLine(result);
//             // System.Console.WriteLine("Task completed");

//             System.Console.WriteLine("Thread Started");
//             Task<long> task = Task.Run(() =>
//             {   long total = 0;
//                 for(long i = 0; i <= 10000000000; i++)
//                 {
//                     total+=i;
//                 }
//                 return total;
//             });
//             while (!task.IsCompleted)
//             {
//                 System.Console.WriteLine("Main thread is still working in the background");
//                 await Task.Delay(1000);
//             }

//             long res = await task;
//             System.Console.WriteLine(res);
//             System.Console.WriteLine("Completed");


//         }

//         static async Task<int> Getdata(string name)
//         {
//             System.Console.WriteLine("Loading data");
//             Dictionary<string,int> data = new Dictionary<string, int>();
//             data.Add("Murthy",6000);
//             data.Add("She",6300);

//            await Task.Delay(5000);

//            if(data.TryGetValue(name, out int salary))
//             {
//                 return salary;
//             }
//             return (0);


//         }




//         //
//     }
// }

// namespace FirstCsharpApp
// {
//     class One
//     {
//         static async Task Main(String[] args)
//         {
//             System.Console.WriteLine("work started");
//             // await Method1();
//             // await Method2();
//             // await Method3();
//             Task<string> task1 = Method1();
//             Task <int> task2 = Method2();
//             Task <int> task3 = Method3();
//             await Task.WhenAny(task1,task2,task3);
//             System.Console.WriteLine("First OP completed");
//             // System.Console.WriteLine(await task1);
//             // System.Console.WriteLine(await task2);
//             // System.Console.WriteLine(await task3);

//             System.Console.WriteLine("Work ended");
//         }
//         static async Task<string> Method1()
//         {
//             System.Console.WriteLine("Started m1");
//             await Task.Delay(2900);
//             System.Console.WriteLine("completed m1");
//             // return Task.FromResult("Murthy");
//             return "Murthy";
//         }
//         static async Task<int> Method2()
//         {
//             System.Console.WriteLine("m2 started");
//             await Task.Delay(3500);
//             System.Console.WriteLine("m2 ended");
//             return (10);
//         }
//         static async Task<int> Method3()
//         {
//             System.Console.WriteLine("M3 started");
//             await Task.Delay(3000);
//             System.Console.WriteLine("m3 ended");
//             return 20;
//         }
//         // static async Task Method1()
//         // {
//         //     System.Console.WriteLine("Started m1");
//         //     await Task.Delay(3000);
//         //     System.Console.WriteLine("completed m1");
//         // }
//         // static async Task Method2()
//         // {
//         //     System.Console.WriteLine("m2 started");
//         //     await Task.Delay(3000);
//         //     System.Console.WriteLine("m2 ended");
//         // }
//         // static async Task Method3()
//         // {
//         //     System.Console.WriteLine("M3 started");
//         //     await Task.Delay(3000);
//         //     System.Console.WriteLine("m3 ended");
//         // }



//     }
// }
// namespace FirstCsharpApp
// {
//     class One
//     {
//         static async Task Main(String[] args)
//         {
//             System.Console.WriteLine("work started");
//             // await Method1();
//             // await Method2();
//             // await Method3();
//             Task<string> task1 = Method1();
//             Task <int> task2 = Method2();
//             Task <int> task3 = Method3();
//             await Task.WhenAll(task1,task2,task3);
//             System.Console.WriteLine(await task1);
//             System.Console.WriteLine(await task2);
//             System.Console.WriteLine(await task3);

//             System.Console.WriteLine("Work ended");
//         }
//         static async Task<string> Method1()
//         {
//             System.Console.WriteLine("Started m1");
//             await Task.Delay(3000);
//             System.Console.WriteLine("completed m1");
//             // return Task.FromResult("Murthy");
//             return "Murthy";
//         }
//         static async Task<int> Method2()
//         {
//             System.Console.WriteLine("m2 started");
//             await Task.Delay(3000);
//             System.Console.WriteLine("m2 ended");
//             return (10);
//         }
//         static async Task<int> Method3()
//         {
//             System.Console.WriteLine("M3 started");
//             await Task.Delay(3000);
//             System.Console.WriteLine("m3 ended");
//             return 20;
//         }
//         // static async Task Method1()
//         // {
//         //     System.Console.WriteLine("Started m1");
//         //     await Task.Delay(3000);
//         //     System.Console.WriteLine("completed m1");
//         // }
//         // static async Task Method2()
//         // {
//         //     System.Console.WriteLine("m2 started");
//         //     await Task.Delay(3000);
//         //     System.Console.WriteLine("m2 ended");
//         // }
//         // static async Task Method3()
//         // {
//         //     System.Console.WriteLine("M3 started");
//         //     await Task.Delay(3000);
//         //     System.Console.WriteLine("m3 ended");
//         // }



//     }
// }


// namespace FirstCsharpApp
// {
//     class One
//     {
//         public static async Task Main(String[] args)
//         {
//             // int num = 0;
//             // try
//             // {
//             //     int res = 10/num;
//             //     System.Console.WriteLine(res);
//             // }
//             // catch (Exception e)
//             // {

//             //     System.Console.WriteLine(e.Message);
//             // }
//             try
//             {
//                 // Task task = GetData();
//                 await GetData();
//                 System.Console.WriteLine("stunning");
//             }
//             catch (Exception e)
//             {
//                 System.Console.WriteLine(e.Message);
//             }



//         //
//         }
//         static async Task GetData()
//         {
//             System.Console.WriteLine("Started");
//             await Task.Delay(3000);
//             System.Console.WriteLine("Ended");
//             throw new Exception("Server loading failed");
//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     class One
//     {
//         public static async Task Main(String[] args)
//         {
//             CancellationTokenSource token = new CancellationTokenSource();
//             try
//             {
//                 await GetRes();
//             }
//             catch (Exception e)
//             {

//                 System.Console.WriteLine(e.Message);
//                 token.Cancel();
//             }
//             token.Dispose();
//         }
//         static async Task GetRes()
//         {
//             System.Console.WriteLine("Hmm");
//             System.Console.Write("Enter Number:");
//             int num = Convert.ToInt32(Console.ReadLine())!;
//             if (num <= 0)
//             {

//             }
//             else
//             {
//                 System.Console.WriteLine("Y'r champ");
//             }
//             System.Console.WriteLine("Forget and enjoy");

//         }
//     }
// }

// namespace FirstCsharpApp
// {
//     class One
//     {
//         static async Task Main(String[] args)
//         {
//             CancellationTokenSource token = new CancellationTokenSource();

//             Task task = GetData(token.Token);

//             await Task.Delay(7000);

//             token.Cancel();

//             try
//             {
//                 await task;
//                 System.Console.WriteLine("Task Completed");
//             }
//             catch(TaskCanceledException)
//             {
//                 System.Console.WriteLine("Canceled Task");
//             }

//         }
//         static async Task GetData(CancellationToken token)
//         {
//             System.Console.WriteLine("Ready");
//             await Task.Delay(5000,token);
//             System.Console.WriteLine("Ended");

//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     class One
//     {
//         public static void Main(String[] args)
//         {
//             // try
//             // {

//             //     System.Console.Write("Enter num1: ");
//             //     int num1 = Convert.ToInt32(Console.ReadLine());
//             //     System.Console.Write("Enter num2: ");
//             //     int num2 = Convert.ToInt32(Console.ReadLine());
//             //     int num3 = num1 / num2;
//             //     System.Console.WriteLine(num3);
//             // }
//             // catch (FormatException)
//             // {
//             //     System.Console.WriteLine("Input format wrong");
//             // }
//             // catch (DivideByZeroException)
//             // {
//             //     System.Console.WriteLine("Zero division error");
//             // }
//             // catch (Exception e)
//             // {
//             //     System.Console.WriteLine($"General {e.Message}");
//             // }
//             // finally
//             // {
//             //     System.Console.WriteLine("Exicution completed");
//             // }

//                 int age = 150;
//             try
//             {
//                 if (age <= 18)
//                 {
//                     throw new Exception("Age must be Greaterthan 18");
//                 }
//                 else
//                 {
//                     System.Console.WriteLine("Yeah uhhhh ready to vote");
//                 }
//             }
//             catch(Exception e)
//             {
//                 System.Console.WriteLine(e.Message);
//             }


//             //
//         }
//     }
// }


// namespace FirstCsharpApp
// {
//     class InsufficientBalanceException : Exception
//     {
//         public InsufficientBalanceException(string msg):base(msg)
//         {

//         }
//     }
//     class Banking
//     {
//         int balance = 5000;
//         public void Withdraw(int amount)
//         {
//             if (amount < balance)
//             {
//                 balance-=amount;
//                 System.Console.WriteLine("Withdraw success");
//                 System.Console.WriteLine($"Remaining{balance}");
//             }
//             else
//             {
//                 System.Console.WriteLine(balance);
//                 throw new InsufficientBalanceException("Balence thakkuvga unnayi babai");

//             }
//         }
//     }
//     class Caller
//     {
//         public static void Main(String[] args)
//         {
//             Banking obj = new Banking();

//             try
//             {
//                obj.Withdraw(7000); 
//             }
//             catch(Exception e)
//             {
//                 System.Console.WriteLine(e.Message);
//             }

//         }
//     }
// }


namespace FirstCsharpApp
{
    class One
    {
        public static void Main(String[] args)
        {
            // FileStream fs = File.Create("sample.txt");
            FileStream fs = File.Open("sample.txt", FileMode.Open, FileAccess.ReadWrite);
            // byte[] data = Encoding.UTF8.GetBytes("Hello World");
            // fs.Write(data,0,data.Length);
            // // fs.Write("Hello world");
            // fs.Close();
            byte[] encoded = new byte[fs.Length];
            fs.ReadExactly(encoded,0,encoded.Length);
            string decoded_data = Encoding.UTF8.GetString(encoded);
            System.Console.WriteLine(decoded_data);
            
        }
    }
}