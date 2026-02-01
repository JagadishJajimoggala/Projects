using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Pattern4
    {
        static void Main()
        {
            //Printing 5 lines of rows
            for(int i = 1; i <= 5; i++)
            {
                //Printing numbers from 1 to 5
                for(int j = 1; j <= 5; j++)
                {
                    //In Second row, Skips 2 and 4
                    if( i == 2  && ( j == 2 || j == 4))
                    {
                        continue;
                    }

                    //In the fourth row, skips number 3
                    if( i == 4 && j == 3)
                    {
                        continue;
                    }
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
