using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicOOPExamples
{
    internal class person
    {
        private int count;
        private string color;
        public string red;
        public int Count
        {
            get { return count; }
            set
            {
               
                if (value == 0)
                {
                    Console.WriteLine("FREE");

                }
                else
                {
                    count = value;
                }

            }
        }
        public string _color
        {
            get { return color; }
            set
            {
                if (value == "red")
                {
                    Console.WriteLine("The Color of the car is red");
                }
                else
                {
                    color = value;
                }
            }
        }



    }
}

