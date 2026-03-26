/*
 * FILE			         : Input.cs
 * PROJECT		         : KanbanSimulation - WorkstationSimulation
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-24
 * DESCRIPTION	         : Contains the methods that takes user input from the console screen.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSimulation
{
    internal class Input
    {
        /*
        * FUNCTION	    : ChooseWorkstationID
        * DESCRIPTION	: Asks the user to choose a workstation ID between 1 to 3.
        *                 
        * RETURNS		: int workstationID     : The workstation chosen by the user
        */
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

        /*
        * FUNCTION	    : GetOrderAmount
        * DESCRIPTION	: Asks the user for the amount of lamps to be created.
        *                 
        * RETURNS		: int orderAmount       : The amount of lamps to be created
        */
        public int GetOrderAmount()
        {
            while (true)
            {
                Console.Write("Please enter amount of lamps to create:");
                string orderAmountString = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(orderAmountString))
                {
                    Console.WriteLine("Please enter an input.");
                    continue;
                }

                if (!int.TryParse(orderAmountString, out int orderAmount))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                if (orderAmount < 0)
                {
                    Console.WriteLine("Please enter a positive number.");
                    continue;
                }

                return orderAmount;
            }
        }
    }
}
