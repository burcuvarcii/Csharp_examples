using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayExamples
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            #region single double printing
           int[] number = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("Double Numbers: ");
            for (int i = 0; i < number.Length; i++)
            {

                if (number[i] % 2 == 0)
                {

                    Console.WriteLine(number[i]);
                }

            }
            Console.WriteLine("------------------------------");
            Console.WriteLine("Single Numbers: ");
            for (int i = 0; i < number.Length; i++)
            {

                if (number[i] % 2 == 1)
                {

                    Console.WriteLine(number[i]);
                }

            }
        }
            #endregion
    }
}

