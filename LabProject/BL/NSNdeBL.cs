using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.BL
{
    internal class NSNdeBL
    {
        public FormDataBL Data { get; set; }
        public NSNdeBL Next { get; set; }

        public NSNdeBL(FormDataBL data)
        {
            Data = data;
            Next = null;
        }

    }
}
