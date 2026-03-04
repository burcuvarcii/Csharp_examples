using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityHierarchy
{
    internal class Program
    {
        public class University
        {
            protected string uni_name;
            protected string city_name;
            public University(string uni_a, string city_n)
            {
                this.uni_name = uni_a;
                this.city_name = city_n;

            }
        }
        public class Faculty : University
        {
            protected string faculty_f;
            protected string campus_c;

            public Faculty(string uni_name, string city_name, string faculty_name, string campus_name)
                : base(uni_name, city_name)
            {
                this.faculty_f = faculty_name;
                this.campus_c = campus_name;
            }

        }
        public class Department : Faculty
        {
            protected string department_a;
            protected string year_k;
            public Department(string uni_name, string city_ad, string faculty_ad, string campus_ad, string department_d, string year)
                : base(uni_name, city_ad, faculty_ad, campus_ad)
            {
                this.department_a = department_d;
                this.year_k = year;

            }
            public void tüm_göster()
            {
                Console.WriteLine("ÜNİVERSİTE ADI: " + uni_name);
                Console.WriteLine("ŞEHİR ADI: " + city_name);
                Console.WriteLine("KAMPÜS ADI: " + campus_c);
                Console.WriteLine("FAKÜLTE ADI: " + faculty_f);
                Console.WriteLine("BÖLÜM ADI: " + department_a);
                Console.WriteLine("KURULUŞ YILI : " + year_k);

            }
        }
        static void Main(string[] args)
        {
            Department b1 = new Department("Süleyman Demirel Üniversitesi", "Isparta", "Batı Kampüsü", "Mühendislik Fakültesi","Bilgisayar Mühdendisliği", "1992");
            b1.tüm_göster();
        }
    }
}
