using Module_7_App;
using System;

class Program
{
    static void Main(string[] args)
    {
        BaseClass baseClass = new BaseClass();
        DerivedClass derivedClass = new DerivedClass();

        baseClass.Display();
        derivedClass.Display();
        ((BaseClass)derivedClass).Display();
    }
}