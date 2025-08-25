using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_7_App
{
    internal class Man<M>
    {
        public M Id { get; }
        public string Name { get; }

        public Man(M id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
