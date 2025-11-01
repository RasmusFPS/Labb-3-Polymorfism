namespace Labb_3_Polymorfism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var circle = new Circle();
            circle.Area();

            var rectangle = new Rectangle();
            rectangle.Area();

            var square = new Square();
            square.Area();
        }
    }
}
