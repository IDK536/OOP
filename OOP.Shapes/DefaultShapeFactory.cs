using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace OOP.DefaultShapes
{
    public class DefaultShapeFactory: IShapeFactory
    {
        public override CShape CreateShape(string type, int x, int y)
        {
            switch (type)
            {
                case CCircle.typeName:
                    return new CCircle(x, y);
                case CSquare.typeName:
                    return new CSquare(x, y);
                case CTriangle.typeName:
                    return new CTriangle(x, y);
                case CGroup.typeName:
                    return new CGroup();
                default:
                    throw new InvalidDataException($"Неизвестный тип: {type}");

            }
        }

    }
}
