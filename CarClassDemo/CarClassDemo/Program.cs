using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarClassDemo
{
    internal class Program
    {
         
            public class car
            {
                public string brand { get; set; }
                public string year { get; set; }
                public double _speed
                {
                    get { return _speed; }
                    set
                    {
                   
                        if (value < 0)
                        {
                            _speed = 0;
                        }
                        else { _speed = value; }
                    }

                }

                public car(string brands, string years)
                {
                    brand = brands;
                    year = years;
                }
                public car(double hizs)
                {
                    _speed = hizs;
                }
                public void arababilgisi()
                {
                    Console.WriteLine("The brand of the car: " + brand);
                    Console.WriteLine("The year of the car: " + year);
                    Console.WriteLine("The speed of the car: "+_speed);
                }


            }
        
            static void Main(string[] args)
            {
                car a1 = new car("mustange", "1930");
                a1.arababilgisi();

                car a2 = new car(80);
                a2.arababilgisi();
            }
        }
    }
    

