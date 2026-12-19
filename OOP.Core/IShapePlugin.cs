using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Core
{
    public interface IShapePlugin
    {
        string GetShapePluginName();
        IShapeFactory GetShapeFactory();
        IEnumerable<ShapeRegistration> GetShapes();
    }

    public class ShapeRegistration
    {
        public string? Title { get; protected set; }
        public string Type { get; protected set; }
        public Keys Shortcut { get; protected set; }

        public ShapeRegistration(string? title, string type, Keys shortcut)
        {
            Title = title;
            Type = type;
            Shortcut = shortcut;
        }
    }
}
