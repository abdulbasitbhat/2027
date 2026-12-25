
//Class Concept (attributes, methods, this
class Car
{
    public string color; 
    public int maxSpeed;

    public Car()
    {
       color = "red";
       maxSpeed = 200;
    }

    public Car(string color, int maxSpeed)
    {
        this.color = color;   //wont work without this as color will be parameter, not class variable
        this.maxSpeed = maxSpeed;
    }
    public void Throttle()
    {
        Console.WriteLine("Accelerating");
    }

    public void Print()
    {
        Console.WriteLine($"Color: {color}, Max Speed: {maxSpeed}");
    }
}

//private attribute and its getter setter shortcut, public attribute and its getter setter shortcut
class Car2
{
    //default is private    string model means private string model
    //private string model = "Mustang";
    //public string model = "Mustang";

    //private string? Name { get; set; } // Makes both Name var and it getters and setter private

    private string? _name;
    public string? Name
    {
        get { return _name;  }
        set { _name = value; }
    }

    public string? Color { get; set; }
}

//Static variable inside class (part of class, not object, shared among all objects)
class Car3
{
    public string model;
    public static int count = 0;

    public Car3(string model)
    {
        this.model = model;
        count++;
    }
}

//Static method inside class
//Static method cant access non static fields like calcName
class Calculator
{
    public string calcName = "Casio";
    public static int Add(int a, int b)
    {
        return a + b;
    }
}


//Inheritance
class Vehicle
{
    public string brand = "Ford";
    public void Honk()
    {
        Console.WriteLine("Honk, Honk");
    }
}

class Car4 : Vehicle
{
    public string modelName = "Mustang";
}



//Inheritance (anomaly)
class Animal
{
    public void AnimalSound()
    {
        Console.WriteLine("The animal makes a sound");
    }
}

class Dog : Animal
{
    public void AnimalSound()
    {
        Console.WriteLine("The dog says: bow bow");
    }
}

class Cat : Animal
{
    public void AnimalSound()
    {
        Console.WriteLine("The cat says: meow meow");
    }
}

//Inheritance (anomaly fix: using virtual)
class Animal1
{
    public virtual void AnimalSound()
    {
        Console.WriteLine("The animal makes a sound");
    }
}

class Dog1 : Animal1
{
    public override void AnimalSound()
    {
        Console.WriteLine("The dog says: bow bow");
    }
}

class Cat1 : Animal1
{
    public override void AnimalSound()
    {
        Console.WriteLine("The cat says: meow meow");
    }
}

//abstract class
abstract class Animal2
{
    public abstract void AnimalSound();
    public void Sleep()
    {
        Console.WriteLine("Zzz");
    }
}

class Dog2 : Animal2
{
    public override void AnimalSound()
    {
        Console.WriteLine("The dog says: bow bow");
    }
}

class Cat2 : Animal2
{
    public override void AnimalSound()
    {
        Console.WriteLine("The cat says: meow meow");
    }
}

//Interface
interface IAnimal3
{
    void AnimalSound(); // interface method (does not have a body)
    void Run(); // interface method (does not have a body)
}

class Dog3 : IAnimal3
{
    public void AnimalSound()
    {
        Console.WriteLine("The dog says: bow bow");
    }
    public void Run()
    {
        Console.WriteLine("Running");
    }
}

class Cat3 : IAnimal3
{
    public void AnimalSound()
    {
        Console.WriteLine("The cat says: meow meow");
    }
    public void Run()
    {
        Console.WriteLine("Running");
    }
}

//Mutiple Interfaces
interface IFirstInterface
{
    void MyMethod(); // interface method
}

interface ISecondInterface
{
    void MyOtherMethod(); // interface method
}

class DemoClass : IFirstInterface, ISecondInterface
{
    public void MyMethod()
    {
        Console.WriteLine("Some text...");
    }
    public void MyOtherMethod()
    {
        Console.WriteLine("Some other text...");
    }
}

//Enum
enum Months
{
    January,    // 0
    February,   // 1
    March,      // 2
    April,      // 3
    May,        // 4
    June,       // 5
    July        // 6
}

enum Months1
{
    January,    // 0
    February,   // 1
    March = 6,  // 6
    April,      // 7
    May,        // 8
    June,       // 9
    July        // 10
}

enum Level
{
    Low,
    Medium,
    High
}

//Struct
struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}





class MyProgram
{
    public static void Main(string[] args)
    {
        Car car_obj = new Car();
        Console.WriteLine(car_obj.color);
        car_obj.Throttle();

        Car car_obj2 = new Car("blue",180);
        car_obj2.Print();

        Car2 car2_obj = new Car2();
        //Console.WriteLine(car2_obj.Name);
        car2_obj.Name = "Mustang";
        car2_obj.Color = "red";
        Console.WriteLine(car2_obj.Name);
        Console.WriteLine(car2_obj.Color);


        Car3 car3_obj = new Car3("Mustang");
        Car3 car3_obj1 = new Car3("Chevrolette");
        Car3 car3_obj2 = new Car3("Mercedes");

        Console.WriteLine(Car3.count);

        Console.WriteLine(Calculator.Add(5, 4));


        Car4 myCar = new Car4();
        myCar.Honk();
        Console.WriteLine(myCar.brand + " " + myCar.modelName);


        Animal myAnimal = new Animal();  // Create an Animal object
        Animal myDog = new Dog();  // Create a Dog object
        Animal myCat = new Cat();  // Create a Cat object

        myAnimal.AnimalSound();
        myDog.AnimalSound();
        myCat.AnimalSound();

        /*
         The animal makes a sound
         The animal makes a sound
         The animal makes a sound
         */


        Animal1 myAnimal1 = new Animal1();
        Animal1 myDog1 = new Dog1();
        Animal1 myCat1 = new Cat1();

        myAnimal1.AnimalSound();
        myDog1.AnimalSound();
        myCat1.AnimalSound();

        /*
         The animal makes a sound
         The dog says: bow bow
         The cat says: meow meow
         */


        //Animal2 myObj = new Animal2(); //Error: Abstract class
        Animal2 myDog2 = new Dog2();
        Animal2 myCat2 = new Cat2();

        myDog2.AnimalSound();
        myCat2.AnimalSound();

        /*
         The animal makes a sound
         The dog says: bow bow
         The cat says: meow meow
         */

        IAnimal3 myDog3 = new Dog3();  // Create a Dog object
        IAnimal3 myCat3 = new Cat3();  // Create a Cat object

        myDog3.AnimalSound();
        myCat3.AnimalSound();

        /*
         The animal makes a sound
         The dog says: bow bow
         The cat says: meow meow
         */

        DemoClass myObj = new DemoClass();
        myObj.MyMethod();
        myObj.MyOtherMethod();


        int myNum = (int)Months.April;
        Console.WriteLine(myNum);

        Level myVar1 = Level.Medium;
        switch (myVar1)
        {
            case Level.Low:
                Console.WriteLine("Low level");
                break;
            case Level.Medium:
                Console.WriteLine("Medium level");
                break;
            case Level.High:
                Console.WriteLine("High level");
                break;
        }


        Point p = new Point(10, 20);
        Console.WriteLine("X: " + p.X + ", Y: " + p.Y);
    }
}
