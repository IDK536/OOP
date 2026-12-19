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
                new ShapeRegistration("Круг (1)", "Circle", Keys.D1),
                new ShapeRegistration("Квадрат (2)", "Square", Keys.D2),
                new ShapeRegistration("Треугольник (3)", "Triangle", Keys.D3)
            };
        }
    }
}