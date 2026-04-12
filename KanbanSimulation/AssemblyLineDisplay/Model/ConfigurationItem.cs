/*
 * FILE			         : ConfigurationItem.cs
 * PROJECT		         : KanbanSimulation - Assembly Line Display
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-04-10
 * DESCRIPTION	         : The purpose of this class is to define the Configuration model class.
 *                         It represents a single record from the configuration table in the database.
 *                         Each object stores a configuration key, value and description used
 *                         to control the simulation parameters.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssemblyLineDisplay.Model
{
    public class ConfigurationItem
    {
        //Name of the configuration parameter
        public string ConfigurationKey { get; set; }

        //Value assigned to the configuration parameter
        public string ConfigurationValue { get; set; }

        //Optional explanation of what the configuration parameters controls
        public string Description { get; set; }
    }
}
