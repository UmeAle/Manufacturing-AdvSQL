using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationAndonDisplay.Model
{
    internal class AndonData
    {
        public int WorkstationID { get; set; }
        public string StationCode { get; set; } = "";
        public int PartID { get; set; }
        public string PartName { get; set; } = "";
        public int CurrentCount { get; set; }
        public int MaxCapacity { get; set; }
        public int LowThreshold { get; set; }
        public bool IsLow { get; set; }
    }
}
