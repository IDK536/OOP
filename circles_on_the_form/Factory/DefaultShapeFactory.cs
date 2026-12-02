using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Factory
{
    internal class DefaultShapeFactory: IShapefactory
    {
        public override CShape CreateShape(string type)
        {
            switch (type)
            {
                case "Circle":
                    return new CCircle(0, 0);
                case "Square":
                    return new CSquare(0, 0);
                case "Triangle":
                    return new CTriangle(0, 0);
                case "Group":
                    return new CGroup();
                default:
                    break;
                    
            }
            return null;
        }

    }
}
