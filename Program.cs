namespace Labb_3_Polymorfism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Geometry> Geo = new List<Geometry>();
             
            //adds the shapes to list
            Geo.Add(new Circle());
            Geo.Add(new Rectangle());
            Geo.Add(new Square());
            
            //prints out shape from the list
            foreach (Geometry Shape in Geo) 
            {
                Shape.Area(); 
            }
        }
    }
}
