using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSimulation
{
    internal class Input
    {
        public int ChooseWorkstationID()
        {
            while (true)
            {
                Console.Write("Please enter a workstation ID (1 (Experienced Worker), 2 (New Worker), 3 (Super Worker):");
                string workstationIDstring = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(workstationIDstring))
                {
                    Console.WriteLine("Please enter an input.");
                    continue;
                }

                if (!int.TryParse(workstationIDstring, out int workstationID))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                if (workstationID < 1 || workstationID > 3)
                {
                    Console.WriteLine("Please enter an ID between 1 and 3.");
                    continue;
                }

                return workstationID;
            }
        }
    }
}
