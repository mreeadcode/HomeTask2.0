using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace HomeTask2
{
    internal class Student
    {

        public string Name;
        public string Surname;
        public string Group;
        public int Point;
        public bool IsGraduated;
        

        public Student(string name, string surname, string group, int point)
        {
            Name = name;
            Surname = surname;
            Group = group;
            Point = point;
            GetDiplomDegree(point);
            if (point<65)
            {
                IsGraduated = false;
                Console.WriteLine("Mezun ola bilmediniz");
            }
            else
            {
                IsGraduated = true;
                Console.WriteLine("Mezun oldunuz");
            }
        }

        public void GetInfo()
        {
            Console.WriteLine($"Name: {Name} Surname: {Surname} Group: {Group} Point: {Point} Grade status: {IsGraduated}");
        }

        public void GetDiplomDegree(int Point)
        {
            if (Point<0 || Point > 100)
            {
                Console.WriteLine("Point'i duzgun qeyd edin");
            }
            else if (Point >=65 && Point < 80)
            {
                Console.WriteLine("ADI");
            }
            else if (Point >=80 && Point < 90)
            {
                Console.WriteLine("ZARB");
            }
            else if (Point >=90)
            {
                Console.WriteLine("Elaci");
            }
            else
            {
                Console.WriteLine("Mezun deyil");
            }
            
        }

        
    }
}
