using System;  //namespace System.  Console is a static class inside with WriteLine function
using System.Text; //For Stringbuilder
using System.Linq; //array_name.Max()
using System.IO;  //files
using System.Linq;
using System.Collections.Generic;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args){
            Basics.Printing();  //Static functions are not part of obj but are part of class, so can be used directly. Its shared across all objects, if it was a variabnle like ststic int count, and any object changed it, all object will get it as updated.
            Basics.Types();
            Basics.Casting();
            Basics.Maths();
            Basics.Conditionals();
            Basics.Looping();
            Basics.Strings();
            Basics.Arrays();


            Methods.MyMethod();
            Methods.MyMethod2("Abdul");
            Methods.MyMethod3("Abdul", 26);
            Methods.MyMethod4();
            Methods.MyMethod5(2);
            Methods.MyMethod6(child3: "John", child1: "Liam", child2: "Jenny");
            Methods.PlusMethod(10, 2);
            Methods.PlusMethod(10.6, 12.8);
            Methods.ShareCoinsPublic();
            Methods.AddPointsPublic();
            Methods.Countdown(5);


      
        }

        
    }




    class Basics{
        public static void Printing(){
            Console.WriteLine("Hello World!");
            Console.WriteLine("I am Learning C#");
            Console.Write("Hello World! ");
            Console.Write("I will print on the same line.\n");
            Console.WriteLine("Enter something");
            var input_val = Console.ReadLine();
            Console.WriteLine($"{input_val}");
        }

        public static void Types(){
            int int_val = 10;
            long long_val = 1000000000000;
            float float_val = 10.88f;
            double double_val = 12.89d;
            decimal decimal_val = 388.8883299111212m;
            bool bool_val = true;
            string string_val = "String val";
            char char_val = 'A';

            int a = 10, b = 20, c = 30;
            int x,y,z;
            x = y = x = 50;

            const int const_num = 10;
            //const_num = 4 //Error

            var v = 10;  //Compile time type set
            //v = 10.1  //Error

            int? score = null; //Nullable int
            bool has = score.HasValue;

            int points = score ?? 0; //fallback
            Console.WriteLine(score.GetValueOrDefault());    // 0
            Console.WriteLine(score.GetValueOrDefault(10));  // 10

            string name = null;

            int length = name?.Length ?? 0;
        }

        public static void Casting(){
            //Implicit
            //char -> int -> long -> float -> double
            char x = 'A';
            int y = x;
            long z = y;
            float a = z;
            double b = a;

            Console.WriteLine($"char: {x},int: {y},long: {z},float: {a},double: {b} ");

            //Explicit
            //double -> float -> long -> int -> char
            double c = b;
            float d = (float) c;
            long e = (long) d;
            int f = (int) e;
            char g = (char) f;
            Console.WriteLine($"double: {c},float: {d},long: {e},int: {f},char: {g} ");

            //Explicit using Convert
            string rawScore = "85";
            int score = Convert.ToInt32(rawScore);
            double ratio = Convert.ToDouble(score);
            bool isActive = Convert.ToBoolean(1);
            string label = Convert.ToString(isActive);
        }

        public static void Maths(){
            var a = Math.Max(5,10);
            var b = Math.Min(5,10);
            var c = Math.Sqrt(10);
            var e = Math.Abs(-12);
            var f = Math.Round(9.99);
        }

        public static void Strings(){
            string s = "Hi";
            int len_s = s.Length;
            string upper = s.ToUpper();
            string lower = s.ToLower();
            string a = " Abdul";
            string greeting = s + a;
            string greeting1 = string.Concat(s,a);
            char b = a[2];
            int ind = a.IndexOf("d");
            string sub_str = a.Substring(1,4); //ind, length
            string complex = "Hi, \\slash, \'asp, \"quote";
            string txt = "I love apples";
            bool apples = txt.Contains("apples"); //True
            bool starts_sith = txt.StartsWith("I ");
            bool ends_with = txt.EndsWith("es");
            string txt2 = txt.Replace("apples","oranges");
            Console.WriteLine($"txt {txt}, txt2 {txt2}");//?
            string trim = a.Trim();
            string trim_start = a.TrimStart();
            string trim_end = a.TrimEnd();
            
            StringBuilder sb = new StringBuilder("Hello");
            sb.Append(" World");
            sb.Insert(2,"eeee");
            sb.Replace("World","World! abcde");
            sb.Remove(7,4);  //ind,length

            string string_sb = sb.ToString();

            List<int> scores = new List<int> { 45, 80, 62, 30, 95 };
            var passed = scores.Where(s => s >= 50);
            Console.WriteLine(string.Join(", ", passed));
        }

        public static void Conditionals(){
            int a = 10;
            int b = 20;
            if(a<b){
                Console.WriteLine("");
            }
            else if(a>b){
                Console.WriteLine("");
            }
            else{
                Console.WriteLine("");
            }

            string result = (a<b) ? "smaller" : "larger"; 

            switch(a){
                case 10:
                    Console.WriteLine("10");
                    break;
                case 20:
                    Console.WriteLine("20");
                    break;
                default:
                    break;
            }
        }

        public static void Looping(){
            int a = 5;
            while(a > 0){
                a--;
            }

            do{
                Console.WriteLine("at least 1 times");
                a--;
            }while(a>0);

            for(int i=0;i<5;i++){
                Console.WriteLine("");
            }

            for(int i=0;i<5;i++){
                if(i == 2){
                    continue; //skip 2
                }
                if(i== 4){
                    break;  //exit loop at 4
                }
                Console.WriteLine("");
            }

            string[] cars = {"Volvo", "BMW", "Ford", "Mazda"};
            for (int i = 0; i < cars.Length; i++) 
            {
              Console.WriteLine(cars[i]);
            }
            
            foreach (string i in cars) 
            {
              Console.WriteLine(i);
            }

            Array.Sort(cars);
            
        }

        public static void Arrays(){
            string[] cars = {"Volvo", "BMW", "Ford", "Mazda"};
            int[] myNum = {10, 20, 30, 40};
            string first_car = cars[0];
            cars[0] = "Porsche";

            string[] cars1 = new string[4];
            string[] cars2 = new string[4] {"Volvo", "BMW", "Ford", "Mazda"};
            string[] cars3 = new string[] {"Volvo", "BMW", "Ford", "Mazda"};
            string[] cars4 = {"Volvo", "BMW", "Ford", "Mazda"}; 

            int[] myNumbers = {5, 1, 8, 9};
            Console.WriteLine(myNumbers.Max());  // returns the largest value
            Console.WriteLine(myNumbers.Min());  // returns the smallest value
            Console.WriteLine(myNumbers.Sum());  // returns the sum of elements
        
            int[,] numbers = { {1, 4, 2}, {3, 6, 8} };   
            Console.WriteLine(numbers[0, 2]);  // Outputs 2
            numbers[0, 0] = 5;

            for (int i = 0; i < numbers.GetLength(0); i++) 
            { 
              for (int j = 0; j < numbers.GetLength(1); j++) 
              { 
                Console.WriteLine(numbers[i, j]); 
              } 
            }  

            
        }
}


    class Methods
    {
        public static void MyMethod()
        {
            Console.WriteLine("Hi");
        }

        public static void MyMethod2(string fname)
        {
            Console.WriteLine(fname);
        }

        public static void MyMethod3(string fname, int age)
        {
            Console.WriteLine(fname + " is " + age);
        }

        public static void MyMethod4(string country = "Norway")
        {
            Console.WriteLine(country);
        }

        public static int MyMethod5(int x)
        {
            return 5 + x;
        }

        public static void MyMethod6(string child1, string child2, string child3)
        {
            Console.WriteLine("The youngest child is: " + child3);
        }
      
        public static void AddPointsPublic()
        {
            int points = 0;
            AddPoints(ref points);
            Console.WriteLine("Outside the method: " + points);
        }

        static void AddPoints(ref int points)
        {
            points = points + 10;
            Console.WriteLine("Inside the method: " + points);
        }
        /*
        Pass refernce and not a copy, any change here makes change in caller var
          Call
          int score = 5;
          AddPoints(ref score);
        */
        public static void ShareCoinsPublic()
        {
            int left;
            int each = ShareCoins(17, 5, out left);
            Console.WriteLine("Each player gets " + each + " coins");
            Console.WriteLine("Coins left: " + left);
        }

        static int ShareCoins(int coins, int players, out int left)
        {
            left = coins % players;
            return coins / players;
        }
        /*
          Extra return
          Call
          int left;
          int each = ShareCoins(17, 5, out left);
          Console.WriteLine("Each player gets " + each + " coins");
          Console.WriteLine("Coins left: " + left);
        */

        bool success = int.TryParse("123", out int number);

        //Overloading
        public static int PlusMethod(int x, int y)
        {
            return x + y;
        }

        public static double PlusMethod(double x, double y)
        {
            return x + y;
        }

        //Recursion
        public static void Countdown(int number)
        {
            if (number > 0)
            {
                Console.WriteLine(number);
                Countdown(number - 1);
            }
        }

    }






    class Advanced
    {
        static void Files()
        {
            string txt = "abc";
            File.WriteAllText("file.txt", txt);
            string txt2 = File.ReadAllText("file.txt");
        }

        static void Datetimes()
        {
            DateTime date = new DateTime(2025, 3, 14); // 3/14/2025 12:00:00 AM
            DateTime meeting = new DateTime(2025, 3, 14, 15, 30, 0);
            // 3/14/2025 3:30:00 PM

            DateTime myDate = new DateTime(2025, 3, 14);
            Console.WriteLine(myDate.Year);       // 2025
            Console.WriteLine(myDate.Month);      // 3
            Console.WriteLine(myDate.Day);        // 14
            Console.WriteLine(myDate.DayOfWeek);  // Friday

            Console.WriteLine(DateTime.Now);
            Console.WriteLine(DateTime.Today);

            DateTime myDate1 = new DateTime(2025, 3, 14, 15, 30, 0);
            Console.WriteLine(myDate1.ToString("yyyy-MM-dd"));         // 2025-03-14
            Console.WriteLine(myDate1.ToString("HH:mm"));              // 15:30
            Console.WriteLine(myDate1.ToString("dddd dd MMMM yyyy"));  // Friday 14 March 2025

            DateTime start = new DateTime(2025, 3, 14);
            DateTime end = start.AddDays(20);
            Console.WriteLine(end.ToString("yyyy-MM-dd"));  // 2025-04-03

            DateTime myDate2 = new DateTime(2025, 3, 14);
            Console.WriteLine(myDate2.AddMonths(2).ToString("yyyy-MM-dd"));  // 2025-05-14
            Console.WriteLine(myDate2.AddYears(1).ToString("yyyy-MM-dd"));   // 2026-03-14
            Console.WriteLine(myDate2.AddDays(-7).ToString("yyyy-MM-dd"));   // 2025-03-07
            DateTime today = new DateTime(2025, 3, 14);
            DateTime birthday = new DateTime(2025, 7, 1);
            TimeSpan wait = birthday - today;
            Console.WriteLine(wait.Days);  // 109

            DateTime deadline = new DateTime(2025, 3, 31);
            DateTime today1 = new DateTime(2025, 3, 14);

            if (today1 < deadline)
            {
                Console.WriteLine("You still have time.");
            }
            else
            {
                Console.WriteLine("Too late!");
            }
        }

        static void Lambdas()
        {
            Func<int, int> multBy2 = x => x * 2; //int as input and int as return. last is return type
            Func<int, int, int> add = (a, b) => a + b;

            //Without return type
            Action<string> greet = name => Console.WriteLine("Hello " + name);

            List<int> scores = new List<int> { 8, 15, 3, 22, 11 };
            List<int> highScores = scores.FindAll(s => s > 10);

            List<string> cars = new List<string> { "Volvo", "BMW", "Ford" };
            cars.ForEach(car => Console.WriteLine(car));
        }

        static void Linq()
        {
            List<int> scores = new List<int> { 45, 80, 62, 30, 95 };
            Console.WriteLine(scores.Sum());
            Console.WriteLine(scores.Min());
            Console.WriteLine(scores.Max());

            var passed = scores.Where(s => s >= 50); //Lambda inside

            List<string> cars = new List<string> { "Volvo", "BMW", "Ford", "Mazda" };
            var sorted = cars.OrderBy(c => c);
            Console.WriteLine(string.Join(", ", sorted));  // BMW, Ford, Mazda, Volvo
            var abc = cars.OrderBy(c => c.Length);

            // List<int> scores = new List<int> { 45, 80, 62, 30, 95 };
            var highFirst = scores.OrderByDescending(s => s);
            Console.WriteLine(string.Join(", ", highFirst));  // 95, 80, 62, 45, 30

            // List<int> scores = new List<int> { 45, 80, 62, 30, 95 };
            Console.WriteLine(scores.Count(s => s >= 50));  // 3
            Console.WriteLine(scores.Sum());                // 312
            Console.WriteLine(scores.Average());            // 62.4
            Console.WriteLine(scores.Min());                // 30
            Console.WriteLine(scores.Max());                // 95
            Console.WriteLine(scores.First(s => s >= 50));  // 80

            // List<int> scores = new List<int> { 45, 80, 62, 30, 95 };
            var result = scores.Where(s => s >= 50).OrderBy(s => s);
            Console.WriteLine(string.Join(", ", result));  // 62, 80, 95

            // List<int> scores = new List<int> { 45, 80, 62, 30, 95 };
            List<int> passed1 = scores.Where(s => s >= 50).ToList();
            passed1.Add(70);
            Console.WriteLine(string.Join(", ", passed1));  // 80, 62, 95, 70

            // List<int> scores = new List<int> { 45, 80, 62, 30, 95 };
            var passed2 = from s in scores where s >= 50 select s;
            Console.WriteLine(string.Join(", ", passed2));  // 80, 62, 95

        }

    }





    class GenericClass<T>
    {
        public T content;
    }

    class Generics
    {
        static void Print<T>(T value)
        {
            Console.WriteLine(value);
        }
        /*
        Print(25);
        Print("Hi");
        Print(true);
        */

        static void GenericClassUse()
        {
            GenericClass<int> int_class = new GenericClass<int>();
            int_class.content = 10;

            GenericClass<string> string_class = new GenericClass<string>();
            string_class.content = "hello";

            /*
            Other examples
                List<string> cars = new List<string>();  // T is string
                List<int> scores = new List<int>();      // T is int

                Dictionary<string, int> ages = new Dictionary<string, int>();  // TKey is string, TValue is int
            */
        }
    }




    class Errors
    {
        static void ExceptionHandling1()
        {
            try
            {
                int[] myNumbers = { 1, 2, 3 };
                Console.WriteLine(myNumbers[10]);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("The 'try catch' is finished.");
            }
        }
        static void ExceptionHandling2(int age)
        {
            if (age < 18)
            {
                throw new ArithmeticException("Access denied - You must be at least 18 years old.");
            }
            else
            {
                Console.WriteLine("Access granted - You are old enough!");
            }
        }

    }
}
