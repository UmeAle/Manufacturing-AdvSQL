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
        * RETURNS		: int workstationID  - The workstation chosen by the user
        */
        public int ChooseWorkstationID()
        {
            while (true)
            {
                Console.Write("Please enter a workstation ID:\n");
                Console.Write("[1] Experienced Worker\n" +
                              "[2] New Worker\n" +
                              "[3] Super Worker\n");
                Console.Write("Option: ");

                string workstationIDstring = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(workstationIDstring))
                {
                    Console.WriteLine("\nERROR: Please enter an input.\n");
                    continue;
                }

                if (!int.TryParse(workstationIDstring, out int workstationID))
                {
                    Console.WriteLine("\nERROR: Please enter a valid number.\n");
                    continue;
                }

                if (workstationID < 1 || workstationID > 3)
                {
                    Console.WriteLine("\nERROR: Please enter an ID between 1 and 3.\n");
                    continue;
                }

                return workstationID;
            }
        }

        /*
        * FUNCTION	    : GetOrderAmount
        * DESCRIPTION	: Asks the user for the amount of lamps to be created.
        *                 
        * RETURNS		: int orderAmount - The amount of lamps to be created
        */
        public int GetOrderAmount()
        {
            while (true)
            {
                Console.Write("Please enter amount of lamps to create: ");
                string orderAmountString = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(orderAmountString))
                {
                    Console.WriteLine("\nERROR: Please enter an input.\n");
                    continue;
                }

                if (!int.TryParse(orderAmountString, out int orderAmount))
                {
                    Console.WriteLine("\nERROR: Please enter a valid number.\n");
                    continue;
                }

                if (orderAmount < 0)
                {
                    Console.WriteLine("\nERROR: Please enter an ID between 1 and 3.\n");
                    continue;
                }

                return orderAmount;
            }
        }
    }
}
