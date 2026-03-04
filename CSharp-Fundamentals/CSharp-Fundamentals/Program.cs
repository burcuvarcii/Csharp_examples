using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_Fundamentals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region //double data type
            double potatoPrice, strawberryPrice, bananaPrice;

            potatoPrice = 1.3;
            strawberryPrice = 2.5;
            bananaPrice = 3.5;

            Console.WriteLine("Potato Price: " + potatoPrice + "Strawberry Price: " + strawberryPrice + " Banana Price: " + bananaPrice);

            double potatoCount, strawberryCount, bananaCount;
            potatoCount = 1.457;
            strawberryCount = 4.125;
            bananaCount = 2.415;

            Console.WriteLine("Potato Count: " + potatoCount + "Strawberry Count: " + strawberryCount + "Banana Count: " + bananaCount);

            double totalpotato = potatoPrice * potatoCount;
            double totalstrawberry = strawberryPrice * strawberryCount;
            double totalbanana = bananaPrice * bananaCount;

            double total = totalpotato + totalstrawberry + totalbanana;
            Console.WriteLine("total " + total);
            #endregion

            Console.WriteLine("---------------");

            #region //string data type
            string passengerName, passengerSurname, passengerPhone, passengerAge, passengerCity;

            Console.Write("Passenger Name: ");
            passengerName = Console.ReadLine();

            Console.Write("Passenger Surname: ");
            passengerSurname = Console.ReadLine();

            Console.Write("Passenger Phone: ");
            passengerPhone = Console.ReadLine();

            Console.Write("Passenger Age: ");
            passengerAge = Console.ReadLine();

            Console.Write("Passenger City: ");
            passengerCity = Console.ReadLine();

            Console.WriteLine();

            Console.WriteLine("***** TRAVELLER INFORMATION*****");
            Console.WriteLine("Passenger Name: " + passengerName + "******" + "Passenger Surname: " + passengerSurname);
            Console.WriteLine("Passenger Phone:" + passengerPhone + "/" + "Passenger Age: " + passengerAge + "/" + "Passenger City: " + passengerCity);
            #endregion


            Console.WriteLine("---------------");

            #region 
            string capitol, country;

            Console.Write("Enter the Capital: ");
            capitol = Console.ReadLine();

            Console.Write("Enter the Country: ");
            country = Console.ReadLine();

            if (capitol == "ankara" & country == "türkiye")
            {
                Console.WriteLine("The data is Correct");
            }
            else
            {
                Console.WriteLine("The data is False");
            }

            #endregion

        }

    }
}

