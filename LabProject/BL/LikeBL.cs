using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.BL
{
    internal class LikeBL
    {

        private static BL.UndoStack stack = new BL.UndoStack();
        public static void Clear()
        {
            stack.Clear();
        }
    }
}
