using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3_Polymorfism
{
    internal class Rectangle : Geometry
    {
        private double x {get; set;}
        private double y {get; set;}
        
        //constructor with a set value on x and y
        public Rectangle()
        {
            x = 5;
            y = 2;
        }

        //overrides the base Area method to fit the calculations for area of a Rectangle
        public override double Area()
        {
            double area = x * y;
            Console.WriteLine($"Rectangle Area: {area}");
            return area;
        }
    }
}
