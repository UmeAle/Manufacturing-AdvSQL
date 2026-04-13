using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkstationSimulationWindow.Model;

namespace WorkstationAndonDisplay.Config
{
    internal class Config
    {
        /*
        * FUNCTION	    : GetConnstring
        * DESCRIPTION	: Gets the connection string from the configuration file.
        *                 
        * RETURNS		: string connString         : The parsed connection string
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
