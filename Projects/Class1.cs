//Program Convert a Person's height (in feet and inches) to centimeters
/*
Input:
feet = 5
inches = 7
Output:
170.18cm

1 inch = 2.54cm
1 feet = 12inches
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Class1
    {
        static void Main(string[] args)
        {
            int feet = 5;
            int inches = 7;

            int total_inches = (feet * 12) + inches;

            double Centimeters = total_inches * 2.54;

            Console.WriteLine(Centimeters);
            Console.ReadKey();
        }
    }
}


