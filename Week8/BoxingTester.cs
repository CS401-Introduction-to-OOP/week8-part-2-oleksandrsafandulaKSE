namespace Week8;

public class BoxingTester
{
    public static void Test()
    {
        int a = 10; // valuetype

        Console.WriteLine(a); //we print value type
        
        object obj = a; //boxing 
        Console.WriteLine(obj); //we print ref type
        
        a = (int)obj; //unboxing 
        
        //explanation
        //value type stores in stack
        //ref type stores in heap
        
        Console.WriteLine(obj);
        Console.WriteLine(a);
        

    }
}