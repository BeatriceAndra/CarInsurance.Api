using CarInsurance.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CarInsurance.Api.Services;

public class PolicyExpiration : BackgroundService
{
    private readonly ILogger<PolicyExpiration> _logger;

    public PolicyExpiration(ILogger<PolicyExpiration> logger)
    {

        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Policy {PolicyId} for Car {CarId} expired on {EndDate}");
            await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        }
    }
}