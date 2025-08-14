using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_and_Events_2._0
{
    //declare delegate
    public delegate void delTriangle(double a, double b, double c);
    internal class Triangle
    {
        //method for finding the area of a triangle
        public void getArea(double a, double b, double c)
        {
            double s = (a + b + c) / 2; //s means semi-perimeter
            double area = Math.Sqrt((s * (s - a) * (s - b) * (s - c)));
            //using Heron's Formula for finding the area of triangle
            //bcs we got 3 sides
            //the standard area formula only need base and height
            //so for multicasting to work we need to use a different formula
            Console.WriteLine($"Area: {area}");
        }

        //method for finding the perimeter
        public void getPerimeter(double a, double b, double c)
        {
            Console.WriteLine("Perimeter: {0.00}", a + b + c);
        }
    }
}
