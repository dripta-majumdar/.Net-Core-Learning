using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.Extensions.Logging;

namespace AIS140GPS
{
    public class ImportService
    {
        private readonly ILogger<Worker> _logger;
        private readonly DatabaseService _database;

        public ImportService(ILogger<Worker> logger, DatabaseService database)
        {
            _logger = logger;
            _database = database;
        }

        //public async Task<List<Model>> GetDataAsync()
        public async Task GetDataAsync()
        {
            try
            {
                _logger.LogInformation("Getting data at: {time}", DateTimeOffset.Now);

                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("", "");
                var json = await client.GetStringAsync("");

                _logger.LogInformation("Data retrieved at: {time}", DateTimeOffset.Now);

                ApiResponse resp = JsonConvert.DeserializeObject<ApiResponse>(json);
                if (resp.code == 0)
                {
                    //return resp.data;
                    var data1 = resp.data;
                    if (data1 != null)
                    {
                        DatabaseService db = new DatabaseService(_logger);
                        await db.InsertDataAsync(data1);
                    }
                }
                else
                {
                    _logger.LogInformation("Error in data retrieval at: {time}", DateTimeOffset.Now);
                    //return null;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

        }
        //public async Task ImportDataAsync()
        //{

        //}
    }
}
