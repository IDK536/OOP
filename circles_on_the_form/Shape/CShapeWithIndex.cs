using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circles_on_the_form.Shape
{
    internal class CShapeWithIndex
    {
        public CShape shape { get; private set; }
        private int index;

        public CShapeWithIndex(CShape shape, int index)
        {
            this.shape = shape;
            this.index = index;
        }
        public void InsertIn(Storage storage)
        {
            storage.Insert(index, shape);
        }
        public void Unselect()
        {
            shape.IsSelected = false;
        }
    }
}
