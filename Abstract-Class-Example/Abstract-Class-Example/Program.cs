using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Class_Example
{
    internal class Program
    { public abstract class Clothing
        {
            public void Shoes()
            {
                Console.WriteLine("My favorite shoes type:sports shoes");
            }
            public abstract void Sweater();
            public int Sweat_Counter { get; set; }
            public abstract int Dress_Count { get; set; }
        }
        public class Wardrobe : Clothing
        {
            private int _DressCount;
            public override void Sweater()
            {
                Console.WriteLine("I don't love sweater");
            }
            public override int Dress_Count
            {
                get { return _DressCount; }
                set { _DressCount = value; }

            }
        }
        static void Main(string[] args)
        {
            Wardrobe w1 = new Wardrobe();
            w1.Shoes();
            w1.Sweater();

            w1.Sweat_Counter = 4;
            w1.Dress_Count = 25;

            Console.WriteLine("Sweater Count: " + w1.Sweat_Counter);
            Console.WriteLine("Dress Count:  " + w1.Dress_Count);
        }
    }
}
