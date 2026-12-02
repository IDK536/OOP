using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;


namespace circles_on_the_form.Factory
{
    abstract class IShapefactory
    {
        public abstract CShape CreateShape(string type);
    }
}
