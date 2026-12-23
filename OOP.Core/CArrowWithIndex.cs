using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Core
{
    public class CArrowWithIndex
    {
        public CArrow Arrow { get; }
        private int index;

        public CArrowWithIndex(CArrow arrow, int index)
        {
            Arrow = arrow;
            this.index = index;
        }

        public void InsertIn(Storage storage)
        {
            storage.Insert(index, Arrow);
        }
    }
}
