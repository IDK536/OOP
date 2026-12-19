using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Core
{
    public class CompositeShapeFactory: IShapeFactory
    {
        private Dictionary<string, IShapeFactory> factories = new Dictionary<string, IShapeFactory>();

        public void Register(string shapeType, IShapeFactory factory)
        {
            if (!factories.TryAdd(shapeType, factory))
                throw new InvalidOperationException(
                    $"Тип фигуры '{shapeType}' уже зарегистрирован");
        }
        public override CShape CreateShape(string shapeType, int x, int y)
        {
            if (factories.TryGetValue(shapeType, out var factory))
            {
                return factory.CreateShape(shapeType, x, y);
            }

            throw new InvalidDataException($"Неизвестный тип: {shapeType}");
        }
    }
}
