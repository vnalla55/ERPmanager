using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface INotificationRepo
    {
        /// <summary>
        /// Notification mark as read in database.
        /// </summary>
        /// <param name="request"><see cref="ExpenseViewModel"/>The Expense model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel MarkAsRead(Guid id);
    }

    public class NotificationRepo: INotificationRepo
    {
        private readonly ILogger<NotificationRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public NotificationRepo(ILogger<NotificationRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel MarkAsRead(Guid id)
        {
            ApiResponseModel response= new ApiResponseModel();
            try
            {
                Notification notification = db.Notification.FirstOrDefault(p =>p.Status!=(int)StatusEnum.Deleted && p.Id == id);
                if (notification != null)
                {
                    notification.IsRead= true;
                    notification.ReadDate=DateTime.Now;
                    db.Entry(notification).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = CommonString.NotificationMarkAsReadMessage;
                    response.Data = notification.Id;
                }
                else  
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"NotificationRepo MarkAsRead - {ex}");
                response.Code= (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

    }
}
