using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Pattern5
    {
        static void Main()
        {
            for(int i = 1; i <= 3; i++)
            {
                for(int j = 1; j <= 6; j++)
                {
                    if( i == 2 )
                    {
                        int value = 6 - j;

                        if(value == 3)
                        {
                            continue;
                        }
                        Console.Write(value + " ");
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
