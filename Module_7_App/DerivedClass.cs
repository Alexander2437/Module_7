using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_7_App
{
    internal class DerivedClass : BaseClass
    {
        public override void Display()
        {
            //base.Display();
            Console.WriteLine("Метод класса DerivedClass");
        }
    }
}
