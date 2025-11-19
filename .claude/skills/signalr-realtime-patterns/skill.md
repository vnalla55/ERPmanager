---
name: signalr-realtime-patterns
version: 1.0.0
category: realtime/communication
tags: [signalr, websockets, realtime, notifications, asp-net-core, hub-patterns]
description: SignalR real-time communication patterns for SoloManager including hub architecture, connection management, group broadcasting, user notifications, job ticket updates, and dashboard real-time metrics. Use when implementing real-time features, push notifications, live dashboards, or collaborative editing.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager Real-Time Communication Infrastructure
related_agents: [aspnet-mvc-specialist, dotnet-async-specialist]
related_skills: [dotnet-performance-patterns, authentication-authorization]
---

# SignalR Real-Time Patterns for SoloManager

## Overview
Comprehensive SignalR patterns and best practices for implementing real-time communication in SoloManager construction management system, including WebSocket connections, hub architecture, group broadcasting, and user-specific notifications.

## When to Use This Skill
- Implementing real-time notifications for job ticket status changes
- Building live dashboards with real-time metrics
- Adding collaborative editing features (e.g., project updates)
- Broadcasting system-wide announcements
- Showing online user presence
- Real-time chat or messaging features
- Live updates for invoice approvals
- Equipment tracking with live location updates

## SignalR Architecture in ASP.NET Core 6

### SignalR Communication Flow
```
Client (JavaScript)          Hub (Server)              Service Layer
     |                            |                         |
     |--- Connect to /notificationHub -->|                  |
     |                            |                         |
     |<-- ConnectionId assigned --|                         |
     |                            |                         |
     |--- Invoke("JoinProject", projectId) -->|             |
     |                            |                         |
     |                       Add to group                   |
     |                            |                         |
     |<-- Confirmation ----------|                          |
     |                            |                         |
     |                            |<-- Trigger event -------|
     |                            |     (invoice approved)  |
     |                            |                         |
     |<-- Receive notification ---|                         |
     |    (via group broadcast)   |                         |
```

## 1. Hub Configuration and Startup

### Startup.cs Configuration

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Rogue.Web.Hubs;

