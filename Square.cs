using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3_Polymorfism
{
    internal class Square : Geometry
    {
        private double x {get; set;}
        private double y {get; set;}
           
        //construct with preset values to calculate the area
        public Square()
        {
            x = 8;
            y = 8;
        }
        //overrides the base Area method to fit the calculations for area of a Square
        public override double Area()
        {
            double area = x * y;
            Console.WriteLine($"Area of Square {area}");
            return area;
        }
    }
}
