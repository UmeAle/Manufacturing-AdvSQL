using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssemblyLineDisplay.Model
{
    public class KanbanData
    {
        public int OrderQty { get; set; }
        public int Completed { get; set; }
        public int Defects { get; set; }
        public int StationsRunning { get; set; }
        public int InProgress { get; set; }
    }
}
