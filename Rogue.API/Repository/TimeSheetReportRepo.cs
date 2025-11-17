using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using static Rogue.Common.Enums.PayrollEnums;

namespace Rogue.API.Repository
{
    public interface ITimeSheetReportRepo
    {
        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="TimeSheetViewModel"/> object.
        /// </returns>
        TimeSheetViewModel Add(Guid payScheduleId);

        /// <summary>
        /// Get all timesheet with pay from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllTimeSheetWithPay(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all timesheet without pay from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllTimeSheetWithoutPay(SearchRequestModel searchRequest);

        /// <summary>
        /// Get employee timesheet detail by perticular employee id ,pay schedule detail id and time sheet date from database.
        /// </summary>
        /// <param name="empId">The AccountDetailType identifier.</param>
        /// <param name="PayScheduleDetailId">The PayScheduleDetail identifier.</param>
        /// <param name="timeSheetDate">The time sheet date identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeTimeSheetDetail(Guid empId, Guid PayScheduleDetailId, DateTime timeSheetDate);

        /// <summary>
        /// This is use for grid column pay schedule name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel TimesheetReportPaySchedulerNameFilter();
    }

    public class TimeSheetReportRepo : ITimeSheetReportRepo
    {
        private readonly ILogger<TimeSheetReportRepo> _logger;
        public RogueDbContext db;

        public TimeSheetReportRepo(ILogger<TimeSheetReportRepo> logger, RogueDbContext _db)
        {
            _logger = logger;
            db = _db;
        }

        public TimeSheetViewModel Add(Guid payScheduleId)
        {
            try
            {
                TimeSheetViewModel timeSheetViewModel = new TimeSheetViewModel
                {
                    ListOfPayRollPeriod = (from p in db.PayScheduleDetail
                                           where p.PayScheduleId == payScheduleId
                                           orderby p.PayScheduleStartDate descending
                                           select new SelectListItem()
                                           {
                                               Text = p.PayScheduleStartDate.ToString("MMMM dd yyyy") + " - " + p.PayScheduleEndDate.ToString("MMMM dd yyyy"),
                                               Value = p.Id.ToString(),
                                           }).Distinct().ToList(),
                    PayRollPeriodId = db.PayScheduleDetail.Where(x => x.PayScheduleId == payScheduleId).OrderByDescending(r => r.PayScheduleStartDate).Select(x => x.Id).FirstOrDefault(),
                    PayScheduleId = payScheduleId,
                    ListOfUserType = new List<SelectListItem>() {
                        new SelectListItem()
                        {
                            Text = "All",
                            Value = "0",
                        },
                         new SelectListItem()
                        {
                            Text = "Employee",
                            Value = "1",
                        },
                          new SelectListItem()
                        {
                            Text = "Supervisor",
                            Value = "2",
                        },
                    }
                };
                return timeSheetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeSheetReportRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllTimeSheetWithoutPay(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                TimeSheetDetailWithoutPayViewModelData timeSheetDetailViewModelData = new TimeSheetDetailWithoutPayViewModelData();

                var psdate = db.PayScheduleDetail.Where(x => x.Id == searchRequest.PayScheduleDetailId).FirstOrDefault();

                List<Guid> psAssignedUserList = (from usr in db.Employee
                                                 join ps in db.EmployeePayrollSetting on usr.ID equals ps.EmployeeId
                                                 //join a in db.UserRoleMapping on usr.ID equals a.UserId into aa
                                                 //from ua in aa.DefaultIfEmpty()
                                                 //join r in db.Role on ua.RoleId equals r.RoleId
                                                 //where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                                 where usr.Status == (int)StatusEnum.Active
                                                 && ps.PayScheduleId == psdate.PayScheduleId
                                                 select usr.ID).ToList();

                #region JT EMP Details UOM hourl/daily & billtype : (bid /chhageorder) without

                IQueryable<TimeSheetDetailWithoutPayViewModel> JTEmptimeSheetDetailViewModels;

                var jtemp = (from jted in db.JobTicketEmployeeDetail
                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date || jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                && psAssignedUserList.Contains(jted.EmployeeId)
                             group new { jted } by new
                             {
                                 jted.EmployeeId
                             } into grp
                             select new
                             {
                                 EmployeeId = grp.Key.EmployeeId
                             }).ToList();

                if (searchRequest.UserType == 2) //supervisor
                {
                    var supervisordata = (from r in jtemp
                                          join us in db.Employee on r.EmployeeId equals us.ID
                                          join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                          where et.IsSupervisor == true
                                          select r
                                   );

                    JTEmptimeSheetDetailViewModels = (from jtehm in supervisordata
                                                      join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                      join usp in db.UserPayrollSetting on us.ID equals usp.UserId
                                                      let RBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           select jted.Hours).Sum()
                                                      let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                && uom.UnitOfMeasureName == "Daily"
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime > jted.Starttime
                                                                             select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let noon12AMHour = 24.00
                                                      let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                                  join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                  join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                  join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                  where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                     && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                     && searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false
                                                                                     && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                     && jted.Starttime != null && jted.Endtime != null
                                                                                     && jted.Endtime < jted.Starttime
                                                                                  select jt.JobTicketId).Any()
                                                      let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                                                                  (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                      && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                      && jt.JobDate.Date == searchRequest.TimeSheetDate.Date.AddDays(-1).Date
                                                                                                                      && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                      && jted.Starttime != null && jted.Endtime != null
                                                                                                                      && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                    : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?
                                                                                                                    (from jted in db.JobTicketEmployeeDetail
                                                                                                                     join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                     join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                     join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                     where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                        && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                        && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                                                                        && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                        && jted.Starttime != null && jted.Endtime != null
                                                                                                                        && jted.Endtime < jted.Starttime
                                                                                                                     select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                : (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                    && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                    && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                    && jted.Starttime != null && jted.Endtime != null
                                                                                    && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                      let OTBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                            join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                            join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                            join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                            where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                             && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                             && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            select jted.Hours).Sum()
                                                      let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                 && uom.UnitOfMeasureName == "Daily"
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime > jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                                join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                   && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                   && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                   && jted.Starttime != null && jted.Endtime != null
                                                                                   && jted.Endtime < jted.Starttime
                                                                                select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift

                                                      select new TimeSheetDetailWithoutPayViewModel()
                                                      {
                                                          EmployeeId = jtehm.EmployeeId,
                                                          EmployeeName = us.FirstName + " " + us.LastName,
                                                          EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                          RegularBilliableHours = RBHours,
                                                          RegularUnBilliableHours = 0,
                                                          OvertimeBilliableHours = OTBHours,
                                                          OvertimeUnBilliableHours = 0,
                                                          PTOHours = 0,
                                                      }).ToList().AsQueryable();
                }
                else if (searchRequest.UserType == 1) //emp
                {
                    var empdata = (from rs in jtemp
                                   join us in db.Employee on rs.EmployeeId equals us.ID
                                   //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                   //join r in db.Role on ur.RoleId equals r.RoleId
                                   //where r.Status == (int)StatusEnum.Active
                                   where us.Status == (int)StatusEnum.Active
                                       //&& r.RoleName == "Employee"
                                   select rs
                                   );

                    JTEmptimeSheetDetailViewModels = (from jtehm in empdata
                                                      join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                      join usp in db.UserPayrollSetting on us.ID equals usp.UserId
                                                      let RBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           select jted.Hours).Sum()
                                                      let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                && uom.UnitOfMeasureName == "Daily"
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime > jted.Starttime
                                                                             select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let noon12AMHour = 24.00
                                                      let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                                  join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                  join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                  join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                  where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                     && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                     && searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false
                                                                                     && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                     && jted.Starttime != null && jted.Endtime != null
                                                                                     && jted.Endtime < jted.Starttime
                                                                                  select jt.JobTicketId).Any()
                                                      let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                                                                  (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                      && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                      && jt.JobDate.Date == searchRequest.TimeSheetDate.Date.AddDays(-1).Date
                                                                                                                      && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                      && jted.Starttime != null && jted.Endtime != null
                                                                                                                      && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                    : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?
                                                                                                                    (from jted in db.JobTicketEmployeeDetail
                                                                                                                     join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                     join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                     join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                     where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                        && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                        && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                                                                        && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                        && jted.Starttime != null && jted.Endtime != null
                                                                                                                        && jted.Endtime < jted.Starttime
                                                                                                                     select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                : (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                    && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                    && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                    && jted.Starttime != null && jted.Endtime != null
                                                                                    && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                      let OTBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                            join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                            join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                            join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                            where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                             && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                             && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            select jted.Hours).Sum()
                                                      let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                 && uom.UnitOfMeasureName == "Daily"
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime > jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                                join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                   && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                   && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                   && jted.Starttime != null && jted.Endtime != null
                                                                                   && jted.Endtime < jted.Starttime
                                                                                select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                      select new TimeSheetDetailWithoutPayViewModel()
                                                      {
                                                          EmployeeId = jtehm.EmployeeId,
                                                          EmployeeName = us.FirstName + " " + us.LastName,
                                                          EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                          RegularBilliableHours = RBHours,
                                                          RegularUnBilliableHours = 0,
                                                          OvertimeBilliableHours = OTBHours,
                                                          OvertimeUnBilliableHours = 0,
                                                          PTOHours = 0,
                                                      }).ToList().AsQueryable();
                }
                else // ALL
                {

                    JTEmptimeSheetDetailViewModels = (from jtehm in jtemp
                                                      join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                      join usp in db.UserPayrollSetting on us.ID equals usp.UserId
                                                      let RBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                           && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           select jted.Hours).Sum()
                                                      let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                && uom.UnitOfMeasureName == "Daily"
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime > jted.Starttime
                                                                             select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let noon12AMHour = 24.00
                                                      let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                                  join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                  join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                  join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                  where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                     && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                     && searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false
                                                                                     && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                     && jted.Starttime != null && jted.Endtime != null
                                                                                     && jted.Endtime < jted.Starttime
                                                                                  select jt.JobTicketId).Any()
                                                      let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                                                                  (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                      && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                      && jt.JobDate.Date == searchRequest.TimeSheetDate.Date.AddDays(-1).Date
                                                                                                                      && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                      && jted.Starttime != null && jted.Endtime != null
                                                                                                                      && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                    : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?
                                                                                                                    (from jted in db.JobTicketEmployeeDetail
                                                                                                                     join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                     join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                     join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                     where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                        && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                        && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                                                                        && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                        && jted.Starttime != null && jted.Endtime != null
                                                                                                                        && jted.Endtime < jted.Starttime
                                                                                                                     select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                : (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                    && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                    && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                    && jted.Starttime != null && jted.Endtime != null
                                                                                    && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                      let OTBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                            join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                            join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                            join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                            where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                             && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                             && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            select jted.Hours).Sum()
                                                      let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                 && uom.UnitOfMeasureName == "Daily"
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime > jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                                join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                   && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                   && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                   && jted.Starttime != null && jted.Endtime != null
                                                                                   && jted.Endtime < jted.Starttime
                                                                                select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                      select new TimeSheetDetailWithoutPayViewModel()
                                                      {
                                                          EmployeeId = jtehm.EmployeeId,
                                                          EmployeeName = us.FirstName + " " + us.LastName,
                                                          EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                          RegularBilliableHours = RBHours,
                                                          RegularUnBilliableHours = 0,
                                                          OvertimeBilliableHours = OTBHours,
                                                          OvertimeUnBilliableHours = 0,
                                                          PTOHours = 0,
                                                      }).ToList().AsQueryable();
                }


                #endregion

                //var tmp = db.JobTicketEmployeeHoursMapping.Where(x => psAssignedUserList.Contains(x.EmployeeId) &&  x.PayScheduleDetailId == searchRequest.PayScheduleDetailId && (searchRequest.TimeSheetDate != DateTime.MinValue ? x.CreatedDate.Date == searchRequest.TimeSheetDate.Date : true)).GroupBy(x => new { x.PayScheduleDetailId, x.EmployeeId });
                var tmp = db.JobTicketEmployeeHoursMapping.Where(x => psAssignedUserList.Contains(x.EmployeeId) && (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date || x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)).ToList().GroupBy(x => new { x.EmployeeId });

                var result = tmp.Select(y => new
                {
                    //PayScheduleDetailId = y.Key.PayScheduleDetailId,
                    EmployeeId = y.Key.EmployeeId,
                    Quantity = y.Sum(x => x.Hours)
                });

                if (searchRequest.TimeSheetDate != DateTime.MinValue)
                {
                    var tmpDailyUomNightShiftEntry = (from jted in db.JobTicketEmployeeDetail
                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                      join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                      join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                      where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                         && uom.UnitOfMeasureName == "Daily"
                                                         && (jt.JobDate.Date == searchRequest.TimeSheetDate.Date || jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date)
                                                         && psAssignedUserList.Contains(jted.EmployeeId) && jted.IsOverTime == false
                                                         && jted.Starttime != null && jted.Endtime != null
                                                         && jted.Endtime < jted.Starttime
                                                      select jted
                                                           ).Distinct().ToList().GroupBy(p => p);
                    var resultDailyUomNightShift = tmpDailyUomNightShiftEntry.Select(y => new
                    {
                        EmployeeId = y.Key.EmployeeId,
                        Quantity = y.Sum(x => x.Hours)
                    });

                    result = result.Concat(resultDailyUomNightShift);
                }

                IQueryable<TimeSheetDetailWithoutPayViewModel> timeSheetDetailViewModels;

                if (searchRequest.UserType == 2) //supervisor
                {
                    var supervisordata = (from r in result
                                          join us in db.Employee on r.EmployeeId equals us.ID
                                          join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                          where et.IsSupervisor == true
                                          select r
                                   );

                    timeSheetDetailViewModels = (from jtehm in supervisordata
                                                 join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                 join usp in db.UserPayrollSetting on us.ID equals usp.UserId
                                                 //where jtehm.PayScheduleDetailId == searchRequest.PayScheduleDetailId
                                                 //let RBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == false).Sum(r => r.Hours)
                                                 let RBHoursHourly = (from jted in db.JobTicketEmployeeHoursMapping
                                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                      where //jted.PayScheduleDetailId == jtehm.PayScheduleDetailId &&
                                                                      jted.JobTicketEmployeeDetailId > 0
                                                                       && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                       && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                      select jted.Hours).Sum()
                                                 let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                        join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                        join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                        join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                        where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                           && uom.UnitOfMeasureName == "Daily"
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                           && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           && jted.Starttime != null && jted.Endtime != null
                                                                           && jted.Endtime > jted.Starttime
                                                                        select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let noon12AMHour = 24.00
                                                 let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                && (uom.UnitOfMeasureName == "Daily")
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime < jted.Starttime
                                                                             select jt.JobTicketId).Any()
                                                 let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                        : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?

                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                           : (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                 && (uom.UnitOfMeasureName == "Daily")
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime < jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                 //let OTBHours = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 //let OTBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date) && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && uom.UnitOfMeasureName == "Daily"
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime > jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                              && (uom.UnitOfMeasureName == "Daily")
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                              && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                              && jted.Starttime != null && jted.Endtime != null
                                                                              && jted.Endtime < jted.Starttime
                                                                           select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                 let RUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && cico.Status == (int)StatusEnum.Active //&&
                                                                //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                && jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId && jte.IsOverTime == false &&
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                select jte.Hours).Sum()
                                                 let OTUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                 join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                 where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jte.IsOverTime == true && cico.Status == (int)StatusEnum.Active //&&
                                                                                                                                                                                                  //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                  && jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId &&
                                                                  (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                 select jte.Hours).Sum()
                                                 select new TimeSheetDetailWithoutPayViewModel()
                                                 {
                                                     EmployeeId = jtehm.EmployeeId,
                                                     EmployeeName = us.FirstName + " " + us.LastName,
                                                     EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                     RegularBilliableHours = RBHours,
                                                     RegularUnBilliableHours = RUHours,
                                                     ////TotalRegularHours = RBHours + RUHours,
                                                     OvertimeBilliableHours = OTBHours,
                                                     OvertimeUnBilliableHours = OTUHours,
                                                     ////TotalOvertimeHours = OTBHours + OTUHours,
                                                     ////TotalHours = RBHours + RUHours + OTBHours + OTUHours,
                                                     PTOHours = 0
                                                 }).ToList().AsQueryable();
                }
                else if (searchRequest.UserType == 1) //emp
                {
                    var empdata = (from rs in result
                                   join us in db.Employee on rs.EmployeeId equals us.ID
                                   //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                   //join r in db.Role on ur.RoleId equals r.RoleId
                                   //where r.Status == (int)StatusEnum.Active
                                   where us.Status == (int)StatusEnum.Active
                                       //&& r.RoleName == "Employee"
                                   select rs
                                   );

                    timeSheetDetailViewModels = (from jtehm in empdata
                                                 join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                 join usp in db.UserPayrollSetting on us.ID equals usp.UserId
                                                 //where jtehm.PayScheduleDetailId == searchRequest.PayScheduleDetailId
                                                 let RBHoursHourly = (from jted in db.JobTicketEmployeeHoursMapping
                                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                      where //jted.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                        jted.JobTicketEmployeeDetailId > 0
                                                                       && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                       && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                      select jted.Hours).Sum()
                                                 let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                        join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                        join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                        join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                        where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                           && uom.UnitOfMeasureName == "Daily"
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                           && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           && jted.Starttime != null && jted.Endtime != null
                                                                           && jted.Endtime > jted.Starttime
                                                                        select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let noon12AMHour = 24.00
                                                 let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                && (uom.UnitOfMeasureName == "Daily")
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime < jted.Starttime
                                                                             select jt.JobTicketId).Any()
                                                 let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                        : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?

                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                           : (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                 && (uom.UnitOfMeasureName == "Daily")
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime < jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                 let OTBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date) && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && uom.UnitOfMeasureName == "Daily"
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime > jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                              && (uom.UnitOfMeasureName == "Daily")
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                              && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                              && jted.Starttime != null && jted.Endtime != null
                                                                              && jted.Endtime < jted.Starttime
                                                                           select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                 let RUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && cico.Status == (int)StatusEnum.Active //&&
                                                                //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                && jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId && jte.IsOverTime == false &&
                                                                (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                select jte.Hours).Sum()
                                                 let OTUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                 join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                 where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jte.IsOverTime == true && cico.Status == (int)StatusEnum.Active //&&
                                                                                                                                                                                                  //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                  && jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId &&
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                 select jte.Hours).Sum()


                                                 select new TimeSheetDetailWithoutPayViewModel()
                                                 {
                                                     EmployeeId = jtehm.EmployeeId,
                                                     EmployeeName = us.FirstName + " " + us.LastName,
                                                     EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                     RegularBilliableHours = RBHours,
                                                     RegularUnBilliableHours = RUHours,
                                                     ////TotalRegularHours = RBHours + RUHours,
                                                     OvertimeBilliableHours = OTBHours,
                                                     OvertimeUnBilliableHours = OTUHours,
                                                     ////TotalOvertimeHours = OTBHours + OTUHours,
                                                     ////TotalHours = RBHours + RUHours + OTBHours + OTUHours,
                                                     PTOHours = 0
                                                 }).ToList().AsQueryable();
                }
                else // ALL
                {

                    timeSheetDetailViewModels = (from jtehm in result
                                                 join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                 join usp in db.UserPayrollSetting on us.ID equals usp.UserId
                                                 //let RBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == false).Sum(r => r.Hours)
                                                 let RBHoursHourly = (from jted in db.JobTicketEmployeeHoursMapping
                                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                      where //jted.PayScheduleDetailId == jtehm.PayScheduleDetailId
                                                                         (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date) &&
                                                                       jted.JobTicketEmployeeDetailId > 0
                                                                       && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                       && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                      select jted.Hours).Sum()
                                                 let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                        join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                        join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                        join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                        where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                           && uom.UnitOfMeasureName == "Daily"
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                           && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           && jted.Starttime != null && jted.Endtime != null
                                                                           && jted.Endtime > jted.Starttime
                                                                        select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let noon12AMHour = 24.00
                                                 let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                && (uom.UnitOfMeasureName == "Daily")
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime < jted.Starttime
                                                                             select jt.JobTicketId).Any()
                                                 let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                        : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?

                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                           : (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                 && (uom.UnitOfMeasureName == "Daily")
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime < jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                 let OTBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date) && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && uom.UnitOfMeasureName == "Daily"
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime > jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                              && (uom.UnitOfMeasureName == "Daily")
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                              && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                              && jted.Starttime != null && jted.Endtime != null
                                                                              && jted.Endtime < jted.Starttime
                                                                           select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                 let RUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && cico.Status == (int)StatusEnum.Active &&
                                                                //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                (searchRequest.TimeSheetDate != DateTime.MinValue ? jte.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : jte.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && jte.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                && jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId && jte.IsOverTime == false &&
                                                                (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                select jte.Hours).Sum()
                                                 let OTUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                 join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                 where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jte.IsOverTime == true && cico.Status == (int)StatusEnum.Active
                                                                  //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId
                                                                  && (searchRequest.TimeSheetDate != DateTime.MinValue ? jte.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : jte.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && jte.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                  && jte.EmployeeId == jtehm.EmployeeId && jte.ClockInClockOutId > 0 &&
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                 select jte.Hours).Sum()

                                                 select new TimeSheetDetailWithoutPayViewModel()
                                                 {
                                                     EmployeeId = jtehm.EmployeeId,
                                                     EmployeeName = us.FirstName + " " + us.LastName,
                                                     EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                     RegularBilliableHours = RBHours,
                                                     RegularUnBilliableHours = RUHours,
                                                     ////TotalRegularHours = RBHours + RUHours,
                                                     OvertimeBilliableHours = OTBHours,
                                                     OvertimeUnBilliableHours = OTUHours,
                                                     ////TotalOvertimeHours = OTBHours + OTUHours,
                                                     ////TotalHours = RBHours + RUHours + OTBHours + OTUHours,
                                                     PTOHours = 0
                                                 }).ToList().AsQueryable();
                }

