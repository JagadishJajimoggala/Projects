using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Pattern2
    {
        static void Main()
        {
            //Printing numbers from 10 to 1
            for(int i = 10; i > 0; i--)
            {
                //Skips the numbers like 3 and 8
                if( i == 3 || i == 8)
                {
                    continue;
                }
                Console.Write(i + " ");
            }
            Console.WriteLine(" ");
            Console.ReadKey();
        }
    }
}
