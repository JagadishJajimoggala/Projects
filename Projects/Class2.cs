using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    internal class Class2
    {
        static void Main()
        {
            int Seconds = 288970;

            int remaining_seconds = Seconds;
            int seconds_per_minute = 60 ;
            int seconds_per_hour = 60 * 60;
            int seconds_per_day = 24 * 60 * 60;

            int days = remaining_seconds / seconds_per_day;
            remaining_seconds -= days * seconds_per_day;

            int hours = remaining_seconds / seconds_per_hour;
            remaining_seconds -= hours * seconds_per_hour;

            int minutes = remaining_seconds / seconds_per_minute; 
            remaining_seconds -= minutes * seconds_per_minute;

            Console.WriteLine(days + " days " + hours + " hours " + minutes + " minutes " + remaining_seconds + " Seconds ");
            Console.ReadKey();

        }
    }
}