namespace Rogue.Web
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Add SignalR with custom configuration
            services.AddSignalR(options =>
            {
                // Enable detailed errors in development
                options.EnableDetailedErrors = _env.IsDevelopment();

                // Configure timeouts
                options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
                options.HandshakeTimeout = TimeSpan.FromSeconds(15);
                options.KeepAliveInterval = TimeSpan.FromSeconds(10);

                // Message size limits
                options.MaximumReceiveMessageSize = 32 * 1024; // 32 KB
            })
            .AddJsonProtocol(options =>
            {
                // Configure JSON serialization
                options.PayloadSerializerOptions.PropertyNamingPolicy = null; // PascalCase
                options.PayloadSerializerOptions.WriteIndented = false;
            });

            // Add Redis backplane for scale-out (production)
            if (_configuration["SignalR:UseRedis"] == "true")
            {
                services.AddSignalR()
                    .AddStackExchangeRedis(_configuration["SignalR:RedisConnectionString"], options =>
                    {
                        options.Configuration.ChannelPrefix = "SoloManager";
                    });
            }

            // Register hub-specific services
            services.AddScoped<INotificationHubService, NotificationHubService>();
            services.AddSingleton<IConnectionTracker, ConnectionTracker>();
        }

        public void Configure(IApplicationBuilder app)
        {
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                // Map SignalR hubs
                endpoints.MapHub<NotificationHub>("/hubs/notifications");
                endpoints.MapHub<JobTicketHub>("/hubs/jobtickets");
                endpoints.MapHub<DashboardHub>("/hubs/dashboard");
                endpoints.MapHub<ChatHub>("/hubs/chat");

                endpoints.MapControllers();
            });
        }
    }
}
```

## 2. Notification Hub Implementation

### NotificationHub.cs

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace Rogue.Web.Hubs
{
    [Authorize] // Require JWT authentication
    public class NotificationHub : Hub
    {
        private readonly IConnectionTracker _connectionTracker;
        private readonly INotificationRepo _notificationRepo;
        private readonly ILogger<NotificationHub> _logger;

        public NotificationHub(
            IConnectionTracker connectionTracker,
            INotificationRepo notificationRepo,
            ILogger<NotificationHub> logger)
        {
            _connectionTracker = connectionTracker;
            _notificationRepo = notificationRepo;
            _logger = logger;
        }

        // Called when client connects
        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            var connectionId = Context.ConnectionId;

            _logger.LogInformation("User {UserId} connected with ConnectionId {ConnectionId}",
                userId, connectionId);

            // Track connection
            await _connectionTracker.AddConnectionAsync(userId, connectionId);

            // Add to user-specific group
            await Groups.AddToGroupAsync(connectionId, $"user-{userId}");

            // Get user's roles and add to role groups
            var roles = GetUserRoles();
            foreach (var role in roles)
            {
                await Groups.AddToGroupAsync(connectionId, $"role-{role}");
            }

            // Send unread notifications count
            var unreadCount = await _notificationRepo.GetUnreadCountAsync(userId);
            await Clients.Caller.SendAsync("UnreadNotificationsCount", unreadCount);

            await base.OnConnectedAsync();
        }

        // Called when client disconnects
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = GetUserId();
            var connectionId = Context.ConnectionId;

            _logger.LogInformation("User {UserId} disconnected. ConnectionId {ConnectionId}",
                userId, connectionId);

            await _connectionTracker.RemoveConnectionAsync(userId, connectionId);

            if (exception != null)
            {
                _logger.LogError(exception, "User {UserId} disconnected with error", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // Client invokes this to join a project group
        public async Task JoinProject(Guid projectId)
        {
            var userId = GetUserId();

            // Verify user has access to this project
            var hasAccess = await VerifyProjectAccessAsync(userId, projectId);
            if (!hasAccess)
            {
                _logger.LogWarning("User {UserId} attempted to join project {ProjectId} without access",
                    userId, projectId);
                throw new HubException("Access denied to this project");
            }

            var groupName = $"project-{projectId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            _logger.LogInformation("User {UserId} joined project group {GroupName}",
                userId, groupName);

            // Notify user
            await Clients.Caller.SendAsync("JoinedProject", projectId);
        }

        // Client invokes this to leave a project group
        public async Task LeaveProject(Guid projectId)
        {
            var groupName = $"project-{projectId}";
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

            _logger.LogInformation("User {UserId} left project group {GroupName}",
                GetUserId(), groupName);

            await Clients.Caller.SendAsync("LeftProject", projectId);
        }

        // Client invokes this to mark notifications as read
        public async Task MarkNotificationsAsRead(List<Guid> notificationIds)
        {
            var userId = GetUserId();

            await _notificationRepo.MarkAsReadAsync(userId, notificationIds);

            var unreadCount = await _notificationRepo.GetUnreadCountAsync(userId);
            await Clients.Caller.SendAsync("UnreadNotificationsCount", unreadCount);
        }

        // Helper methods
        private Guid GetUserId()
        {
            var userIdClaim = Context.User?.FindFirst("UserId")?.Value;
            return Guid.Parse(userIdClaim ?? throw new HubException("User ID not found in token"));
        }

        private List<string> GetUserRoles()
        {
            return Context.User?.FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList() ?? new List<string>();
        }

        private async Task<bool> VerifyProjectAccessAsync(Guid userId, Guid projectId)
        {
            // Implementation depends on your authorization logic
            // This is a placeholder
            return true;
        }
    }
}
```

## 3. Connection Tracking Service

### IConnectionTracker.cs

