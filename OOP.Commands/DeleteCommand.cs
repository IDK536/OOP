using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace OOP.DefaultCommands
{
    public class DeleteCommand : Command
	{
		private Storage? storage;

		private List<CShapeWithIndex> deleteShapes = new();

        private List<CArrowWithIndex> deleteArrows = new();

        public override bool Execute(Storage storage)
		{
			this.storage = storage;

			for (int i = 0; i < storage.GetCount(); ++i)
			{
				if (storage[i].IsSelected)
				{
                    deleteArrows.AddRange(storage.RemoveArrows(storage[i], true));

                    deleteShapes!.Add(new CShapeWithIndex(storage[i], i));
					this.storage.Remove(storage[i]);

                    --i;
				}
			}

			if (deleteShapes!.Count > 0)
			{
				return true;
			}

			return false;
		}
		
		public override void UnExecute()
		{
			for (int i = deleteShapes!.Count - 1; i >= 0; --i)
			{
				deleteShapes[i].InsertIn(storage!);
			}

			storage!.RestoreArrows(deleteArrows);
		}

		public override Command Clone()
		{
			return new DeleteCommand();
		}
	}
}