using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Electronics_Inheritance_Example
{
    internal class Program
    {
        public class Electronic
        {
            public string brand;
            public string serial_number;

            public void electronic_information()
            {
                Console.WriteLine("{0}  {1} ", brand, serial_number);

            }

        }
        public class Computer : Electronic
        {
            public string processor;
            public int ram_information;

            public void computer_information()
            {
                Console.WriteLine("{0}  {1} ",processor, ram_information);

            }

        }
        public class Laptop : Computer
        {
            public double bluetooth;
            public double battery;
            public void laptop_information()
            {
                Console.WriteLine("{0}  {1} ", bluetooth, battery);

            }

        }
        static void Main(string[] args)
        {
            Laptop la = new Laptop();
            la.brand = "Monster";
            la.serial_number = "12345";
            la.processor = "i5";
            la.ram_information = 16;
            la.bluetooth = 5.6;
            la.battery = 100;

            la.electronic_information();
            Console.WriteLine("---------");
            la.computer_information();
            Console.WriteLine("---------");
            la.laptop_information();
        }
    }
}
