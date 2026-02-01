using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Pattern1
    {
        static void Main()
        {
            //Print for first 3 lines
            for(int i = 1; i <= 3; i++)
            {
                //Print between 1 to 10
                for(int j = 1; j <= 10; j++)
                {
                    //skip 5
                    if(j == 5)
                    {
                        continue;
                    }
                    Console.Write(j + " ");
                }
                Console.WriteLine(" ");
            }
            //Waits for the user to enter any key on the Console
            Console.ReadKey();
        }
    }
}
