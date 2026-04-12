/*
 * FILE			         : DatabaseConnection.cs
 * PROJECT		         : KanbanSimulation - Assembly Line Display
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-04-10
 * DESCRIPTION	         : The purpose of this class is to store the database connection
 *                         string used by the application to communicate with the SQL Server database.
 *                         The connection string is centralized so that it can be easily modified if the 
 *                         database location changes.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace AssemblyLineDisplay.Database
{
    public static class DatabaseConnection
    {
        //Connection string used by SQL connections in the application
        public static string ConnectionString = "Server=localhost;Database=AssemblyFactoryDatabase;Trusted_Connection=True;TrustServerCertificate=True;";
    }
}
