namespace AIS140GPS
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ImportService _importService;
        private readonly DatabaseService _databaseService;
        private readonly IDemoService _demoService;

        public Worker(ILogger<Worker> logger, ImportService importService, DatabaseService datbaseService, IDemoService demoService)
        {
            _logger = logger;
            _importService = importService;
            _databaseService = datbaseService;
            _demoService = demoService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                    ImportService Service = new ImportService(_logger, _databaseService);
                    await Service.GetDataAsync();
                }
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
