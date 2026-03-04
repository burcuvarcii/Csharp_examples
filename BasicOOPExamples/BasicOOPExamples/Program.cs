using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicOOPExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            person p1 = new person();

            p1.Count = 100;
            p1._color = "red";

            Console.WriteLine(p1._color + " ");
            Console.WriteLine(p1.Count + " ");
        }
    }
}
