using System;

namespace Projects
{
    class Class4
    {
        static void Main()
        {
            // Loop for the first 3 lines
            for(int i = 1; i <= 3; i++)
            {         
                // Print a line with numbers from 1 to 10 (except 5 and 6)
                for(int j = 1; j <= 10; j++)
                {
                    // Skip numbers 5 and 6
                    if( j == 5 || j == 6)
                    {
                        continue;
                    }
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }

            // Loop for lines 4 to 8
            for(int i = 1; i < 5; i++)
            {
                // Print numbers from 10 to 1
                for(int j = 10; j >= 1; j--)
                {
                    // Skip numbers 2 and 1 in line 6
                    if (i == 2)
                    {
                        // Skip numbers 2 and 1
                        if (j == 2 || j == 1)
                        {
                            continue;
                        }
                    }

                    // In Line 8 skip output '8' and print reversed numbers
                    if( i == 4)
                    {
                        // Skip output '8'
                        if(j == 3)
                        {
                            continue;
                        }
                        // Print reversed numbers
                        Console.Write((11 - j) + " ");
                        continue;
                    }
                    //
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}