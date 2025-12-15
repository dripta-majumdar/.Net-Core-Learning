using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Net.Http;
using Microsoft.Extensions.Logging;

namespace AIS140GPS
{
    public class DatabaseService
    {
        private readonly ILogger<Worker> _logger;
        // Constructor injection fixes CS0649 by assigning the readonly field.
        public DatabaseService(ILogger<Worker> logger)
        {
            _logger = logger ;
        }


        private readonly string ConnString = "server=localhost;user=root;password=root@123;database=practice_t";

        public async Task InsertDataAsync(List<Model> InsertedData)
        {
            //Logger.Log("Saving posts into database...");
            _logger.LogInformation("Saving posts into database...");

            using (MySqlConnection conn = new MySqlConnection(ConnString))
            {
                await conn.OpenAsync();

                foreach (var ele in InsertedData)
                {
                    try
                    {
                        string query = @"
                    INSERT INTO Vehicle_Info (Speed, Latitude, Longitude, Ignition, TotalGpsDuration, TotalGpsOdometer, VehicleNo, TimeStamp, alias, Iemi)
                    VALUES (@Speed, @Latitude, @Longitude, @Ignition, @TotalGpsDuration, @TotalGpsOdometer, @VehicleNo, @TimeStamp, @alias, @Iemi)";


                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Speed", ele.Speed);
                            cmd.Parameters.AddWithValue("@Latitude", ele.Latitude);
                            cmd.Parameters.AddWithValue("@Longitude", ele.Longitude);
                            cmd.Parameters.AddWithValue("@Ignition", ele.Ignition);
                            cmd.Parameters.AddWithValue("@TotalGpsDuration", ele.TotalGpsDuration);
                            cmd.Parameters.AddWithValue("@TotalGpsOdometer", ele.TotalGpsOdometer);
                            cmd.Parameters.AddWithValue("@VehicleNo", ele.VehicleNo);
                            cmd.Parameters.AddWithValue("@TimeStamp", ele.TimeStamp);
                            cmd.Parameters.AddWithValue("@alias", ele.alias);
                            cmd.Parameters.AddWithValue("@Iemi", ele.Iemi);

                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                       _logger.LogInformation("Some error orccured while inserting into database: " + ex.Message);
                    }

                }
            }

            _logger.LogInformation("Data Saved Successfully to DB");
        }
    }

}
