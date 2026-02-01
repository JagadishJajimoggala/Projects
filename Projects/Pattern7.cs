using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Pattern7
    {
        static void Main()
        {
            for(int i = 1; i <= 5; i ++)
            {
                for(int j = 1; j <= 5; j++)
                {
                    if ( i == 2 )
                    {
                        int value = 6 - j;
                        if(value == 2 || value == 4)
                        {
                            continue;
                        }
                        Console.Write(value + " ");
                        continue;
                    }
                    if( i == 3 && (j == 2 || j == 4))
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
