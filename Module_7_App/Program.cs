using Module_7_App;
using System;

class Program
{
    static void Main(string[] args)
    {
        Man<int> DarkLord = new Man<int>(123, "Tom Riddle");
        Company<Man<int>> MagicMinistry = new Company<Man<int>>(DarkLord);

        Console.WriteLine(MagicMinistry.CEO.Id);
        Console.WriteLine(MagicMinistry.CEO.Name);
    }
   
}