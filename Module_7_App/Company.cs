using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_7_App
{
    internal class Company<C>
    {
        public C CEO { get; set; }
        public Company(C ceo)
        {
            CEO = ceo;
        }
    }
}