```csharp
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rogue.Web.Services
{
    public interface IConnectionTracker
    {
        Task AddConnectionAsync(Guid userId, string connectionId);
        Task RemoveConnectionAsync(Guid userId, string connectionId);
        Task<List<string>> GetConnectionsAsync(Guid userId);
        Task<bool> IsUserOnlineAsync(Guid userId);
        Task<int> GetOnlineUsersCountAsync();
        Task<List<Guid>> GetOnlineUsersAsync();
    }

    public class ConnectionTracker : IConnectionTracker
    {
        // Thread-safe dictionary: UserId -> List of ConnectionIds
        private readonly ConcurrentDictionary<Guid, HashSet<string>> _connections = new();
        private readonly ILogger<ConnectionTracker> _logger;

        public ConnectionTracker(ILogger<ConnectionTracker> logger)
        {
            _logger = logger;
        }

        public Task AddConnectionAsync(Guid userId, string connectionId)
        {
            _connections.AddOrUpdate(
                userId,
                new HashSet<string> { connectionId },
                (key, existingConnections) =>
                {
                    existingConnections.Add(connectionId);
                    return existingConnections;
                });

            _logger.LogDebug("Added connection {ConnectionId} for user {UserId}. Total: {Count}",
                connectionId, userId, _connections[userId].Count);

            return Task.CompletedTask;
        }

        public Task RemoveConnectionAsync(Guid userId, string connectionId)
        {
            if (_connections.TryGetValue(userId, out var connections))
            {
                connections.Remove(connectionId);

                if (connections.Count == 0)
                {
                    _connections.TryRemove(userId, out _);
                    _logger.LogDebug("User {UserId} is now offline", userId);
                }
                else
                {
                    _logger.LogDebug("Removed connection {ConnectionId} for user {UserId}. Remaining: {Count}",
                        connectionId, userId, connections.Count);
                }
            }

            return Task.CompletedTask;
        }

        public Task<List<string>> GetConnectionsAsync(Guid userId)
        {
            if (_connections.TryGetValue(userId, out var connections))
            {
                return Task.FromResult(connections.ToList());
            }

            return Task.FromResult(new List<string>());
        }

        public Task<bool> IsUserOnlineAsync(Guid userId)
        {
            return Task.FromResult(_connections.ContainsKey(userId));
        }

        public Task<int> GetOnlineUsersCountAsync()
        {
            return Task.FromResult(_connections.Count);
        }

        public Task<List<Guid>> GetOnlineUsersAsync()
        {
            return Task.FromResult(_connections.Keys.ToList());
        }
    }
}
```

## 4. Notification Service Integration

### INotificationHubService.cs

```csharp
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace Rogue.Web.Services
{
    public interface INotificationHubService
    {
        Task SendToUserAsync(Guid userId, string method, object data);
        Task SendToUsersAsync(List<Guid> userIds, string method, object data);
        Task SendToProjectAsync(Guid projectId, string method, object data);
        Task SendToRoleAsync(string role, string method, object data);
        Task BroadcastToAllAsync(string method, object data);
    }

    public class NotificationHubService : INotificationHubService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IConnectionTracker _connectionTracker;
        private readonly ILogger<NotificationHubService> _logger;

        public NotificationHubService(
            IHubContext<NotificationHub> hubContext,
            IConnectionTracker connectionTracker,
            ILogger<NotificationHubService> logger)
        {
            _hubContext = hubContext;
            _connectionTracker = connectionTracker;
            _logger = logger;
        }

        public async Task SendToUserAsync(Guid userId, string method, object data)
        {
            var connections = await _connectionTracker.GetConnectionsAsync(userId);

            if (!connections.Any())
            {
                _logger.LogDebug("User {UserId} is offline, notification not sent", userId);
                return;
            }

            await _hubContext.Clients.Clients(connections).SendAsync(method, data);

            _logger.LogInformation("Sent {Method} notification to user {UserId}", method, userId);
        }

        public async Task SendToUsersAsync(List<Guid> userIds, string method, object data)
        {
            var allConnections = new List<string>();

            foreach (var userId in userIds)
            {
                var connections = await _connectionTracker.GetConnectionsAsync(userId);
                allConnections.AddRange(connections);
            }

            if (!allConnections.Any())
            {
                _logger.LogDebug("No users online from list of {Count}", userIds.Count);
                return;
            }

            await _hubContext.Clients.Clients(allConnections).SendAsync(method, data);

            _logger.LogInformation("Sent {Method} notification to {Count} users",
                method, userIds.Count);
        }

        public async Task SendToProjectAsync(Guid projectId, string method, object data)
        {
            var groupName = $"project-{projectId}";
            await _hubContext.Clients.Group(groupName).SendAsync(method, data);

            _logger.LogInformation("Sent {Method} notification to project {ProjectId}",
                method, projectId);
        }

        public async Task SendToRoleAsync(string role, string method, object data)
        {
            var groupName = $"role-{role}";
            await _hubContext.Clients.Group(groupName).SendAsync(method, data);

            _logger.LogInformation("Sent {Method} notification to role {Role}", method, role);
        }

        public async Task BroadcastToAllAsync(string method, object data)
        {
            await _hubContext.Clients.All.SendAsync(method, data);

            _logger.LogInformation("Broadcast {Method} notification to all users", method);
        }
    }
}
```

