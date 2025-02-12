using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System;
using System.Threading.Tasks;
using Rogue.Web.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Rogue.Web.Common;
using Microsoft.Extensions.Configuration;
using Rogue.Web.Models;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;

namespace Rogue.Web.Service
{
    public class InactivityMonitorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public InactivityMonitorService(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    int sessionTimeoutWarning = 1;
                    int.TryParse(_configuration.GetSection("SessionTimeOutWarning").Value ?? "5", out sessionTimeoutWarning);

                    int sessionTimeout = 1;
                    int.TryParse(_configuration.GetSection("SessionTimeOut").Value ?? "60", out sessionTimeout);

                    sessionTimeout -= sessionTimeoutWarning;
                    var userActivity = ValidateLogin.GetUserActivity();

                    var sessionExpirationUsers = userActivity
                        .Where(u => DateTime.Now - u.Value > TimeSpan.FromMinutes(sessionTimeout))
                        .Select(u => u)
                        .ToList();

                    if (sessionExpirationUsers.Any())
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<NotificationHub>>();

                        foreach (var user in sessionExpirationUsers)
                        {
                            var model = new SesstionModelViewModel
                            {
                                SesstionType = 1,
                                SessionExpirationTime = (int)(DateTime.Now.AddMinutes(sessionTimeoutWarning) - DateTime.Now).TotalSeconds
                            };
                            await hubContext.Clients.Client(NotificationHub.UserConnections[user.Key]).SendAsync("ReceiveNotification", model);
                            //await hubContext.Clients.All.SendAsync("ReceiveNotification", new { sessionType = 1, sessionExpirationTime = 300 });
                            ValidateLogin.UserActivity.TryRemove(user.Key, out _);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log exception
                    Console.WriteLine($"Error in InactivityMonitorService: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }
    }

}
