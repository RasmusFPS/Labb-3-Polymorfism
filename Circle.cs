using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3_Polymorfism
{
    internal class Circle : Geometry
    {
        private double radius { get; set; }
        private static double pi = 3.141;
        //construct with preset values to calculate the area
        public Circle()
        {
            radius = 4;
        }
        //overrides the base Area method to fit the calculations for area of a circle
        public override double Area()
        {
            double area = radius * radius * pi;
            Console.WriteLine($"Circle Area: {area}");
            return area;
        }
    }
}