## 5. Real-Time Notification Examples

### Invoice Approval Notification

```csharp
namespace Rogue.API.Services
{
    public class InvoiceApprovalService
    {
        private readonly IInvoiceRepo _invoiceRepo;
        private readonly INotificationHubService _hubService;
        private readonly INotificationRepo _notificationRepo;

        public async Task ApproveInvoiceAsync(Guid invoiceId, Guid approvedByUserId)
        {
            var invoice = await _invoiceRepo.GetByIdAsync(invoiceId);

            // Update invoice status
            invoice.Status = "Approved";
            invoice.ApprovedBy = approvedByUserId;
            invoice.ApprovedAt = DateTime.UtcNow;
            await _invoiceRepo.UpdateAsync(invoice);

            // Create notification record
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                UserId = invoice.CreatedBy,
                Type = "InvoiceApproved",
                Title = "Invoice Approved",
                Message = $"Invoice {invoice.InvoiceNumber} has been approved",
                Data = new
                {
                    InvoiceId = invoiceId,
                    InvoiceNumber = invoice.InvoiceNumber,
                    ApprovedBy = approvedByUserId
                },
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _notificationRepo.AddAsync(notification);

            // Send real-time notification via SignalR
            await _hubService.SendToUserAsync(
                invoice.CreatedBy,
                "InvoiceApproved",
                new
                {
                    NotificationId = notification.Id,
                    InvoiceId = invoiceId,
                    InvoiceNumber = invoice.InvoiceNumber,
                    ApprovedAt = invoice.ApprovedAt,
                    Message = notification.Message
                });

            // Also notify project team members
            await _hubService.SendToProjectAsync(
                invoice.ProjectId,
                "InvoiceStatusChanged",
                new
                {
                    InvoiceId = invoiceId,
                    Status = "Approved"
                });
        }
    }
}
```

### Job Ticket Status Change

```csharp
namespace Rogue.API.Services
{
    public class JobTicketService
    {
        private readonly IJobTicketRepo _jobTicketRepo;
        private readonly INotificationHubService _hubService;

        public async Task UpdateJobTicketStatusAsync(
            Guid jobTicketId,
            string newStatus,
            Guid updatedByUserId)
        {
            var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
            var oldStatus = jobTicket.Status;

            jobTicket.Status = newStatus;
            jobTicket.UpdatedBy = updatedByUserId;
            jobTicket.UpdatedAt = DateTime.UtcNow;
            await _jobTicketRepo.UpdateAsync(jobTicket);

            // Notify all users watching this project
            await _hubService.SendToProjectAsync(
                jobTicket.ProjectId,
                "JobTicketStatusChanged",
                new
                {
                    JobTicketId = jobTicketId,
                    JobTicketNumber = jobTicket.JobTicketNumber,
                    OldStatus = oldStatus,
                    NewStatus = newStatus,
                    UpdatedAt = jobTicket.UpdatedAt,
                    UpdatedBy = updatedByUserId
                });

            // Notify assigned employees
            if (jobTicket.AssignedEmployees != null && jobTicket.AssignedEmployees.Any())
            {
                await _hubService.SendToUsersAsync(
                    jobTicket.AssignedEmployees,
                    "JobTicketAssignmentUpdated",
                    new
                    {
                        JobTicketId = jobTicketId,
                        JobTicketNumber = jobTicket.JobTicketNumber,
                        Status = newStatus
                    });
            }
        }
    }
}
```

