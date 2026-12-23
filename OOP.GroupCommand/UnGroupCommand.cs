using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;
using OOP.DefaultShapes;

namespace OOP.GroupCommand
{
    public class UnGroupCommand: Command
    {
        private Storage? storage;
        private List<GroupState> selections = new();

        private List<CArrowWithIndex> deleteArrows = new();

        public override bool Execute(Storage storage)
        {
            this.storage = storage;

            for (int i = storage.GetCount() - 1; i >= 0 ; --i)
            {
                if (storage[i].IsSelected && storage[i] is CGroup group)
                {
                    GroupState state = new GroupState(group, i);

                    selections.Add(state);

                    storage.Remove(group);

                    group.IsSelected = false;

                    for (int j = 0; j < state.Children.Count; ++j)
                    {
                        CShape child = state.Children[j];

                        group.Remove(child);

                        child.IsSelected = true;
                        storage.Insert(i + j, child);
                    }

                    deleteArrows.AddRange(storage.RemoveArrows(group, false));
                }
            }

            return selections.Count > 0;
        }

        public override void UnExecute()
        {
            for (int i = selections.Count - 1; i >= 0; --i)
            {
                GroupState state = selections[i];
                CGroup group = state.Group;

                for (int j = 0; j < state.Children.Count; ++j)
                {
                    CShape child = state.Children[j];
                    storage!.Remove(child);

                    child.IsSelected = state.SelectedStates[j];

                    group.Add(child);
                }

                group.IsSelected = true;
                storage!.Insert(state.Index, group);
            }

            storage!.RestoreArrows(deleteArrows);
        }

        public override Command Clone()
        {
            return new UnGroupCommand();
        }

        private class GroupState
        {
            public CGroup Group { get; }
            public int Index { get; }

            public List<CShape> Children { get; }
            public List<bool> SelectedStates { get; }

            public GroupState(CGroup group, int index)
            {
                Group = group;
                Index = index;

                Children = group.GetChildren().ToList();

                SelectedStates = new();

                foreach (CShape child in Children)
                {
                    SelectedStates.Add(child.IsSelected);
                }
            }
        }
    }
}
