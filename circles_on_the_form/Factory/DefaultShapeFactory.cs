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
            return CreateShape(type, 0, 0);
        }
        public CShape CreateShape(string type, int x, int y)
        {
            switch (type)
            {
                case "Circle":
                    return new CCircle(x, y);
                case "Square":
                    return new CSquare(x, y);
                case "Triangle":
                    return new CTriangle(x, y);
                case "Group":
                    return new CGroup();
                default:
                    throw new InvalidDataException($"Неизвестный тип: {type}");

            }
        }

    }
}
