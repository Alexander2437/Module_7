using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_7_App
{
    static class IntExtentions
    {
        public static int GetPositive(this int value)
        {
            if (value < 0) 
            {
                return value + (value * -2);
                // return -value (минус на минус)
            }
            else
            {
                return value;
            }
        }

        public static int GetNegative(this int value)
        {
            if (value > 0)
            {
                return -value;
            }
            else
            {
                return value;
            }
        }
    }
}
