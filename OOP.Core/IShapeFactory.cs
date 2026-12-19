using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OOP.Core
{
    abstract public class IShapeFactory
    {
        public abstract CShape CreateShape(string type, int x, int y);
        public CShape CreateShape(string type)
        {
            return CreateShape(type, 0, 0);
        }
    }
}
