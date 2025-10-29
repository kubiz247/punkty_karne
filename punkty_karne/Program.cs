using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace punkty_karne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CheckSpeed(50);
            CheckSpeed(70);
            CheckSpeed(74);
            CheckSpeed(75);
            CheckSpeed(77);
            CheckSpeed(80);
            CheckSpeed(130);
        }

        static void CheckSpeed(int speed)
        {
            const int speedLimit = 70;
            const int kmPerPoint = 5;

            if (speed < speedLimit + kmPerPoint)
            {
                Console.WriteLine("Ok");
                return;
            }

            int points = (int)Math.Floor((double)(speed - speedLimit) / kmPerPoint);

            if (points > 12)
            {
                Console.WriteLine("License suspended");
            }
            else
            {
                Console.WriteLine($"Points: {points}");
            }
        }
    }
}
