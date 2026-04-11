using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AndonDisplay.Model;
using AndonDisplay.Database;
using Microsoft.Data.SqlClient;


namespace AndonDisplay.Services
{
    class AndonService
    {
        public List<AndonItem> GetAlerts()
        {
            List<AndonItem> alerts = new List<AndonItem>();

            using (SqlConnection conn = new SqlConnection(DatabaseConnection.ConnectionString))
            {
                conn.Open();

                string query = @"SELECT w.StationCode, p.Name, b.CurrentCount, b.LowThreshold, r.Status
                                 FROM RestockRequest r 
                                 JOIN Bin b ON r.BinID = b.BinID
                                 JOIN WorkStation w ON b.WorkstationID = w.WorkstationID
                                 JOIN Part p ON b.PartID = p.PartID
                                 WHERE r.Status = 'processing'
                                 AND b.CurrentCount<= b.LowThreshold
                                 ORDER BY w.StationCode";

                SqlCommand cmd = new SqlCommand(query, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        alerts.Add(new AndonItem
                        {
                            Workstation = reader["StationCode"].ToString(),
                            PartName = reader["Name"].ToString(),
                            CurrentCount = (int)reader["CurrentCount"],
                            LowThreshold = (int)reader["LowThreshold"],
                            Status = reader["Status"].ToString()
                        });
                    }
                }
             }

            return alerts;
        }
    }
}