## 6. Client-Side JavaScript Implementation

### SignalR Connection Setup

```javascript
// notification-hub.js
class NotificationHubClient {
    constructor() {
        this.connection = null;
        this.isConnected = false;
    }

    async connect(accessToken) {
        // Build connection with JWT authentication
        this.connection = new signalR.HubConnectionBuilder()
            .withUrl("/hubs/notifications", {
                accessTokenFactory: () => accessToken
            })
            .withAutomaticReconnect({
                nextRetryDelayInMilliseconds: retryContext => {
                    // Exponential backoff: 0, 2, 10, 30 seconds, then every 30s
                    if (retryContext.previousRetryCount === 0) return 0;
                    if (retryContext.previousRetryCount === 1) return 2000;
                    if (retryContext.previousRetryCount === 2) return 10000;
                    return 30000;
                }
            })
            .configureLogging(signalR.LogLevel.Information)
            .build();

        // Event handlers
        this.connection.onclose(error => {
            console.error("SignalR connection closed:", error);
            this.isConnected = false;
            this.showDisconnectedMessage();
        });

        this.connection.onreconnecting(error => {
            console.warn("SignalR reconnecting:", error);
            this.showReconnectingMessage();
        });

        this.connection.onreconnected(connectionId => {
            console.info("SignalR reconnected:", connectionId);
            this.isConnected = true;
            this.hideConnectionMessages();
            this.rejoinGroups();
        });

        // Register server-to-client methods
        this.registerHandlers();

        // Start connection
        try {
            await this.connection.start();
            this.isConnected = true;
            console.info("SignalR connected successfully");
        } catch (error) {
            console.error("SignalR connection failed:", error);
            setTimeout(() => this.connect(accessToken), 5000); // Retry after 5s
        }
    }

    registerHandlers() {
        // Notification handlers
        this.connection.on("InvoiceApproved", data => {
            this.handleInvoiceApproved(data);
        });

        this.connection.on("JobTicketStatusChanged", data => {
            this.handleJobTicketStatusChanged(data);
        });

        this.connection.on("UnreadNotificationsCount", count => {
            this.updateNotificationBadge(count);
        });

        this.connection.on("NewNotification", notification => {
            this.showToastNotification(notification);
            this.playNotificationSound();
        });

        this.connection.on("JoinedProject", projectId => {
            console.info(`Joined project ${projectId}`);
        });

        this.connection.on("LeftProject", projectId => {
            console.info(`Left project ${projectId}`);
        });
    }

    async joinProject(projectId) {
        if (!this.isConnected) {
            console.warn("Cannot join project: not connected");
            return;
        }

        try {
            await this.connection.invoke("JoinProject", projectId);
        } catch (error) {
            console.error("Failed to join project:", error);
        }
    }

    async leaveProject(projectId) {
        if (!this.isConnected) return;

        try {
            await this.connection.invoke("LeaveProject", projectId);
        } catch (error) {
            console.error("Failed to leave project:", error);
        }
    }

    async markNotificationsAsRead(notificationIds) {
        if (!this.isConnected) return;

        try {
            await this.connection.invoke("MarkNotificationsAsRead", notificationIds);
        } catch (error) {
            console.error("Failed to mark notifications as read:", error);
        }
    }

    handleInvoiceApproved(data) {
        console.info("Invoice approved:", data);

        // Show toast notification
        this.showToast({
            title: "Invoice Approved",
            message: `Invoice ${data.InvoiceNumber} has been approved`,
            type: "success"
        });

        // Update UI if on invoices page
        if (window.location.pathname.includes("/invoices")) {
            this.updateInvoiceRow(data.InvoiceId, "Approved");
        }
    }

    handleJobTicketStatusChanged(data) {
        console.info("Job ticket status changed:", data);

        // Update UI if on job tickets page
        if (window.location.pathname.includes("/jobtickets")) {
            this.updateJobTicketRow(data.JobTicketId, data.NewStatus);
        }

        // Show toast notification
        this.showToast({
            title: "Job Ticket Updated",
            message: `Job ticket ${data.JobTicketNumber} status changed to ${data.NewStatus}`,
            type: "info"
        });
    }

    updateNotificationBadge(count) {
        const badge = document.getElementById("notification-badge");
        if (badge) {
            badge.textContent = count;
            badge.style.display = count > 0 ? "inline" : "none";
        }
    }

    showToastNotification(notification) {
        // Use your preferred toast library (Toastr, Bootstrap Toast, etc.)
        toastr.info(notification.Message, notification.Title);
    }

    playNotificationSound() {
        const audio = new Audio("/sounds/notification.mp3");
        audio.volume = 0.3;
        audio.play().catch(e => console.warn("Could not play sound:", e));
    }

    async disconnect() {
        if (this.connection) {
            await this.connection.stop();
            this.isConnected = false;
        }
    }
}

// Global instance
window.notificationHub = new NotificationHubClient();

// Initialize on page load
document.addEventListener("DOMContentLoaded", async () => {
    const accessToken = localStorage.getItem("jwt_token");
    if (accessToken) {
        await window.notificationHub.connect(accessToken);
    }
});
```

