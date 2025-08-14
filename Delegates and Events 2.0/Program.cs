//C# program to practice Delegate Multicasting
//And a little bit of recap about geometry class
namespace Delegates_and_Events_2._0
{
    internal class Program
    {
        //main method
        static void Main(string[] args)
        {
            //instantiate rectangle object
            Rectangle rect = new Rectangle();

            //instantiate delegate object
            //pass getArea method as parameter by class object rect
            delRectangle delRect = new delRectangle(rect.getArea);
            //can also be written as delRectangle delRect = rect.getArea

            //call 2nd method "getPerimeter"
            //multicasting
            delRect += rect.getPerimeter;

            //by using invoke it passes the values in
            //two methods that are stored in the delegate
            //and calls both getArea and getPerimeter
            Console.WriteLine("Rectangle");
            delRect.Invoke(4.3, 5.2);
            //so it is like getArea(4.3, 5.2) and getPerimeter(4.3, 5.2)
            Console.WriteLine();

            //let's try calling the methods with different values
            Console.WriteLine("Rectangle");
            delRect.Invoke(12.3, 15.6);
            Console.WriteLine();
            //instantiate square object
            Square sq = new Square();

            //instantiate delegate for square
            delSquare delSq = new delSquare(sq.getArea);

            delSq += sq.getPerimeter;
            //same as before where a delegate contains two methods

            Console.WriteLine("Square");
            delSq.Invoke(12.39);
            Console.WriteLine();
            //use Invoke to pass the value to the methods
            //once the methods received the argument they will now execute

            //instantiate triangle object
            Triangle tri = new Triangle();

            //instantiate delegate and add getArea method
            delTriangle delTri = new delTriangle(tri.getArea);

            //add getPerimeter
            delTri += tri.getPerimeter;

            //Invoke delegate to call the methods
            Console.WriteLine("Triangle");
            delTri.Invoke(2.2, 3.4, 1.2);
            Console.WriteLine();
        }
    }
}
