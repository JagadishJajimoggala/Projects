/*
If the number's last three digits are greater than (or) equal to 500; It Should "round up" 
the number.
If the number's last three digits are less than 500; It Should "round down" the number
If the number is less than 500; It Should round up to 1000
Three Digits >= 500; "Round up" the number
Three Digits < 500; "Round down" the number
Number < 500; "Round up" to 1000
*/
using System;

namespace Projects
{
    internal class Nearest_Thousand
    {
        static void Main()
        {
            Console.WriteLine("Enter Number");
            int num = Convert.ToInt32(Console.ReadLine());

            int result;

            if(num < 500)
            {   
                result = 1000;
            }
            else
            {
                int last_three_digits = num % 1000;
                if(num >= 500)
                {
                    result = ((num / 1000) + 1) * 1000;
                }
                else
                {
                    result = (num / 1000) * 1000;
                }
            }

            Console.WriteLine("Nearest_Thousand: " + result);
            Console.ReadKey();
        }
    }
}