## 7. Dashboard Real-Time Metrics Hub

### DashboardHub.cs

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Rogue.Web.Hubs
{
    [Authorize(Roles = "Admin,Supervisor")]
    public class DashboardHub : Hub
    {
        private readonly IDashboardMetricsService _metricsService;
        private readonly ILogger<DashboardHub> _logger;

        public DashboardHub(
            IDashboardMetricsService metricsService,
            ILogger<DashboardHub> logger)
        {
            _metricsService = metricsService;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            // Send initial dashboard data
            var metrics = await _metricsService.GetCurrentMetricsAsync();
            await Clients.Caller.SendAsync("DashboardMetrics", metrics);

            await base.OnConnectedAsync();
        }

        public async Task SubscribeToMetrics(List<string> metricTypes)
        {
            foreach (var metricType in metricTypes)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"metrics-{metricType}");
            }

            _logger.LogInformation("Client subscribed to metrics: {MetricTypes}",
                string.Join(", ", metricTypes));
        }
    }

    // Background service to push metrics updates
    public class DashboardMetricsBackgroundService : BackgroundService
    {
        private readonly IHubContext<DashboardHub> _hubContext;
        private readonly IDashboardMetricsService _metricsService;
        private readonly ILogger<DashboardMetricsBackgroundService> _logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Fetch latest metrics
                    var metrics = await _metricsService.GetCurrentMetricsAsync();

                    // Broadcast to all dashboard subscribers
                    await _hubContext.Clients.All.SendAsync("DashboardMetrics", metrics, stoppingToken);

                    // Wait 30 seconds before next update
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error broadcasting dashboard metrics");
                }
            }
        }
    }
}
```

## 8. Scaling SignalR with Redis Backplane

### Redis Configuration (Production)

```csharp
// Startup.cs
public void ConfigureServices(IServiceCollection services)
{
    services.AddSignalR()
        .AddStackExchangeRedis(Configuration["Redis:ConnectionString"], options =>
        {
            options.Configuration.ChannelPrefix = "SoloManager";
            options.Configuration.AbortOnConnectFail = false;
            options.Configuration.ConnectRetry = 3;
            options.Configuration.ConnectTimeout = 5000;
        });
}
```

### appsettings.Production.json

```json
{
  "Redis": {
    "ConnectionString": "localhost:6379,abortConnect=false,ssl=true,password=YOUR_PASSWORD"
  },
  "SignalR": {
    "UseRedis": true
  }
}
```

## Best Practices

### 1. Always Authorize Hub Methods
```csharp
// ✅ CORRECT: Verify user has access before adding to group
[Authorize]
public async Task JoinProject(Guid projectId)
{
    var userId = GetUserId();
    var hasAccess = await VerifyProjectAccessAsync(userId, projectId);

    if (!hasAccess)
        throw new HubException("Access denied");

    await Groups.AddToGroupAsync(Context.ConnectionId, $"project-{projectId}");
}
```

### 2. Use Strongly-Typed Hubs
```csharp
// ✅ CORRECT: Interface for client methods
public interface INotificationClient
{
    Task InvoiceApproved(InvoiceApprovedDto data);
    Task JobTicketStatusChanged(JobTicketStatusDto data);
}

