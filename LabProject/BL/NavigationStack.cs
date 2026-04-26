using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject.BL
{
    internal class NavigationStack
    {
        private static DL.NSstackDL stack = new DL.NSstackDL();

        public static void Push(Form form)
        {
            FormDataBL formData = new FormDataBL(form);
            stack.Push(formData);
        }

        

        public static bool IsEmpty()
        {
            return stack.IsEmpty();
        }
        public static Form Pop()
        {
            FormDataBL formData = stack.Pop();
            return formData?.FormInstance; 
        }
        public static void Clear()
        {
            stack.Clear();
        }
       

    }
}
