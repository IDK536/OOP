using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class DeleteCommand : Command
    {
        private List<CShape> shapes;

        private List<CShapeWithIndex> deleteShapes;

        public DeleteCommand()
        {

        }

        public override bool Execute(List<CShape> shapes)
        {
            this.shapes = shapes;
            for (int i = 0; i < shapes.Count; ++i)
            {
                if (shapes[i].IsSelected)
                {
                    deleteShapes.Add(new CShapeWithIndex(shapes[i], this.shapes.IndexOf(shapes[i])));
                    this.shapes.Remove(shapes[i]);
                }
            }

            if (deleteShapes.Count > 0)
            {
                return true;
            }

            return false;
        }

        public override void UnExecute()
        {
            for (int i = deleteShapes.Count; i > 0; --i)
            {
                deleteShapes[i].InsertIn(shapes);
            }
        }

        private class CShapeWithIndex
        {
            private CShape shape;
            private int index;

            public CShapeWithIndex(CShape shape, int index)
            {
                this.shape = shape;
                this.index = index;
            }
            public void InsertIn(List<CShape> shapes)
            {
                shapes.Insert(index, shape);
            }
        }
    }
}