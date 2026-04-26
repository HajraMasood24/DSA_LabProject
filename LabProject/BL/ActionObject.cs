using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject.BL
{
    internal class ActionObject
    {
        public string ActionType { get; set; }  
        public Posts PostData { get; set; }
        public int CurrentUserID { get; set; }
        public DateTime ActionTime { get; set; }

        public Form FormReference { get; set; }

        public ActionObject()
        {
            ActionTime = DateTime.Now;
        }
    }
}
