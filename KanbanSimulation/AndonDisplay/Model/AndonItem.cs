using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AndonDisplay.Model
{
    class AndonItem
    {
        public string Workstation {  get; set; }
        public string PartName { get; set; }

        public int CurrentCount { get; set; }
        public int LowThreshold { get; set; }
        public string Status { get; set; }
    }
}
