using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class ScaleCommand: Command
    {
        private int scale; 
            
        private List<CShape> selections = new();

        public ScaleCommand(int scale)
        {
            this.scale = scale;
        }

        private ScaleCommand(ScaleCommand command)
        {
            this.scale = command.scale;
        }

        public override bool Execute(Storage storage)
        {
            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected)
                {
                    selections.Add(storage[i]);

                    storage[i].Scale(scale);

                    if (!storage[i].InWindow(storage.bounds))
                    {
                        for (int j = 0; j < selections.Count; ++j)
                        {
                            selections[j].Scale(-scale);
                        }

                        return false;
                    }
                }
            }

            if (selections.Count > 0)
            {
                return true;
            }

            return false;
        }

        public override void UnExecute()
        {
            for (int i = 0;i < selections.Count; i++)
            {
                selections[i].Scale(-scale);
            }
        }

        public override Command Clone()
        {
            return new ScaleCommand(this);
        }
    }
}
