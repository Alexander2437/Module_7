using Module_7_App;
using System;

class Program
{
    static void Main(string[] args)
    {
        int num1 = 7;
        int num2 = -3;
        int num3 = 0;

        Console.WriteLine(num1.GetNegative());
        Console.WriteLine(num1.GetPositive());
        Console.WriteLine();
        Console.WriteLine(num2.GetNegative());
        Console.WriteLine(num2.GetPositive());
        Console.WriteLine();
        Console.WriteLine(num3.GetPositive());
        Console.WriteLine(num3.GetNegative());
    }
   
}