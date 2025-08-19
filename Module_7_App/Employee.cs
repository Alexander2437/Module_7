using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_7_App
{
    internal class Employee : Person
    {
        public string Company { get; set; }

        public Employee(string name, string company) : base(name)
        {
            Company = company;
        }

        public void PrintEmployee()
        {
            Console.WriteLine("Name: {0}\nCompany: {1}", Name, Company);
        }
    }
}