public class NotificationHub : Hub<INotificationClient>
{
    public async Task NotifyInvoiceApproval(Guid invoiceId)
    {
        await Clients.All.InvoiceApproved(new InvoiceApprovedDto { InvoiceId = invoiceId });
    }
}
```

### 3. Handle Reconnection Gracefully
```javascript
// ✅ CORRECT: Rejoin groups after reconnection
connection.onreconnected(async connectionId => {
    console.info("Reconnected, rejoining groups");

    // Rejoin all previously joined project groups
    for (const projectId of this.joinedProjects) {
        await connection.invoke("JoinProject", projectId);
    }
});
```

### 4. Use Connection Tracking for User Presence
```csharp
// ✅ CORRECT: Track multiple connections per user
public class ConnectionTracker
{
    private readonly ConcurrentDictionary<Guid, HashSet<string>> _connections = new();

    // User can have multiple browser tabs/devices
    public Task AddConnectionAsync(Guid userId, string connectionId)
    {
        _connections.AddOrUpdate(userId, new HashSet<string> { connectionId },
            (key, set) => { set.Add(connectionId); return set; });
    }
}
```

### 5. Limit Message Size and Frequency
```csharp
// ✅ CORRECT: Configure message size limits
services.AddSignalR(options =>
{
    options.MaximumReceiveMessageSize = 32 * 1024; // 32 KB max
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
});
```

## Common Patterns

### Pattern 1: User-Specific Notifications
```csharp
await _hubService.SendToUserAsync(userId, "NewMessage", messageDto);
```

### Pattern 2: Group Broadcasting (Project Team)
```csharp
await _hubService.SendToProjectAsync(projectId, "StatusUpdate", statusDto);
```

### Pattern 3: Role-Based Notifications (All Admins)
```csharp
await _hubService.SendToRoleAsync("Admin", "SystemAlert", alertDto);
```

### Pattern 4: System-Wide Broadcasts
```csharp
await _hubService.BroadcastToAllAsync("MaintenanceScheduled", maintenanceDto);
```

## Troubleshooting

### Issue 1: Clients Not Receiving Messages
**Solution**: Check connection state, verify JWT token is valid, ensure user is in correct group

### Issue 2: Multiple Connections for Same User
**Solution**: This is expected (multiple tabs/devices). Use ConnectionTracker to manage.

### Issue 3: SignalR Stops Working After Deploy
**Solution**: Enable Redis backplane for scale-out, or use Azure SignalR Service

### Issue 4: High Memory Usage
**Solution**: Implement connection limits, clean up inactive connections, use Redis backplane

## Related Skills
- dotnet-performance-patterns (async/await best practices)
- authentication-authorization (JWT authentication)
- hangfire-patterns (background job scheduling for metrics)

## References
- [SignalR Documentation](https://docs.microsoft.com/en-us/aspnet/core/signalr/introduction)
- [Redis Backplane](https://docs.microsoft.com/en-us/aspnet/core/signalr/redis-backplane)
- [Azure SignalR Service](https://azure.microsoft.com/en-us/services/signalr-service/)

---

**Version:** 1.0.0
**Last Updated:** 2025-11-18
**Applies To:** SoloManager Real-Time Communication Infrastructure
