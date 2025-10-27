using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace star
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 7;

            for (int i = 0; i < n; i++)
            {

                for (int j = 0; j < n; j++)
                {
                    if (j == 0 || i == 0 || i == n / 2 || i == n - 1)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }


                Console.Write("     ");


                for (int j = 0; j < n; j++)
                {
                    if (j == 0 || j == n - 1 || i == n / 2)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }


                Console.Write("     ");


                for (int j = 0; j < n; j++)
                {
                    if (i == 0 || i == n - 1 || j == n / 2)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }

                Console.WriteLine();
            }

            Console.ReadKey();

        }
    }
}
