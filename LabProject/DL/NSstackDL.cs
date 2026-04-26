using LabProject.BL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LabProject.DL
{
    internal class NSstackDL
    {
        private NSNdeBL top;

        public NSstackDL()
        {
            top = null;
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(FormDataBL item)
        {
            NSNdeBL newNode = new NSNdeBL(item);
            newNode.Next = top;
            top = newNode;
        }
        public FormDataBL Pop()
        {
            if (IsEmpty())
            {
                
                return null;
            }

            NSNdeBL temp = top;
            FormDataBL item = temp.Data;
            top = top.Next;
            return item;
        }
       
        public FormDataBL Peek()
        {
            if (IsEmpty())
            {
                System.Windows.MessageBox.Show("Stack is empty!");
                return null;
            }
            return top.Data;
        }
        public void Clear()
        {
            top = null;
        }
    }
}
