
using Week8;

class Program
{
    public static void Main()
    {
        // Value type demo
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;
// TODO: modify p2 and print both p1 and p2

            p2.X = 777;
            
            p1.Print();
            p2.Print();
            Console.WriteLine();
// Reference type demo
        PointRef r1 = new PointRef { X = 1, Y = 2 };
        PointRef r2 = r1;
// TODO: modify r2 and print both r1 and r2
        r2.X = 777;
        r1.Print();
        r2.Print();
        Console.WriteLine();
// Boxing demo
        BoxingTester.Test();
    }
    
}