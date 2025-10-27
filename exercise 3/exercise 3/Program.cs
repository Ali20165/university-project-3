using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise_3
{
    class Program
    {
        static void Main(string[] args)
        {
            double j = 1;
            while (true)
            {
                double a, b, c;
                double temp = 0;

                Console.WriteLine("enter a number");
                a = double.Parse(Console.ReadLine());
                Console.WriteLine("enter a number");
                b = double.Parse(Console.ReadLine());
                Console.WriteLine("enter a number");
                c = double.Parse(Console.ReadLine());

                if (c != 0)
                {
                    temp = a * b;
                    j = temp * j;
                    Console.WriteLine($" j =  " + j);

                }
                else if (c == 0)
                {
                    Console.WriteLine($" j = " + j);
                    break;
                }




            }


            Console.ReadKey();
        }
    }
}
