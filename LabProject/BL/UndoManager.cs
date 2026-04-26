using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.BL
{
    internal class UndoManager

    {
        public static UndoStack Stack { get; } = new UndoStack();
        public static UndoStack NavigationStack { get; } = new UndoStack();
        
    }
}
