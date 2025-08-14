using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//if there is rectangle there is also a square
namespace Delegates_and_Events_2._0
{
    //declare delegate
    public delegate void delSquare(double length);
    internal class Square
    {

        //method for calculating the area of a square
        public void getArea(double length)
        {
            Console.WriteLine($"Area: {Math.Pow(length, 2)}");
            //we can also write length * length
        }

        //method for calculating the perimeter of a square
        public void getPerimeter(double length)
        {
            Console.WriteLine($"Perimeter: {length * 4}");
        }
    }

}
