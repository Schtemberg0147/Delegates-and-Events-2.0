using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_and_Events_2._0
{
    //declare delegate for Rectangle
    public delegate void delRectangle(double height, double width);
    internal class Rectangle
    {

        //method that calculates the area of a rectangle
        public void getArea(double height, double width)
        {
            Console.WriteLine($"Area: {height * width}");
        }

        //method that calculates the parameter of a rectangle
        public void getPerimeter(double height, double width)
        {
            Console.WriteLine($"Parameter: {height + width}");
        }

    }
}
