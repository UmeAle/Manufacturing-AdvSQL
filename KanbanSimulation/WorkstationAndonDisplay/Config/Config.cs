/*
 * FILE			         : Config.cs
 * PROJECT		         : KanbanSimulation - WorkstationAndonDisplay
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to retrieve the database connection 
 *                         string from the application configuration file.
 */

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationAndonDisplay.Config
{
    internal class Config
    {
        /*
        * FUNCTION	    : GetConnstring
        * DESCRIPTION	: Gets the connection string from the configuration file.
        * RETURNS		: string connString - The parsed connection string
        */
        public string? GetConnstring()
        {
            string? connString = ConfigurationManager.ConnectionStrings["AssemblyDatabaseConnection"]?.ConnectionString;

            if (string.IsNullOrEmpty(connString))
            {
                return null;
            }

            return connString;
        }
    }
}
