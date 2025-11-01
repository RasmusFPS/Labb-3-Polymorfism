using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3_Polymorfism
{
    internal abstract class Geometry
    {
        //using abstract to force non-abstract class to override when being inherited
        public abstract double Area();
        
    }
}
