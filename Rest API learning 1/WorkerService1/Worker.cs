using System.Xml.Linq;

namespace WorkerService1
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {   
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                    //1. Hit the API
                    using var http= new HttpClient();
                    string json = await http.GetStringAsync("https://jsonplaceholder.typicode.com/comments");

                    // 2. Convert JSON to C# objects
                    var comments = System.Text.Json.JsonSerializer.Deserialize<List<Comment>>(json);

                    //3. Save to MySql
                    SaveToDatabase(comments);

                    _logger.LogInformation("Data successfully saved to database");

                    await Task.Delay(1000, stoppingToken);
                }
                catch(Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while executing the worker.");  
                }
            }
        }
        private void SaveToDatabase(List<Comment> comments)
        {
            string connectionString = "server=localhost;user=root;password=root@123;database=practice_t";

            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            connection.Open();

            foreach (var c in comments)
            {
                string query = @"INSERT IGNORE INTO Comments (postId, id, name, email, body)
                         VALUES (@postId, @id, @name, @email, @body)";

                using var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@postId", c.postId);
                cmd.Parameters.AddWithValue("@id", c.id);
                cmd.Parameters.AddWithValue("@name", c.name);
                cmd.Parameters.AddWithValue("@email", c.email);
                cmd.Parameters.AddWithValue("@body", c.body);

                cmd.ExecuteNonQuery();
            }
        }

    }
}
