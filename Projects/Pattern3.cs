using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Pattern3
    {
        static void Main()
        {
            //Printing five lines from 1 to 5 in rows
            for(int i = 1; i<= 5; i++)
            {
                //Printing from 1 to 5
                for(int j = 1; j <= 5; j++)
                {
                    //Skip number 2 in 2nd row
                    if (i == 2 && j == 2 )
                    {
                        continue; //Skips the condition
                    }
                    if( i==2 && j == 4)
                    {
                        continue;  //skips the condition
                    }
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
