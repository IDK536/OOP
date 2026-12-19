using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace OOP.DefaultShapes
{
    public class DefaultShapePlugin: IShapePlugin
    {
        public string GetShapePluginName()
        {
            return "Встроенные фигуры";
        }

        public IShapeFactory GetShapeFactory()
        {
            return new DefaultShapeFactory();
        }

        public IEnumerable<ShapeRegistration> GetShapes()
        {
            return new List<ShapeRegistration>
                {
                new ShapeRegistration("Круг (1)", CCircle.typeName, Keys.D1),
                new ShapeRegistration("Квадрат (2)", CSquare.typeName, Keys.D2),
                new ShapeRegistration("Треугольник (3)", CTriangle.typeName, Keys.D3),
                new ShapeRegistration(null, CGroup.typeName, Keys.None)
            };
        }
    }
}