                #region PTO
                // PTO Start

                IQueryable<TimeSheetDetailWithoutPayViewModel> PTOtimeSheetDetailViewModels;

                var tmppto = db.TimeOffRequest.Where(x => x.ApprovedStatus == (int)ApprovedStatusEnum.Approved && x.Status == (int)StatusEnum.Active
                                                //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? x.CreatedDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                //&& x.CreatedDate.Date >= psdate.PayScheduleStartDate.Date && x.CreatedDate.Date <= psdate.PayScheduleEndDate.Date
                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? x.CreatedDate.Date == searchRequest.TimeSheetDate.Date : x.CreatedDate.Date >= psdate.PayScheduleStartDate.Date && x.CreatedDate.Date <= psdate.PayScheduleEndDate.Date)
                                                && psAssignedUserList.Contains(x.EmployeeId)
                                                ).GroupBy(x => new { x.EmployeeId });

                var resultpto = tmppto.Select(y => new
                {
                    EmployeeId = y.Key.EmployeeId,
                    TotalHours = y.Sum(x => x.TotalHours),

                });

                if (searchRequest.UserType == 2)  //supervisor
                {
                    var PTOsup = (from r in resultpto
                                  join us in db.Employee on r.EmployeeId equals us.ID
                                  join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                  where et.IsSupervisor == true
                                  select r
                                  );

                    PTOtimeSheetDetailViewModels = (from pdr in PTOsup
                                                    join us in db.Employee on pdr.EmployeeId equals us.ID
                                                    join usp in db.UserPayrollSetting on us.ID equals usp.UserId

                                                    let PTOHours = (from tor in db.TimeOffRequest
                                                                    join trd in db.TimeOffRequestDetail on tor.Id equals trd.TimeOffRequestId
                                                                    where tor.EmployeeId == tor.EmployeeId && tor.ApprovedStatus == (int)ApprovedStatusEnum.Approved && tor.Status == (int)StatusEnum.Active
                                                                    && (tor.ReasonId == (int)PayrollEnums.PayType.PTOPay || tor.ReasonId == (int)PayrollEnums.PayType.SickLeavePay || tor.ReasonId == (int)PayrollEnums.PayType.VacationPay)
                                                                    //&& trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date
                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? trd.TimeOfDay.Date == searchRequest.TimeSheetDate.Date : trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date)
                                                                    select tor.TotalHours).Sum()

                                                    select new TimeSheetDetailWithoutPayViewModel()
                                                    {
                                                        EmployeeId = pdr.EmployeeId,
                                                        EmployeeName = us.FirstName + " " + us.LastName,
                                                        EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                        RegularBilliableHours = 0,
                                                        RegularUnBilliableHours = 0,
                                                        OvertimeBilliableHours = 0,
                                                        OvertimeUnBilliableHours = 0,
                                                        PTOHours = PTOHours,
                                                    });
                }
                else if (searchRequest.UserType == 1) // Employee
                {
                    var PTOemp = (from rs in resultpto
                                  join us in db.Employee on rs.EmployeeId equals us.ID
                                  //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                  //join r in db.Role on ur.RoleId equals r.RoleId
                                  //where r.Status == (int)StatusEnum.Active
                                  where us.Status == (int)StatusEnum.Active
                                      //&& r.RoleName == "Employee"
                                  select rs
                                  );

                    PTOtimeSheetDetailViewModels = (from pdr in PTOemp
                                                    join us in db.Employee on pdr.EmployeeId equals us.ID
                                                    join usp in db.UserPayrollSetting on us.ID equals usp.UserId

                                                    let PTOHours = (from tor in db.TimeOffRequest
                                                                    join trd in db.TimeOffRequestDetail on tor.Id equals trd.TimeOffRequestId
                                                                    where tor.EmployeeId == tor.EmployeeId && tor.ApprovedStatus == (int)ApprovedStatusEnum.Approved && tor.Status == (int)StatusEnum.Active
                                                                    && (tor.ReasonId == (int)PayrollEnums.PayType.PTOPay || tor.ReasonId == (int)PayrollEnums.PayType.SickLeavePay || tor.ReasonId == (int)PayrollEnums.PayType.VacationPay)
                                                                    //&& trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date
                                                                   && (searchRequest.TimeSheetDate != DateTime.MinValue ? trd.TimeOfDay.Date == searchRequest.TimeSheetDate.Date : trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date)
                                                                    select tor.TotalHours).Sum()

                                                    select new TimeSheetDetailWithoutPayViewModel()
                                                    {
                                                        EmployeeId = pdr.EmployeeId,
                                                        EmployeeName = us.FirstName + " " + us.LastName,
                                                        EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                        RegularBilliableHours = 0,
                                                        RegularUnBilliableHours = 0,
                                                        OvertimeBilliableHours = 0,
                                                        OvertimeUnBilliableHours = 0,
                                                        PTOHours = PTOHours,
                                                    });
                }
                else
                {
                    PTOtimeSheetDetailViewModels = (from pdr in resultpto
                                                    join us in db.Employee on pdr.EmployeeId equals us.ID
                                                    join usp in db.UserPayrollSetting on us.ID equals usp.UserId

                                                    let PTOHours = (from tor in db.TimeOffRequest
                                                                    join trd in db.TimeOffRequestDetail on tor.Id equals trd.TimeOffRequestId
                                                                    where tor.EmployeeId == tor.EmployeeId && tor.ApprovedStatus == (int)ApprovedStatusEnum.Approved && tor.Status == (int)StatusEnum.Active
                                                                    && (tor.ReasonId == (int)PayrollEnums.PayType.PTOPay || tor.ReasonId == (int)PayrollEnums.PayType.SickLeavePay || tor.ReasonId == (int)PayrollEnums.PayType.VacationPay)
                                                                    //&& trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date
                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? trd.TimeOfDay.Date == searchRequest.TimeSheetDate.Date : trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date)
                                                                    select tor.TotalHours).Sum()

                                                    select new TimeSheetDetailWithoutPayViewModel()
                                                    {
                                                        EmployeeId = pdr.EmployeeId,
                                                        EmployeeName = us.FirstName + " " + us.LastName,
                                                        EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                        RegularBilliableHours = 0,
                                                        RegularUnBilliableHours = 0,
                                                        OvertimeBilliableHours = 0,
                                                        OvertimeUnBilliableHours = 0,
                                                        PTOHours = PTOHours,
                                                    });
                }

                // PTO End 
                #endregion

                timeSheetDetailViewModels = JTEmptimeSheetDetailViewModels.Concat(timeSheetDetailViewModels).Concat(PTOtimeSheetDetailViewModels);


                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    timeSheetDetailViewModels = timeSheetDetailViewModels.Where(e => e.EmployeeName.ToLower().Contains(searchTextLower) ||
                                                                                     e.EmployeePayRollType.ToLower().Contains(searchTextLower)
                                                                                    );
                }
                timeSheetDetailViewModels = timeSheetDetailViewModels.ApplyFiltering(searchRequest.request.Filters);
                timeSheetDetailViewModelData.Total = timeSheetDetailViewModels.Count();
                timeSheetDetailViewModels = timeSheetDetailViewModels.ApplySorting(searchRequest.request.Sorts);
                timeSheetDetailViewModels = timeSheetDetailViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                var finallist = timeSheetDetailViewModels.ToList().GroupBy(x => new { x.EmployeeId, x.EmployeeName, x.EmployeePayRollType });

                var TimeSheetDataLst = finallist.Select(y => new TimeSheetDetailWithoutPayViewModel()
                {
                    EmployeeId = y.Key.EmployeeId,
                    EmployeeName = y.Key.EmployeeName,
                    EmployeePayRollType = y.Key.EmployeePayRollType,
                    RegularBilliableHours = y.Sum(x => x.RegularBilliableHours),
                    RegularUnBilliableHours = y.Sum(x => x.RegularUnBilliableHours),
                    OvertimeBilliableHours = y.Sum(x => x.OvertimeBilliableHours),
                    OvertimeUnBilliableHours = y.Sum(x => x.OvertimeUnBilliableHours),
                    PTOHours = y.Sum(x => x.PTOHours)
                }).ToList();

                timeSheetDetailViewModelData.Data = TimeSheetDataLst;

                //timeSheetDetailViewModelData.Data = timeSheetDetailViewModels.ToList();
                foreach (var item in timeSheetDetailViewModelData.Data)
                {
                    item.PayScheduleDetailId = searchRequest.PayScheduleDetailId;
                }
                response.Data = timeSheetDetailViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeSheetReportRepo GetAllTimeSheetWithoutPay - {ex}");
                return null;
            }
        }

        public ApiResponseModel EmployeeTimeSheetDetail(Guid empId, Guid PayScheduleDetailId, DateTime timeSheetDate)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();

                EmpTimesheetList emptimesheet = new EmpTimesheetList();

                //Pay Schedule Type Weekly & Bi-Weekly

                var psdDate = (from psd in db.PayScheduleDetail
                               join ps in db.PaySchedule on psd.PayScheduleId equals ps.PayScheduleId
                               where psd.Id == PayScheduleDetailId
                               select new PayScheduleData
                               {
                                   PayscheduleName = ps.PayScheduleName,
                                   PayFreqType = ps.PayFrequency,
                                   PayStartDate = psd.PayScheduleStartDate,
                                   PayEndDate = psd.PayScheduleEndDate
                               }).FirstOrDefault();

                // JT EMP Details UOM hourl/daily & billtype not in (bid /chhageorder) without //

                var empjt = (from jted in db.JobTicketEmployeeDetail
                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                             join a in db.JobTicket on jt.JobTicketId equals a.ParentId into aa
                             from jtchild in aa.DefaultIfEmpty()
                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                              && (timeSheetDate != DateTime.MinValue ? (jt.JobDate.Date == timeSheetDate.Date || jt.JobDate.Date == timeSheetDate.AddDays(-1).Date) : jt.JobDate.Date >= psdDate.PayStartDate.Date && jt.JobDate.Date <= psdDate.PayEndDate.Date)
                              && jted.EmployeeId == empId
                             select new EmployeeTimeSheetDetailViewModel
                             {
                                 Date = jt.JobDate,
                                 TimeType = "Field Ticket",
                                 StartTime = DateTime.Today.Add((TimeSpan)jted.Starttime).ToString("hh:mm tt"),
                                 EndTime = DateTime.Today.Add((TimeSpan)jted.Endtime).ToString("hh:mm tt"),
                                 //TotalHours = jted.IsOverTime == false ? jted.Hours : 0,
                                 Hours = Convert.ToDecimal((jted.Endtime.Value - jted.Starttime.Value).TotalHours),
                                 TotalHours = jted.IsOverTime == false ? Convert.ToDecimal((jted.Endtime.Value - jted.Starttime.Value).TotalHours) : 0,
                                 Description = "",
                                 //TotalOTHours = jted.IsOverTime == true ? jted.Hours : 0,
                                 TotalOTHours = jted.IsOverTime == true ? Convert.ToDecimal((jted.Endtime.Value - jted.Starttime.Value).TotalHours) : 0,
                                 PerDiemRate = 0,
                                 JTicketID = jt.JobTicketId.ToString(),
                                 JTicketNo = jt.JobTicketNo,
                                 Miles = 0,
                                 RatePerMile = 0,
                                 JobTicketParentId = jt.ParentId,
                                 JobTicketChildId = jtchild.JobTicketId,

                             }).ToList();

                if (empjt != null && empjt.Count > 0)
                {
                    List<EmployeeTimeSheetDetailViewModel> listOfSplitedNightShift = new List<EmployeeTimeSheetDetailViewModel>();
                    var nightShiftEntry = empjt.Where(p => DateTime.Parse(p.EndTime).TimeOfDay < DateTime.Parse(p.StartTime).TimeOfDay).ToList();
                    if (nightShiftEntry != null && nightShiftEntry.Count > 0) //Night Shift Record Found in Jt
                    {
                        foreach (var item in nightShiftEntry)
                        {
                            double noonHour12AM = 24;
                            var firstStartTime = DateTime.Parse(item.StartTime).TimeOfDay;
                            //var firstEndTime = CommonMethods.EndOfDay12AM(item.Date);
                            var totalHourFirstShift = noonHour12AM - (firstStartTime).TotalHours;
                            EmployeeTimeSheetDetailViewModel firstShift = new EmployeeTimeSheetDetailViewModel()
                            {
                                Date = item.Date,
                                TimeType = item.TimeType,
                                Description = item.Description,
                                StartTime = item.StartTime,
                                EndTime = CommonMethods.EndOfDay12AM(item.Date).ToString("hh:mm tt"),
                                Hours = (decimal)totalHourFirstShift,
                                PerDiemRate = item.PerDiemRate,
                                Miles = item.Miles,
                                RatePerMile = item.RatePerMile,
                                JTicketID = item.JTicketID,
                                JTicketNo = item.JTicketNo,
                                TotalHours = item.IsOverTime == false ? (decimal)totalHourFirstShift : 0,
                                TotalOTHours = item.IsOverTime == true ? (decimal)totalHourFirstShift : 0,
                                JobTicketChildId = Guid.Parse(item.JTicketID)
                            };
                            listOfSplitedNightShift.Add(firstShift);

                            var secondStartTime = CommonMethods.StartOfDay(item.Date.AddDays(1)).TimeOfDay;
                            var secondEndTime = DateTime.Parse(item.EndTime).TimeOfDay;
                            var totalHourSecondShift = (secondEndTime - secondStartTime).TotalHours;
                            EmployeeTimeSheetDetailViewModel secondShift = new EmployeeTimeSheetDetailViewModel()
                            {
                                Date = item.Date.AddDays(1),
                                TimeType = item.TimeType,
                                Description = item.Description,
                                StartTime = CommonMethods.StartOfDay(item.Date.AddDays(1)).ToString("hh:mm tt"),
                                EndTime = item.EndTime,
                                Hours = (decimal)totalHourSecondShift,
                                PerDiemRate = item.PerDiemRate,
                                Miles = item.Miles,
                                RatePerMile = item.RatePerMile,
                                JTicketID = item.JTicketID,
                                JTicketNo = item.JTicketNo,
                                TotalHours = item.IsOverTime == false ? (decimal)totalHourSecondShift : 0,
                                TotalOTHours = item.IsOverTime == true ? (decimal)totalHourSecondShift : 0,
                                JobTicketParentId = Guid.Parse(item.JTicketID)
                            };
                            listOfSplitedNightShift.Add(secondShift);
                        }
                    }

                    var reguarJtempList = empjt.Where(p => DateTime.Parse(p.StartTime).TimeOfDay < DateTime.Parse(p.EndTime).TimeOfDay).ToList();
                    if (reguarJtempList != null && reguarJtempList.Count > 0)
                    {
                        empjt = reguarJtempList;   //Reguar Entrys
                    }
                    if (listOfSplitedNightShift != null && listOfSplitedNightShift.Count > 0) //
                    {
                        reguarJtempList.AddRange(listOfSplitedNightShift);    // Add All Splited Entry To Regular Entry
                        empjt = reguarJtempList;     // Assign list to Reguar Entrys + All Splited Entry
                    }
                }

                // JT EMP Details UOM hourl/daily & billtyp e= bid /chhageorder & Clockin clockout Data

                var jtempdata = (from jt in db.JobTicketEmployeeHoursMapping
                                 join jted in db.JobTicketEmployeeDetail on jt.JobTicketEmployeeDetailId equals jted.Id
                                 join j in db.JobTicket on jt.JobTicketId equals j.JobTicketId
                                 join a in db.JobTicket on j.JobTicketId equals a.ParentId into aa
                                 from jtchild in aa.DefaultIfEmpty()
                                 where jt.EmployeeId == empId
                                 //&& jt.PayScheduleDetailId == PayScheduleDetailId
                                 && (timeSheetDate != DateTime.MinValue ? (jt.ModuleCreateDate.Date == timeSheetDate.Date || jt.ModuleCreateDate.Date == timeSheetDate.AddDays(-1).Date) : jt.ModuleCreateDate.Date >= psdDate.PayStartDate.Date && jt.ModuleCreateDate.Date <= psdDate.PayEndDate.Date)
                                        && jt.JobTicketId != null && jt.JobTicketEmployeeDetailId > 0
                                 select new EmployeeTimeSheetDetailViewModel
                                 {
                                     Date = j.JobDate,
                                     TimeType = "Field Ticket",
                                     StartTime = DateTime.Today.Add((TimeSpan)jted.Starttime).ToString("hh:mm tt"),
                                     EndTime = DateTime.Today.Add((TimeSpan)jted.Endtime).ToString("hh:mm tt"),
                                     //TotalHours = (TimeSpan)jted.Endtime - (TimeSpan)jted.Starttime,
                                     Hours = jt.Hours,
                                     TotalHours = jt.IsOverTime == false ? jt.Hours : 0,
                                     Description = "",
                                     TotalOTHours = jt.IsOverTime == true ? jt.Hours : 0,
                                     PerDiemRate = 0,
                                     JTicketID = jt.JobTicketId.ToString(),
                                     JTicketNo = j.JobTicketNo,
                                     Miles = 0,
                                     RatePerMile = 0,
                                     JobTicketParentId = j.ParentId,
                                     JobTicketChildId = jtchild.JobTicketId,
                                     IsOverTime = jt.IsOverTime
                                 }).ToList();
                var bidOrChangeOrderAndDailyUOMJTRecords = (from jted in db.JobTicketEmployeeDetail
                                                            join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                            join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                            join a in db.JobTicket on jt.JobTicketId equals a.ParentId into aa
                                                            from jtchild in aa.DefaultIfEmpty()
                                                            join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                            where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                             && (uom.UnitOfMeasureName == "Daily")
                                                             && (timeSheetDate != DateTime.MinValue ? (jt.JobDate.Date == timeSheetDate.Date || jt.JobDate.Date == timeSheetDate.AddDays(-1).Date) : jt.JobDate.Date >= psdDate.PayStartDate.Date && jt.JobDate.Date <= psdDate.PayEndDate.Date)
                                                             && jted.EmployeeId == empId
                                                            select new EmployeeTimeSheetDetailViewModel
                                                            {
                                                                Date = jt.JobDate,
                                                                TimeType = "Field Ticket",
                                                                StartTime = DateTime.Today.Add((TimeSpan)jted.Starttime).ToString("hh:mm tt"),
                                                                EndTime = DateTime.Today.Add((TimeSpan)jted.Endtime).ToString("hh:mm tt"),
                                                                //TotalHours = jted.IsOverTime == false ? jted.Hours : 0,
                                                                Hours = Convert.ToDecimal((jted.Endtime.Value - jted.Starttime.Value).TotalHours),
                                                                TotalHours = jted.IsOverTime == false ? Convert.ToDecimal((jted.Endtime.Value - jted.Starttime.Value).TotalHours) : 0,
                                                                Description = "",
                                                                //TotalOTHours = jted.IsOverTime == true ? jted.Hours : 0,
                                                                TotalOTHours = jted.IsOverTime == true ? Convert.ToDecimal((jted.Endtime.Value - jted.Starttime.Value).TotalHours) : 0,
                                                                PerDiemRate = 0,
                                                                JTicketID = jt.JobTicketId.ToString(),
                                                                JTicketNo = jt.JobTicketNo,
                                                                Miles = 0,
                                                                RatePerMile = 0,
                                                                JobTicketParentId = jt.ParentId,
                                                                JobTicketChildId = jtchild.JobTicketId,
                                                            }).ToList();
                if (bidOrChangeOrderAndDailyUOMJTRecords != null && bidOrChangeOrderAndDailyUOMJTRecords.Count > 0)
                {
                    jtempdata.AddRange(bidOrChangeOrderAndDailyUOMJTRecords);
                }

                if (jtempdata != null && jtempdata.Count > 0)
                {
                    List<EmployeeTimeSheetDetailViewModel> listOfSplitedNightShift = new List<EmployeeTimeSheetDetailViewModel>();
                    var nightShiftEntry = jtempdata.Where(p => DateTime.Parse(p.EndTime).TimeOfDay < DateTime.Parse(p.StartTime).TimeOfDay).ToList();
                    if (nightShiftEntry != null && nightShiftEntry.Count > 0) //Night Shift Record Found in Jt
                    {
                        foreach (var item in nightShiftEntry)
                        {
                            double noonHour12AM = 24;
                            var firstStartTime = DateTime.Parse(item.StartTime).TimeOfDay;
                            //var firstEndTime = CommonMethods.EndOfDay12AM(item.Date);
                            var totalHourFirstShift = noonHour12AM - (firstStartTime).TotalHours;
                            EmployeeTimeSheetDetailViewModel firstShift = new EmployeeTimeSheetDetailViewModel()
                            {
                                Date = item.Date,
                                TimeType = item.TimeType,
                                Description = item.Description,
                                StartTime = item.StartTime,
                                EndTime = CommonMethods.EndOfDay12AM(item.Date).ToString("hh:mm tt"),
                                Hours = (decimal)totalHourFirstShift,
                                PerDiemRate = item.PerDiemRate,
                                Miles = item.Miles,
                                RatePerMile = item.RatePerMile,
                                JTicketID = item.JTicketID,
                                JTicketNo = item.JTicketNo,
                                TotalHours = item.IsOverTime == false ? (decimal)totalHourFirstShift : 0,
                                TotalOTHours = item.IsOverTime == true ? (decimal)totalHourFirstShift : 0,
                                JobTicketChildId = Guid.Parse(item.JTicketID)
                            };
                            listOfSplitedNightShift.Add(firstShift);

                            var secondStartTime = CommonMethods.StartOfDay(item.Date.AddDays(1)).TimeOfDay;
                            var secondEndTime = DateTime.Parse(item.EndTime).TimeOfDay;
                            var totalHourSecondShift = (secondEndTime - secondStartTime).TotalHours;
                            EmployeeTimeSheetDetailViewModel secondShift = new EmployeeTimeSheetDetailViewModel()
                            {
                                Date = item.Date.AddDays(1),
                                TimeType = item.TimeType,
                                Description = item.Description,
                                StartTime = CommonMethods.StartOfDay(item.Date.AddDays(1)).ToString("hh:mm tt"),
                                EndTime = item.EndTime,
                                Hours = (decimal)totalHourSecondShift,
                                PerDiemRate = item.PerDiemRate,
                                Miles = item.Miles,
                                RatePerMile = item.RatePerMile,
                                JTicketID = item.JTicketID,
                                JTicketNo = item.JTicketNo,
                                TotalHours = item.IsOverTime == false ? (decimal)totalHourSecondShift : 0,
                                TotalOTHours = item.IsOverTime == true ? (decimal)totalHourSecondShift : 0,
                                JobTicketParentId = Guid.Parse(item.JTicketID)
                            };
                            listOfSplitedNightShift.Add(secondShift);
                        }
                    }

                    var reguarJtempList = jtempdata.Where(p => DateTime.Parse(p.StartTime).TimeOfDay < DateTime.Parse(p.EndTime).TimeOfDay).ToList();
                    if (reguarJtempList != null && reguarJtempList.Count > 0)
                    {
                        jtempdata = reguarJtempList;   //Reguar Entrys
                    }
                    if (listOfSplitedNightShift != null && listOfSplitedNightShift.Count > 0) //
                    {
                        reguarJtempList.AddRange(listOfSplitedNightShift);    // Add All Splited Entry To Regular Entry
                        jtempdata = reguarJtempList;     // Assign list to Reguar Entrys + All Splited Entry
                    }
                }

                var clockempdata = (from jt in db.JobTicketEmployeeHoursMapping
                                    join ec in db.EmployeeClockInClockOut on jt.ClockInClockOutId equals ec.Id
                                    join a in db.EmployeeClockInClockOut on ec.Id equals a.ParentId into aa
                                    from clk in aa.DefaultIfEmpty()
                                    where jt.EmployeeId == empId
                                    //&& jt.PayScheduleDetailId == PayScheduleDetailId
                                    && (timeSheetDate != DateTime.MinValue ? (ec.JobDate.Date == timeSheetDate.Date || ec.JobDate.Date == timeSheetDate.AddDays(-1).Date) : ec.JobDate.Date >= psdDate.PayStartDate.Date && ec.JobDate.Date <= psdDate.PayEndDate.Date)
                                    && jt.ClockInClockOutId > 0 && ec.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ec.Status == (int)StatusEnum.Active
                                    select new EmployeeTimeSheetDetailViewModel
                                    {
                                        Date = ec.JobDate,
                                        TimeType = "Time Clock",
                                        StartTime = DateTime.Today.Add(ec.StartTime).ToString("hh:mm tt"),
                                        EndTime = DateTime.Today.Add(ec.EndTime).ToString("hh:mm tt"),
                                        //TotalHours = (ec.EndTime - ec.StartTime) - (ec.BreakEndTime.Value - ec.BreakStartTime.Value),
                                        Hours = jt.Hours,
                                        TotalHours = jt.IsOverTime == false ? jt.Hours : 0,
                                        Description = ec.Description,
                                        TotalOTHours = jt.IsOverTime == true ? jt.Hours : 0,
                                        PerDiemRate = 0,
                                        JTicketID = "",
                                        JTicketNo = "",
                                        ClockInClockOutId = ec.Id,
                                        ParentId = ec.ParentId,
                                        ChildId = clk.Id,
                                        Miles = 0,
                                        RatePerMile = 0

                                    }).ToList();

                var timeoffdata = (from tor in db.TimeOffRequest
                                   join trd in db.TimeOffRequestDetail on tor.Id equals trd.TimeOffRequestId
                                   where tor.EmployeeId == empId && tor.ApprovedStatus == (int)ApprovedStatusEnum.Approved && tor.Status == (int)StatusEnum.Active
                                   && (tor.ReasonId == (int)PayrollEnums.PayType.PTOPay || tor.ReasonId == (int)PayrollEnums.PayType.SickLeavePay || tor.ReasonId == (int)PayrollEnums.PayType.VacationPay)
                                   //&& trd.TimeOfDay.Date >= psdDate.PayStartDate.Date && trd.TimeOfDay.Date <= psdDate.PayEndDate.Date
                                   && (timeSheetDate != DateTime.MinValue ? trd.TimeOfDay.Date == timeSheetDate.Date : trd.TimeOfDay.Date >= psdDate.PayStartDate.Date && trd.TimeOfDay.Date <= psdDate.PayEndDate.Date)
                                   select new EmployeeTimeSheetDetailViewModel
                                   {
                                       Date = trd.TimeOfDay,
                                       TimeType = (CommonMethods.GetEnumDescription<TimeOffReason>(tor.ReasonId)).Replace("(Paid)", "").Replace("(Unpaid)", "").Trim(),
                                       StartTime = DateTime.Today.Add(trd.StartTime).ToString("hh:mm tt"),
                                       EndTime = DateTime.Today.Add(trd.EndTime).ToString("hh:mm tt"),
                                       Hours = Convert.ToDecimal((trd.EndTime - trd.StartTime).TotalHours),
                                       TotalHours = Convert.ToDecimal((trd.EndTime - trd.StartTime).TotalHours),
                                       Description = tor.RejectReason,
                                       TotalOTHours = 0,
                                       PerDiemRate = 0,
                                       JTicketID = "",
                                       JTicketNo = "",
                                       Miles = 0,
                                       RatePerMile = 0

                                   }).ToList();

                var perdiem = (from jted in db.JobTicketEmployeeDetail
                               join pdr in db.PerDiemRequest on jted.PerDiemRequestId equals pdr.Id
                               join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                               where pdr.EmployeeId == empId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                                //&& jt.JobDate.Date >= psdDate.PayStartDate.Date && jt.JobDate.Date <= psdDate.PayEndDate.Date
                                && (timeSheetDate != DateTime.MinValue ? jt.JobDate.Date == timeSheetDate.Date : jt.JobDate.Date >= psdDate.PayStartDate.Date && jt.JobDate.Date <= psdDate.PayEndDate.Date)
                               select new EmployeeTimeSheetDetailViewModel
                               {
                                   Date = jt.JobDate,
                                   TimeType = "Per Diem",
                                   StartTime = "",
                                   EndTime = "",
                                   Hours = 0,
                                   TotalHours = 0,
                                   Description = pdr.RejectReason,
                                   TotalOTHours = 0,
                                   PerDiemRate = jted.Amount,
                                   JTicketID = "",
                                   JTicketNo = "",
                                   Miles = 0,
                                   RatePerMile = 0

                               }).ToList();


                var milaege = (from jted in db.JobTicketEmployeeDetail
                               join pdr in db.MileageRequest on jted.MileageRequestId equals pdr.Id
                               join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                               where pdr.EmployeeId == empId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                               //&& jt.JobDate.Date >= psdDate.PayStartDate.Date && jt.JobDate.Date <= psdDate.PayEndDate.Date
                               && (timeSheetDate != DateTime.MinValue ? jt.JobDate.Date == timeSheetDate.Date : jt.JobDate.Date >= psdDate.PayStartDate.Date && jt.JobDate.Date <= psdDate.PayEndDate.Date)
                               select new EmployeeTimeSheetDetailViewModel
                               {
                                   Date = jt.JobDate,
                                   TimeType = "Mileage",
                                   StartTime = "",
                                   EndTime = "",
                                   Hours = 0,
                                   TotalHours = 0,
                                   Description = pdr.RejectReason,
                                   TotalOTHours = 0,
                                   PerDiemRate = 0,
                                   JTicketID = "",
                                   JTicketNo = "",
                                   Miles = jted.Hours,
                                   RatePerMile = pdr.RatePerMile
                               }).ToList();

                var result = empjt.Concat(jtempdata).Concat(clockempdata).Concat(timeoffdata).Concat(perdiem).Concat(milaege).OrderByDescending(x => x.Date).ToList();

                if (timeSheetDate != DateTime.MinValue)
                {
                    result = result.Where(p => p.Date.Date == timeSheetDate.Date).ToList();
                }

                if (psdDate.PayFreqType == (int)PayFrequencyType.Weekly) // Weekly
                {
                    emptimesheet.WeekOne = result;
                }
                else if (psdDate.PayFreqType == (int)PayFrequencyType.BiWeekly) // Bi-Weekly
                {
                    if (timeSheetDate != DateTime.MinValue)
                    {
                        emptimesheet.WeekOne = result != null && result.Count > 0 ? result : new List<EmployeeTimeSheetDetailViewModel>();
                    }
                    else
                    {
                        var WeekOneEndDate = psdDate.PayStartDate.Date.AddDays(7);

                        emptimesheet.WeekOne = result.Where(x => x.Date.Date >= psdDate.PayStartDate.Date && x.Date.Date < WeekOneEndDate.Date).ToList();

                        emptimesheet.WeekTwo = result.Where(x => x.Date.Date >= WeekOneEndDate.Date && x.Date.Date <= psdDate.PayEndDate.Date).ToList();
                    }
                }

                emptimesheet.PayFreqType = psdDate.PayFreqType;
                emptimesheet.ScheduleDate = psdDate.PayStartDate.ToString("MMMM dd yyyy") + " - " + psdDate.PayEndDate.ToString("MMMM dd yyyy");

                response.Data = emptimesheet;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeSheetReportRepo EmployeeTimeSheetDetail - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllTimeSheetWithPay(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                TimeSheetDetailViewModelData timeSheetDetailViewModelData = new TimeSheetDetailViewModelData();

                var psdate = db.PayScheduleDetail.Where(x => x.Id == searchRequest.PayScheduleDetailId).FirstOrDefault();

                List<Guid> psAssignedUserList = (from usr in db.Employee
                                                 join ps in db.EmployeePayrollSetting on usr.ID equals ps.EmployeeId
                                                 //join a in db.UserRoleMapping on usr.ID equals a.UserId into aa
                                                 //from ua in aa.DefaultIfEmpty()
                                                 //join r in db.Role on ua.RoleId equals r.RoleId
                                                 //where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                                 where usr.Status == (int)StatusEnum.Active
                                                 && ps.PayScheduleId == psdate.PayScheduleId
                                                 select usr.ID).ToList();

                #region JT EMP Details UOM hourl/daily & billtype : (bid /chhageorder) without

                IQueryable<TimeSheetDetailViewModel> JTEmptimeSheetDetailViewModels;

                var jtemp = (from jted in db.JobTicketEmployeeDetail
                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                             && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date || jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                             && psAssignedUserList.Contains(jted.EmployeeId)
                             group new { jted } by new
                             {
                                 jted.EmployeeId
                             } into grp
                             select new
                             {
                                 EmployeeId = grp.Key.EmployeeId
                             }).ToList();


                if (searchRequest.UserType == 2) //supervisor
                {
                    var supervisordata = (from r in jtemp
                                          join us in db.Employee on r.EmployeeId equals us.ID
                                          join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                          where et.IsSupervisor == true
                                          select r
                                   );

                    JTEmptimeSheetDetailViewModels = (from jtehm in supervisordata
                                                      join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                      join usp in db.UserPayrollSetting on us.ID equals usp.UserId
                                                      let RBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                             && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           select jted.Hours).Sum()
                                                      let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                && uom.UnitOfMeasureName == "Daily"
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime > jted.Starttime
                                                                             select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let noon12AMHour = 24.00
                                                      let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                                  join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                  join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                  join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                  where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                     && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                     && searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false
                                                                                     && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                     && jted.Starttime != null && jted.Endtime != null
                                                                                     && jted.Endtime < jted.Starttime
                                                                                  select jt.JobTicketId).Any()
                                                      let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                                                                  (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                      && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                      && jt.JobDate.Date == searchRequest.TimeSheetDate.Date.AddDays(-1).Date
                                                                                                                      && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                      && jted.Starttime != null && jted.Endtime != null
                                                                                                                      && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                    : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?
                                                                                                                    (from jted in db.JobTicketEmployeeDetail
                                                                                                                     join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                     join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                     join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                     where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                        && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                        && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                                                                        && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                        && jted.Starttime != null && jted.Endtime != null
                                                                                                                        && jted.Endtime < jted.Starttime
                                                                                                                     select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                : (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                    && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                    && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                    && jted.Starttime != null && jted.Endtime != null
                                                                                    && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                      let OTBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                            join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                            join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                            join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                            where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                             && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            select jted.Hours).Sum()
                                                      let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                 && uom.UnitOfMeasureName == "Daily"
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime > jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                                join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                   && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                   && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                   && jted.Starttime != null && jted.Endtime != null
                                                                                   && jted.Endtime < jted.Starttime
                                                                                select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                      select new TimeSheetDetailViewModel()
                                                      {
                                                          EmployeeId = jtehm.EmployeeId,
                                                          EmployeeName = us.FirstName + " " + us.LastName,
                                                          EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                          RegularBilliableHours = RBHours,
                                                          RegularUnBilliableHours = 0,
                                                          RegularRate = usp.RegularPayType == 1 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0,
                                                          OvertimeBilliableHours = OTBHours,
                                                          OvertimeUnBilliableHours = 0,
                                                          OvertimeRate = (decimal)usp.SupplementalWagesPayRate,
                                                          PTOHours = 0,
                                                          PerDiemTotal = 0,
                                                          MileageTotal = 0
                                                      }).ToList().AsQueryable();
                }
                else if (searchRequest.UserType == 1) //emp
                {
                    var empdata = (from rs in jtemp
                                   join us in db.Employee on rs.EmployeeId equals us.ID
                                   //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                   //join r in db.Role on ur.RoleId equals r.RoleId
                                   //where r.Status == (int)StatusEnum.Active
                                   where us.Status == (int)StatusEnum.Active
                                       //&& r.RoleName == "Employee"
                                   select rs
                                   );

                    JTEmptimeSheetDetailViewModels = (from jtehm in empdata
                                                      join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                      join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId
                                                      let RBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           select jted.Hours).Sum()
                                                      let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                && uom.UnitOfMeasureName == "Daily"
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime > jted.Starttime
                                                                             select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let noon12AMHour = 24.00
                                                      let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                                  join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                  join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                  join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                  where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                     && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                     && searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false
                                                                                     && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                     && jted.Starttime != null && jted.Endtime != null
                                                                                     && jted.Endtime < jted.Starttime
                                                                                  select jt.JobTicketId).Any()
                                                      let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                                                                  (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                      && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                      && jt.JobDate.Date == searchRequest.TimeSheetDate.Date.AddDays(-1).Date
                                                                                                                      && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                      && jted.Starttime != null && jted.Endtime != null
                                                                                                                      && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                    : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?
                                                                                                                    (from jted in db.JobTicketEmployeeDetail
                                                                                                                     join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                     join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                     join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                     where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                        && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                        && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                                                                        && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                        && jted.Starttime != null && jted.Endtime != null
                                                                                                                        && jted.Endtime < jted.Starttime
                                                                                                                     select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                : (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                    && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                    && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                    && jted.Starttime != null && jted.Endtime != null
                                                                                    && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                      let OTBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                            join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                            join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                            join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                            where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                             && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            select jted.Hours).Sum()
                                                      let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                 && uom.UnitOfMeasureName == "Daily"
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime > jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                                join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                   && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                   && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                   && jted.Starttime != null && jted.Endtime != null
                                                                                   && jted.Endtime < jted.Starttime
                                                                                select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                      select new TimeSheetDetailViewModel()
                                                      {
                                                          EmployeeId = jtehm.EmployeeId,
                                                          EmployeeName = us.FirstName + " " + us.LastName,
                                                          EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                          RegularBilliableHours = RBHours,
                                                          RegularUnBilliableHours = 0,
                                                          //RegularRate = usp.RegularPayType == 1 ? (decimal)usp.SalaryPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0,
                                                          RegularRate = usp.RegularPayType == 1 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0,
                                                          OvertimeBilliableHours = OTBHours,
                                                          OvertimeUnBilliableHours = 0,
                                                          OvertimeRate = (decimal)usp.SupplementalWagesPayRate,
                                                          PTOHours = 0,
                                                          PerDiemTotal = 0,
                                                          MileageTotal = 0

                                                      }).ToList().AsQueryable();
                }
                else // ALL
                {

                    JTEmptimeSheetDetailViewModels = (from jtehm in jtemp
                                                      join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                      join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId
                                                      let RBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           select jted.Hours).Sum()
                                                      let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                && uom.UnitOfMeasureName == "Daily"
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime > jted.Starttime
                                                                             select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let noon12AMHour = 24.00
                                                      let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                                  join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                  join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                  join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                  where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                     && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                     && searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false
                                                                                     && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                     && jted.Starttime != null && jted.Endtime != null
                                                                                     && jted.Endtime < jted.Starttime
                                                                                  select jt.JobTicketId).Any()
                                                      let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                                                                  (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                      && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                      && jt.JobDate.Date == searchRequest.TimeSheetDate.Date.AddDays(-1).Date
                                                                                                                      && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                      && jted.Starttime != null && jted.Endtime != null
                                                                                                                      && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                    : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?
                                                                                                                    (from jted in db.JobTicketEmployeeDetail
                                                                                                                     join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                     join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                     join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                     where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                                                        && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                                                        && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                                                                        && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                                                        && jted.Starttime != null && jted.Endtime != null
                                                                                                                        && jted.Endtime < jted.Starttime
                                                                                                                     select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum()
                                                                                                                : (from jted in db.JobTicketEmployeeDetail
                                                                                                                   join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                                                   join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                                                   join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                                                   where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                    && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                    && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                    && jted.Starttime != null && jted.Endtime != null
                                                                                    && jted.Endtime < jted.Starttime
                                                                                                                   select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                                                    ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                      let OTBHoursHourly = (from jted in db.JobTicketEmployeeDetail
                                                                            join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                            join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                            join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                            where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                              && (uom.UnitOfMeasureName == "Hourly")
                                                                             && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                             && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            select jted.Hours).Sum()
                                                      let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                 && uom.UnitOfMeasureName == "Daily"
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime > jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                             ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                                join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                                join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                                join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                                where ftbt.BillingTypeName != "Bid" && ftbt.BillingTypeName != "ChangeOrder"
                                                                                   && (uom.UnitOfMeasureName == "Daily" || uom.UnitOfMeasureName == "Hourly")
                                                                                   && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                   && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                                   && jted.Starttime != null && jted.Endtime != null
                                                                                   && jted.Endtime < jted.Starttime
                                                                                select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                                ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                      let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                      select new TimeSheetDetailViewModel()
                                                      {
                                                          EmployeeId = jtehm.EmployeeId,
                                                          EmployeeName = us.FirstName + " " + us.LastName,
                                                          EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                          RegularBilliableHours = RBHours,
                                                          RegularUnBilliableHours = 0,
                                                          RegularRate = usp.RegularPayType == 1 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0,
                                                          OvertimeBilliableHours = OTBHours,
                                                          OvertimeUnBilliableHours = 0,
                                                          OvertimeRate = (decimal)usp.SupplementalWagesPayRate,
                                                          PTOHours = 0,
                                                          PerDiemTotal = 0,
                                                          MileageTotal = 0

                                                      }).ToList().AsQueryable();

                }


                #endregion

                #region JT or Clock Emp
                // JT Emp clock in  Start
                //var tmpjt = db.JobTicketEmployeeHoursMapping.Where(x => psAssignedUserList.Contains(x.EmployeeId) && x.PayScheduleDetailId == searchRequest.PayScheduleDetailId && (searchRequest.TimeSheetDate != DateTime.MinValue ? x.CreatedDate.Date == searchRequest.TimeSheetDate.Date : true)).GroupBy(x => new { x.PayScheduleDetailId, x.EmployeeId });
                var tmpjt = db.JobTicketEmployeeHoursMapping.Where(x => psAssignedUserList.Contains(x.EmployeeId) && (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date || x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)).ToList().GroupBy(x => new { x.EmployeeId });
                //var tmpjt = db.JobTicketEmployeeHoursMapping.Where(x => psAssignedUserList.Contains(x.EmployeeId) && x.PayScheduleDetailId == searchRequest.PayScheduleDetailId && (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)).GroupBy(x => new { x.EmployeeId });

                var resultjt = tmpjt.Select(y => new
                {
                    //PayScheduleDetailId = y.Key.PayScheduleDetailId,
                    EmployeeId = y.Key.EmployeeId,
                    Quantity = y.Sum(x => x.Hours),

                });


                if (searchRequest.TimeSheetDate != DateTime.MinValue)
                {
                    var tmpDailyUomNightShiftEntry = (from jted in db.JobTicketEmployeeDetail
                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                      join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                      join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                      where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                         && uom.UnitOfMeasureName == "Daily"
                                                         && (jt.JobDate.Date == searchRequest.TimeSheetDate.Date || jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date)
                                                         && psAssignedUserList.Contains(jted.EmployeeId) && jted.IsOverTime == false
                                                         && jted.Starttime != null && jted.Endtime != null
                                                         && jted.Endtime < jted.Starttime
                                                      select jted
                                                           ).Distinct().ToList().GroupBy(p => p);
                    var resultDailyUomNightShift = tmpDailyUomNightShiftEntry.Select(y => new
                    {
                        EmployeeId = y.Key.EmployeeId,
                        Quantity = y.Sum(x => x.Hours)
                    });

                    resultjt = resultjt.Concat(resultDailyUomNightShift);
                }

                IQueryable<TimeSheetDetailViewModel> timeSheetDetailViewModels;

                if (searchRequest.UserType == 2) //supervisor
                {
                    var supervisordata = (from r in resultjt
                                          join us in db.Employee on r.EmployeeId equals us.ID
                                          join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                          where et.IsSupervisor == true
                                          select r
                                   );

                    timeSheetDetailViewModels = (from jtehm in supervisordata
                                                 join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                 join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId
                                                 let RBHoursHourly = (from jted in db.JobTicketEmployeeHoursMapping
                                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                      where //jted.PayScheduleDetailId == jtehm.PayScheduleDetailId &&
                                                                       jted.JobTicketEmployeeDetailId > 0
                                                                      && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                      && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                      select jted.Hours).Sum()
                                                 let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                        join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                        join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                        join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                        where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                           && uom.UnitOfMeasureName == "Daily"
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                           && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           && jted.Starttime != null && jted.Endtime != null
                                                                           && jted.Endtime > jted.Starttime
                                                                        select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let noon12AMHour = 24.00
                                                 let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                && (uom.UnitOfMeasureName == "Daily")
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime < jted.Starttime
                                                                             select jt.JobTicketId).Any()
                                                 let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                        : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?

                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                           : (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                 && (uom.UnitOfMeasureName == "Daily")
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime < jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                 let RUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && cico.Status == (int)StatusEnum.Active &&
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date) &&
                                                                //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId && 
                                                                jte.ClockInClockOutId > 0 && jte.IsOverTime == false && jte.EmployeeId == jtehm.EmployeeId
                                                                select jte.Hours).Sum()
                                                 let OTBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x =>// x.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                                                    (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                                     && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && uom.UnitOfMeasureName == "Daily"
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime > jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                              && (uom.UnitOfMeasureName == "Daily")
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                              && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                              && jted.Starttime != null && jted.Endtime != null
                                                                              && jted.Endtime < jted.Starttime
                                                                           select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                 let OTUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                 join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                 where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jte.IsOverTime == true && cico.Status == (int)StatusEnum.Active &&
                                                                  //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId &&
                                                                  jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId &&
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                 select jte.Hours).Sum()

                                                 select new TimeSheetDetailViewModel()
                                                 {
                                                     EmployeeId = jtehm.EmployeeId,
                                                     EmployeeName = us.FirstName + " " + us.LastName,
                                                     EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                     RegularBilliableHours = RBHours,
                                                     RegularUnBilliableHours = RUHours,
                                                     ////TotalRegularHours = RBHours + RUHours,
                                                     RegularRate = usp.RegularPayType == 1 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0,
                                                     ////RegularPay = (RBHours + RUHours) * (usp.RegularPayType == 1 ? (decimal)usp.SalaryPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0),
                                                     OvertimeBilliableHours = OTBHours,
                                                     OvertimeUnBilliableHours = OTUHours,
                                                     ////TotalOvertimeHours = OTBHours + OTUHours,
                                                     OvertimeRate = (decimal)usp.SupplementalWagesPayRate,
                                                     ////OvertimePay = (OTBHours + OTUHours) * (decimal)usp.SupplementalWagesPayRate,
                                                     PTOHours = 0,
                                                     PerDiemTotal = 0,
                                                     MileageTotal = 0

                                                     ////TotalHours = RBHours + RUHours + OTBHours + OTUHours,
                                                     ////TotalPay = ((RBHours + RUHours) * (usp.RegularPayType == 1 ? (decimal)usp.SalaryPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0)) + ((OTBHours + OTUHours) * usp.OTRate)
                                                 }).ToList().AsQueryable();
                }
                else if (searchRequest.UserType == 1) //emp
                {
                    var empdata = (from rs in resultjt
                                   join us in db.Employee on rs.EmployeeId equals us.ID
                                   //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                   //join r in db.Role on ur.RoleId equals r.RoleId
                                   //where r.Status == (int)StatusEnum.Active
                                   where us.Status == (int)StatusEnum.Active
                                       //&& r.RoleName == "Employee"
                                   select rs
                                   );

                    timeSheetDetailViewModels = (from jtehm in empdata
                                                 join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                 join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId
                                                 //let RBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == false).Sum(r => r.Hours)
                                                 let RBHoursHourly = (from jted in db.JobTicketEmployeeHoursMapping
                                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                      where //jted.PayScheduleDetailId == jtehm.PayScheduleDetailId &&
                                                                      jted.JobTicketEmployeeDetailId > 0
                                                                       //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date :true)
                                                                       //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                       && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                       && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                      select jted.Hours).Sum()
                                                 let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                        join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                        join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                        join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                        where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                           && uom.UnitOfMeasureName == "Daily"
                                                                           //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                                           //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                           && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           && jted.Starttime != null && jted.Endtime != null
                                                                           && jted.Endtime > jted.Starttime
                                                                        select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let noon12AMHour = 24.00
                                                 let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                && (uom.UnitOfMeasureName == "Daily")
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime < jted.Starttime
                                                                             select jt.JobTicketId).Any()
                                                 let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                        : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?

                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                           : (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                 && (uom.UnitOfMeasureName == "Daily")
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime < jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                 let RUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && cico.Status == (int)StatusEnum.Active &&
                                                                //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId &&
                                                                jte.ClockInClockOutId > 0 && jte.IsOverTime == false && jte.EmployeeId == jtehm.EmployeeId &&
                                                                // cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                select jte.Hours).Sum()
                                                 //let OTBHours = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => /*x.PayScheduleDetailId == jtehm.PayScheduleDetailId */
                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date :
                                                                             x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)
                                                 && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && uom.UnitOfMeasureName == "Daily"
                                                                            //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                                            //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime > jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                              && (uom.UnitOfMeasureName == "Daily")
                                                                              //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                                              //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                              && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                              && jted.Starttime != null && jted.Endtime != null
                                                                              && jted.Endtime < jted.Starttime
                                                                           select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                 let OTUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                 join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                 where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jte.IsOverTime == true && cico.Status == (int)StatusEnum.Active //&&
                                                                                                                                                                                                  //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                  && jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId &&
                                                                 //cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                 select jte.Hours).Sum()

                                                 select new TimeSheetDetailViewModel()
                                                 {
                                                     EmployeeId = jtehm.EmployeeId,
                                                     EmployeeName = us.FirstName + " " + us.LastName,
                                                     EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                     RegularBilliableHours = RBHours,
                                                     RegularUnBilliableHours = RUHours,
                                                     ////TotalRegularHours = RBHours + RUHours,
                                                     RegularRate = usp.RegularPayType == 1 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0,
                                                     ////RegularPay = (RBHours + RUHours) * (usp.RegularPayType == 1 ? (decimal)usp.SalaryPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0),
                                                     OvertimeBilliableHours = OTBHours,
                                                     OvertimeUnBilliableHours = OTUHours,
                                                     ////TotalOvertimeHours = OTBHours + OTUHours,
                                                     OvertimeRate = (decimal)usp.SupplementalWagesPayRate,
                                                     ////OvertimePay = (OTBHours + OTUHours) * (decimal)usp.SupplementalWagesPayRate,
                                                     PTOHours = 0,
                                                     PerDiemTotal = 0,
                                                     MileageTotal = 0

                                                     ////TotalHours = RBHours + RUHours + OTBHours + OTUHours,
                                                     ////TotalPay = ((RBHours + RUHours) * (usp.RegularPayType == 1 ? (decimal)usp.SalaryPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0)) + ((OTBHours + OTUHours) * usp.OTRate)
                                                 }).ToList().AsQueryable();
                }
                else // ALL
                {
                    timeSheetDetailViewModels = (from jtehm in resultjt
                                                 join us in db.Employee on jtehm.EmployeeId equals us.ID
                                                 join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId
                                                 //let RBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == false).Sum(r => r.Hours)
                                                 let RBHoursHourly = (from jted in db.JobTicketEmployeeHoursMapping
                                                                      join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                      where //jted.PayScheduleDetailId == jtehm.PayScheduleDetailId &&
                                                                         jted.JobTicketEmployeeDetailId > 0
                                                                       //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                                       //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                       && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                       && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                      select jted.Hours).Sum()
                                                 let RBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                        join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                        join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                        join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                        where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                           && uom.UnitOfMeasureName == "Daily"
                                                                           //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                                           //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                           && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                           && jted.Starttime != null && jted.Endtime != null
                                                                           && jted.Endtime > jted.Starttime
                                                                        select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let noon12AMHour = 24.00
                                                 let IsEntryInPreviousDay = (from jted in db.JobTicketEmployeeDetail
                                                                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                             join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                             join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                             where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                && (uom.UnitOfMeasureName == "Daily")
                                                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date : false)
                                                                                && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                && jted.Starttime != null && jted.Endtime != null
                                                                                && jted.Endtime < jted.Starttime
                                                                             select jt.JobTicketId).Any()
                                                 let RBHoursNightShift = searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == true ?
                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.AddDays(-1).Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - CommonMethods.StartOfDay(jt.JobDate)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                        : searchRequest.TimeSheetDate != DateTime.MinValue && IsEntryInPreviousDay == false ?

                                                                        (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && (uom.UnitOfMeasureName == "Daily")
                                                                            && jt.JobDate.Date == searchRequest.TimeSheetDate.Date
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime < jted.Starttime
                                                                         select Convert.ToDecimal(noon12AMHour - (jted.Starttime.Value).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List

                                                                           : (from jted in db.JobTicketEmployeeDetail
                                                                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                              join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                              join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                              where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                                 && (uom.UnitOfMeasureName == "Daily")
                                                                                 && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                                 && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == false
                                                                                 && jted.Starttime != null && jted.Endtime != null
                                                                                 && jted.Endtime < jted.Starttime
                                                                              select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let RBHours = RBHoursHourly + RBHoursRegDaily + RBHoursNightShift
                                                 let RUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && cico.Status == (int)StatusEnum.Active &&
                                                                //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId &&
                                                                jte.ClockInClockOutId > 0 && jte.IsOverTime == false && jte.EmployeeId == jtehm.EmployeeId &&
                                                                 //cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                select jte.Hours).Sum()
                                                 //let OTBHours = db.JobTicketEmployeeHoursMapping.Where(x => x.PayScheduleDetailId == jtehm.PayScheduleDetailId && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursHourly = db.JobTicketEmployeeHoursMapping.Where(x => // x.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                                        (searchRequest.TimeSheetDate != DateTime.MinValue ? x.ModuleCreateDate.Date == searchRequest.TimeSheetDate.Date : x.ModuleCreateDate.Date >= psdate.PayScheduleStartDate.Date && x.ModuleCreateDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                                        && x.JobTicketEmployeeDetailId > 0 && x.EmployeeId == jtehm.EmployeeId && x.IsOverTime == true).Sum(r => r.Hours)
                                                 let OTBHoursRegDaily = (from jted in db.JobTicketEmployeeDetail
                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                         join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                         join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                         where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                            && uom.UnitOfMeasureName == "Daily"
                                                                            //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                                            //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                            && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                            && jted.Starttime != null && jted.Endtime != null
                                                                            && jted.Endtime > jted.Starttime
                                                                         select Convert.ToDecimal((jt.JobDate.Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                            ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHoursNightShift = (from jted in db.JobTicketEmployeeDetail
                                                                           join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                           join ftbt in db.FieldTicketBillingType on jt.BillingTypeId equals ftbt.BillingTypeId
                                                                           join uom in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uom.Id
                                                                           where (ftbt.BillingTypeName == "Bid" || ftbt.BillingTypeName == "ChangeOrder")
                                                                              && (uom.UnitOfMeasureName == "Daily")
                                                                              //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                                              //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date
                                                                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.AddDays(1).Date <= psdate.PayScheduleEndDate.Date)
                                                                              && jted.EmployeeId == jtehm.EmployeeId && jted.IsOverTime == true
                                                                              && jted.Starttime != null && jted.Endtime != null
                                                                              && jted.Endtime < jted.Starttime
                                                                           select Convert.ToDecimal((jt.JobDate.AddDays(1).Add(jted.Endtime.Value) - jt.JobDate.Add(jted.Starttime.Value)).TotalHours)
                                                                           ).ToList().AsQueryable().Sum() //Don't Remove To List
                                                 let OTBHours = OTBHoursHourly + OTBHoursRegDaily + OTBHoursNightShift
                                                 let OTUHours = (from jte in db.JobTicketEmployeeHoursMapping
                                                                 join cico in db.EmployeeClockInClockOut on jte.ClockInClockOutId equals cico.Id
                                                                 where cico.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jte.IsOverTime == true && cico.Status == (int)StatusEnum.Active //&&
                                                                                                                                                                                                  //jte.PayScheduleDetailId == jtehm.PayScheduleDetailId 
                                                                  && jte.ClockInClockOutId > 0 && jte.EmployeeId == jtehm.EmployeeId &&
                                                                 //cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                 (searchRequest.TimeSheetDate != DateTime.MinValue ? cico.JobDate.Date == searchRequest.TimeSheetDate.Date : cico.JobDate.Date >= psdate.PayScheduleStartDate.Date && cico.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                 select jte.Hours).Sum()

                                                 select new TimeSheetDetailViewModel()
                                                 {
                                                     EmployeeId = jtehm.EmployeeId,
                                                     EmployeeName = us.FirstName + " " + us.LastName,
                                                     EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                     RegularBilliableHours = RBHours,
                                                     RegularUnBilliableHours = RUHours,
                                                     ////TotalRegularHours = RBHours + RUHours,
                                                     RegularRate = usp.RegularPayType == 1 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0,
                                                     ////RegularPay = (RBHours + RUHours) * (usp.RegularPayType == 1 ? (decimal)usp.SalaryPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0),
                                                     OvertimeBilliableHours = OTBHours,
                                                     OvertimeUnBilliableHours = OTUHours,
                                                     ////TotalOvertimeHours = OTBHours + OTUHours,
                                                     OvertimeRate = (decimal)usp.SupplementalWagesPayRate,
                                                     ////OvertimePay = (OTBHours + OTUHours) * (decimal)usp.SupplementalWagesPayRate,
                                                     ////TotalHours = RBHours + RUHours + OTBHours + OTUHours,
                                                     ////TotalPay = ((RBHours + RUHours) * (usp.RegularPayType == 1 ? (decimal)usp.SalaryPayRate : usp.RegularPayType == 2 ? (decimal)usp.HourlyPayRate : usp.RegularPayType == 3 ? (decimal)usp.DayRatePayRate : usp.RegularPayType == 4 ? (decimal)usp.HourlyContractPayRate : 0)) + ((OTBHours + OTUHours) * usp.OTRate)
                                                     PTOHours = 0,
                                                     PerDiemTotal = 0,
                                                     MileageTotal = 0
                                                 }).ToList().AsQueryable();
                }

                // JT Emp clock in  Start
                #endregion

                #region PTO
                // PTO Start

                IQueryable<TimeSheetDetailViewModel> PTOtimeSheetDetailViewModels;

                var tmppto = db.TimeOffRequest.Where(x => x.ApprovedStatus == (int)ApprovedStatusEnum.Approved && x.Status == (int)StatusEnum.Active
                                                //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? x.CreatedDate.Date == searchRequest.TimeSheetDate.Date : true)
                                                //&& x.CreatedDate.Date >= psdate.PayScheduleStartDate.Date && x.CreatedDate.Date <= psdate.PayScheduleEndDate.Date
                                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? x.CreatedDate.Date == searchRequest.TimeSheetDate.Date : x.CreatedDate.Date >= psdate.PayScheduleStartDate.Date && x.CreatedDate.Date <= psdate.PayScheduleEndDate.Date)
                                                && psAssignedUserList.Contains(x.EmployeeId)
                                                ).GroupBy(x => new { x.EmployeeId });

                var resultpto = tmppto.Select(y => new
                {
                    EmployeeId = y.Key.EmployeeId,
                    TotalHours = y.Sum(x => x.TotalHours),

                });

                if (searchRequest.UserType == 2)  //supervisor
                {
                    var PTOsup = (from r in resultpto
                                  join us in db.Employee on r.EmployeeId equals us.ID
                                  join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                  where et.IsSupervisor == true
                                  select r
                                  );

                    PTOtimeSheetDetailViewModels = (from pdr in PTOsup
                                                    join us in db.Employee on pdr.EmployeeId equals us.ID
                                                    join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                    let PTOHours = (from tor in db.TimeOffRequest
                                                                    join trd in db.TimeOffRequestDetail on tor.Id equals trd.TimeOffRequestId
                                                                    where tor.EmployeeId == tor.EmployeeId && tor.ApprovedStatus == (int)ApprovedStatusEnum.Approved && tor.Status == (int)StatusEnum.Active
                                                                    && (tor.ReasonId == (int)PayrollEnums.PayType.PTOPay || tor.ReasonId == (int)PayrollEnums.PayType.SickLeavePay || tor.ReasonId == (int)PayrollEnums.PayType.VacationPay)
                                                                    //&& trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date
                                                                     && (searchRequest.TimeSheetDate != DateTime.MinValue ? trd.TimeOfDay.Date == searchRequest.TimeSheetDate.Date : trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date)
                                                                    select tor.TotalHours).Sum()

                                                    select new TimeSheetDetailViewModel()
                                                    {
                                                        EmployeeId = pdr.EmployeeId,
                                                        EmployeeName = us.FirstName + " " + us.LastName,
                                                        EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                        RegularBilliableHours = 0,
                                                        RegularUnBilliableHours = 0,
                                                        RegularRate = 0,
                                                        OvertimeBilliableHours = 0,
                                                        OvertimeUnBilliableHours = 0,
                                                        OvertimeRate = 0,
                                                        PTOHours = PTOHours,
                                                        PerDiemTotal = 0,
                                                        MileageTotal = 0

                                                    });
                }
                else if (searchRequest.UserType == 1) // Employee
                {
                    var PTOemp = (from rs in resultpto
                                  join us in db.Employee on rs.EmployeeId equals us.ID
                                  //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                  //join r in db.Role on ur.RoleId equals r.RoleId
                                  //where r.Status == (int)StatusEnum.Active
                                  where us.Status == (int)StatusEnum.Active
                                      //&& r.RoleName == "Employee"
                                  select rs
                                  );

                    PTOtimeSheetDetailViewModels = (from pdr in PTOemp
                                                    join us in db.Employee on pdr.EmployeeId equals us.ID
                                                    join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                    let PTOHours = (from tor in db.TimeOffRequest
                                                                    join trd in db.TimeOffRequestDetail on tor.Id equals trd.TimeOffRequestId
                                                                    where tor.EmployeeId == tor.EmployeeId && tor.ApprovedStatus == (int)ApprovedStatusEnum.Approved && tor.Status == (int)StatusEnum.Active
                                                                    && (tor.ReasonId == (int)PayrollEnums.PayType.PTOPay || tor.ReasonId == (int)PayrollEnums.PayType.SickLeavePay || tor.ReasonId == (int)PayrollEnums.PayType.VacationPay)
                                                                    //&& trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date
                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? trd.TimeOfDay.Date == searchRequest.TimeSheetDate.Date : trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date)
                                                                    select tor.TotalHours).Sum()

                                                    select new TimeSheetDetailViewModel()
                                                    {
                                                        EmployeeId = pdr.EmployeeId,
                                                        EmployeeName = us.FirstName + " " + us.LastName,
                                                        EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                        RegularBilliableHours = 0,
                                                        RegularUnBilliableHours = 0,
                                                        RegularRate = 0,
                                                        OvertimeBilliableHours = 0,
                                                        OvertimeUnBilliableHours = 0,
                                                        OvertimeRate = 0,
                                                        PTOHours = PTOHours,
                                                        PerDiemTotal = 0,
                                                        MileageTotal = 0

                                                    });
                }
                else
                {
                    PTOtimeSheetDetailViewModels = (from pdr in resultpto
                                                    join us in db.Employee on pdr.EmployeeId equals us.ID
                                                    join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                    let PTOHours = (from tor in db.TimeOffRequest
                                                                    join trd in db.TimeOffRequestDetail on tor.Id equals trd.TimeOffRequestId
                                                                    where tor.EmployeeId == tor.EmployeeId && tor.ApprovedStatus == (int)ApprovedStatusEnum.Approved && tor.Status == (int)StatusEnum.Active
                                                                    && (tor.ReasonId == (int)PayrollEnums.PayType.PTOPay || tor.ReasonId == (int)PayrollEnums.PayType.SickLeavePay || tor.ReasonId == (int)PayrollEnums.PayType.VacationPay)
                                                                    //&& trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date
                                                                    && (searchRequest.TimeSheetDate != DateTime.MinValue ? trd.TimeOfDay.Date == searchRequest.TimeSheetDate.Date : trd.TimeOfDay.Date >= psdate.PayScheduleStartDate.Date && trd.TimeOfDay.Date <= psdate.PayScheduleEndDate.Date)
                                                                    select tor.TotalHours).Sum()

                                                    select new TimeSheetDetailViewModel()
                                                    {
                                                        EmployeeId = pdr.EmployeeId,
                                                        EmployeeName = us.FirstName + " " + us.LastName,
                                                        EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                        RegularBilliableHours = 0,
                                                        RegularUnBilliableHours = 0,
                                                        RegularRate = 0,
                                                        OvertimeBilliableHours = 0,
                                                        OvertimeUnBilliableHours = 0,
                                                        OvertimeRate = 0,
                                                        PTOHours = PTOHours,
                                                        PerDiemTotal = 0,
                                                        MileageTotal = 0

                                                    });
                }

                // PTO End 
                #endregion

                #region Per Deim
                // Per diem Start 

                IQueryable<TimeSheetDetailViewModel> PerDiemtimeSheetDetailViewModels;

                var tmppd = (from jted in db.JobTicketEmployeeDetail
                             join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                             join pdr in db.PerDiemRequest on jted.PerDiemRequestId equals pdr.Id
                             where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                             //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                             // && jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                              && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                              && psAssignedUserList.Contains(jted.EmployeeId)
                             group new { jted } by new
                             {
                                 jted.EmployeeId
                             } into grp
                             select new
                             {
                                 EmployeeId = grp.Key.EmployeeId
                             });


                if (searchRequest.UserType == 2)
                {
                    var Perdiemsup = (from r in tmppd
                                      join us in db.Employee on r.EmployeeId equals us.ID
                                      join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                      where et.IsSupervisor == true
                                      select r
                                 );

                    PerDiemtimeSheetDetailViewModels = (from pdr in Perdiemsup
                                                        join us in db.Employee on pdr.EmployeeId equals us.ID
                                                        join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                        let PerDiemAmt = (from jted in db.JobTicketEmployeeDetail
                                                                          join pdr in db.PerDiemRequest on jted.PerDiemRequestId equals pdr.Id
                                                                          join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                          where pdr.EmployeeId == pdr.EmployeeId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                                                                            //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                            && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                          select jted.Amount).Sum()

                                                        select new TimeSheetDetailViewModel()
                                                        {
                                                            EmployeeId = pdr.EmployeeId,
                                                            EmployeeName = us.FirstName + " " + us.LastName,
                                                            EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                            RegularBilliableHours = 0,
                                                            RegularUnBilliableHours = 0,
                                                            RegularRate = 0,
                                                            OvertimeBilliableHours = 0,
                                                            OvertimeUnBilliableHours = 0,
                                                            OvertimeRate = 0,
                                                            PTOHours = 0,
                                                            PerDiemTotal = PerDiemAmt,
                                                            MileageTotal = 0

                                                        });
                }
                else if (searchRequest.UserType == 1)
                {
                    var Perdiememp = (from rs in tmppd
                                      join us in db.Employee on rs.EmployeeId equals us.ID
                                      //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                      //join r in db.Role on ur.RoleId equals r.RoleId
                                      //where r.Status == (int)StatusEnum.Active
                                      where us.Status == (int)StatusEnum.Active
                                          //&& r.RoleName == "Employee"
                                      select rs
                                );

                    PerDiemtimeSheetDetailViewModels = (from pdr in Perdiememp
                                                        join us in db.Employee on pdr.EmployeeId equals us.ID
                                                        join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                        let PerDiemAmt = (from jted in db.JobTicketEmployeeDetail
                                                                          join pdr in db.PerDiemRequest on jted.PerDiemRequestId equals pdr.Id
                                                                          join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                          where pdr.EmployeeId == pdr.EmployeeId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                                                                           //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                          select jted.Amount).Sum()

                                                        select new TimeSheetDetailViewModel()
                                                        {
                                                            EmployeeId = pdr.EmployeeId,
                                                            EmployeeName = us.FirstName + " " + us.LastName,
                                                            EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                            RegularBilliableHours = 0,
                                                            RegularUnBilliableHours = 0,
                                                            RegularRate = 0,
                                                            OvertimeBilliableHours = 0,
                                                            OvertimeUnBilliableHours = 0,
                                                            OvertimeRate = 0,
                                                            PTOHours = 0,
                                                            PerDiemTotal = PerDiemAmt,
                                                            MileageTotal = 0

                                                        });
                }
                else
                {
                    PerDiemtimeSheetDetailViewModels = (from pdr in tmppd
                                                        join us in db.Employee on pdr.EmployeeId equals us.ID
                                                        join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                        let PerDiemAmt = (from jted in db.JobTicketEmployeeDetail
                                                                          join pdr in db.PerDiemRequest on jted.PerDiemRequestId equals pdr.Id
                                                                          join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                          where pdr.EmployeeId == pdr.EmployeeId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                                                                           //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                          select jted.Amount).Sum()

                                                        select new TimeSheetDetailViewModel()
                                                        {
                                                            EmployeeId = pdr.EmployeeId,
                                                            EmployeeName = us.FirstName + " " + us.LastName,
                                                            EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                            RegularBilliableHours = 0,
                                                            RegularUnBilliableHours = 0,
                                                            RegularRate = 0,
                                                            OvertimeBilliableHours = 0,
                                                            OvertimeUnBilliableHours = 0,
                                                            OvertimeRate = 0,
                                                            PTOHours = 0,
                                                            PerDiemTotal = PerDiemAmt,
                                                            MileageTotal = 0

                                                        });

                }


                // Per Diem Endd 
                #endregion

                #region Mileage
                // Mileage Start 

                IQueryable<TimeSheetDetailViewModel> MileagetimeSheetDetailViewModels;

                var tmpmil = (from jted in db.JobTicketEmployeeDetail
                              join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                              join pdr in db.MileageRequest on jted.MileageRequestId equals pdr.Id
                              where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                              //&& (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : true)
                              //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                               && psAssignedUserList.Contains(jted.EmployeeId)
                              group new { jted } by new
                              {
                                  jted.EmployeeId
                              } into grp
                              select new
                              {
                                  EmployeeId = grp.Key.EmployeeId
                              });

                if (searchRequest.UserType == 2)
                {
                    var Mileagesup = (from r in tmpmil
                                      join us in db.Employee on r.EmployeeId equals us.ID
                                      join et in db.EmployeeTitle on us.EmployeeTitleId equals et.EmployeeTitleId
                                      where et.IsSupervisor == true
                                      select r
                                 );

                    MileagetimeSheetDetailViewModels = (from pdr in Mileagesup
                                                        join us in db.Employee on pdr.EmployeeId equals us.ID
                                                        join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId 

                                                        let MileageAmt = (from jted in db.JobTicketEmployeeDetail
                                                                          join pdr in db.MileageRequest on jted.MileageRequestId equals pdr.Id
                                                                          join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                          where pdr.EmployeeId == pdr.EmployeeId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                                                                           //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                          select (jted.Hours * pdr.RatePerMile)).Sum()

                                                        select new TimeSheetDetailViewModel()
                                                        {
                                                            EmployeeId = pdr.EmployeeId,
                                                            EmployeeName = us.FirstName + " " + us.LastName,
                                                            EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                            RegularBilliableHours = 0,
                                                            RegularUnBilliableHours = 0,
                                                            RegularRate = 0,
                                                            OvertimeBilliableHours = 0,
                                                            OvertimeUnBilliableHours = 0,
                                                            OvertimeRate = 0,
                                                            PTOHours = 0,
                                                            PerDiemTotal = 0,
                                                            MileageTotal = MileageAmt

                                                        });
                }
                else if (searchRequest.UserType == 1)
                {
                    var Mileageemp = (from rs in tmpmil
                                      join us in db.Employee on rs.EmployeeId equals us.ID
                                      //join ur in db.UserRoleMapping on us.ID equals ur.UserId
                                      //join r in db.Role on ur.RoleId equals r.RoleId
                                      //where r.Status == (int)StatusEnum.Active
                                      where us.Status == (int)StatusEnum.Active
                                          //&& r.RoleName == "Employee"
                                      select rs
                                );

                    MileagetimeSheetDetailViewModels = (from pdr in Mileageemp
                                                        join us in db.Employee on pdr.EmployeeId equals us.ID
                                                        join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                        let MileageAmt = (from jted in db.JobTicketEmployeeDetail
                                                                          join pdr in db.MileageRequest on jted.MileageRequestId equals pdr.Id
                                                                          join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                          where pdr.EmployeeId == pdr.EmployeeId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                                                                           //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                          select (jted.Hours * pdr.RatePerMile)).Sum()

                                                        select new TimeSheetDetailViewModel()
                                                        {
                                                            EmployeeId = pdr.EmployeeId,
                                                            EmployeeName = us.FirstName + " " + us.LastName,
                                                            EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                            RegularBilliableHours = 0,
                                                            RegularUnBilliableHours = 0,
                                                            RegularRate = 0,
                                                            OvertimeBilliableHours = 0,
                                                            OvertimeUnBilliableHours = 0,
                                                            OvertimeRate = 0,
                                                            PTOHours = 0,
                                                            PerDiemTotal = 0,
                                                            MileageTotal = MileageAmt

                                                        });
                }
                else
                {
                    MileagetimeSheetDetailViewModels = (from pdr in tmpmil
                                                        join us in db.Employee on pdr.EmployeeId equals us.ID
                                                        join usp in db.EmployeePayrollSetting on us.ID equals usp.EmployeeId

                                                        let MileageAmt = (from jted in db.JobTicketEmployeeDetail
                                                                          join pdr in db.MileageRequest on jted.MileageRequestId equals pdr.Id
                                                                          join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                                                                          where pdr.EmployeeId == pdr.EmployeeId && pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pdr.Status == (int)StatusEnum.Active
                                                                           //&& jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date
                                                                           && (searchRequest.TimeSheetDate != DateTime.MinValue ? jt.JobDate.Date == searchRequest.TimeSheetDate.Date : jt.JobDate.Date >= psdate.PayScheduleStartDate.Date && jt.JobDate.Date <= psdate.PayScheduleEndDate.Date)
                                                                          select (jted.Hours * pdr.RatePerMile)).Sum()

                                                        select new TimeSheetDetailViewModel()
                                                        {
                                                            EmployeeId = pdr.EmployeeId,
                                                            EmployeeName = us.FirstName + " " + us.LastName,
                                                            EmployeePayRollType = usp.RegularPayType == 1 ? "Salary" : usp.RegularPayType == 2 ? "Hourly" : usp.RegularPayType == 3 ? "Day Rate" : usp.RegularPayType == 4 ? "HourlyContract" : "",
                                                            RegularBilliableHours = 0,
                                                            RegularUnBilliableHours = 0,
                                                            RegularRate = 0,
                                                            OvertimeBilliableHours = 0,
                                                            OvertimeUnBilliableHours = 0,
                                                            OvertimeRate = 0,
                                                            PTOHours = 0,
                                                            PerDiemTotal = 0,
                                                            MileageTotal = MileageAmt

                                                        });

                }


                // Mileage End 
                #endregion

                timeSheetDetailViewModels = JTEmptimeSheetDetailViewModels.Concat(timeSheetDetailViewModels).Concat(PerDiemtimeSheetDetailViewModels).Concat(PTOtimeSheetDetailViewModels).Concat(MileagetimeSheetDetailViewModels); // OLd Code


                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    timeSheetDetailViewModels = timeSheetDetailViewModels.Where(e => e.EmployeeName.ToLower().Contains(searchTextLower) ||
                                                                                     e.EmployeePayRollType.ToLower().Contains(searchTextLower)
                                                                                    );
                }

                timeSheetDetailViewModels = timeSheetDetailViewModels.ApplyFiltering(searchRequest.request.Filters);
                timeSheetDetailViewModelData.Total = timeSheetDetailViewModels.Count();
                timeSheetDetailViewModels = timeSheetDetailViewModels.ApplySorting(searchRequest.request.Sorts);
                timeSheetDetailViewModels = timeSheetDetailViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                var finallist = timeSheetDetailViewModels.ToList().GroupBy(x => new { x.EmployeeId, x.EmployeeName, x.EmployeePayRollType });

                var TimeSheetDataLst = finallist.Select(y => new TimeSheetDetailViewModel()
                {
                    EmployeeId = y.Key.EmployeeId,
                    EmployeeName = y.Key.EmployeeName,
                    EmployeePayRollType = y.Key.EmployeePayRollType,
                    RegularBilliableHours = y.Sum(x => x.RegularBilliableHours),
                    RegularUnBilliableHours = y.Sum(x => x.RegularUnBilliableHours),
                    RegularRate = y.FirstOrDefault().RegularRate,
                    OvertimeBilliableHours = y.Sum(x => x.OvertimeBilliableHours),
                    OvertimeUnBilliableHours = y.Sum(x => x.OvertimeUnBilliableHours),
                    OvertimeRate = y.FirstOrDefault().OvertimeRate,
                    PTOHours = y.Sum(x => x.PTOHours),
                    PerDiemTotal = y.Sum(x => x.PerDiemTotal),
                    MileageTotal = y.Sum(x => x.MileageTotal)

                }).ToList();

                timeSheetDetailViewModelData.Data = TimeSheetDataLst;
                foreach (var item in timeSheetDetailViewModelData.Data)
                {
                    item.PayScheduleDetailId = searchRequest.PayScheduleDetailId;
                }
                response.Data = timeSheetDetailViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeSheetReportRepo GetAllTimeSheetWithPay - {ex}");
                return null;
            }
        }

        public ApiResponseModel TimesheetReportPaySchedulerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.PaySchedule
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.PayScheduleName
                                    select new SelectListItem()
                                    {
                                        Text = e.PayScheduleName.Trim(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " TimesheetReportPaySchedulerNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeSheetReportRepo TimesheetReportPaySchedulerNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"TimesheetReportPaySchedulerNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
