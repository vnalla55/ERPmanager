using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
namespace Rogue.API.Repository
{
    public interface IPaymentTermRepo
    {
        /// <summary>
        /// Insert or update payment cycle in database.
        /// </summary>
        /// <param name="request"><see cref="PaymentTermViewModel"/>The PaymentTerm model.</param>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePaymentTerm(PaymentTermViewModel request, Guid currentUserId);

        /// <summary>
        /// Insert or update customer payment cycle in database.
        /// </summary>
        /// <param name="request"><see cref="PaymentTermViewModel"/>The PaymentTerm model.</param>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CustomerSavePaymentTerm(PaymentTermViewModel request, Guid currentUserId);

        /// <summary>
        /// Get all payment terms method from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPaymentTerms(SearchRequestModel searchRequest);

        /// <summary>
        /// Insert or update equipment payment Terms method in database.
        /// </summary>
        /// <param name="request"><see cref="ConfigPaymentTermViewModel"/>The ConfigPaymentTermViewModel model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> SavePaymentTerm(ConfigPaymentTermViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete payment method by perticular payment Term id from database.
        /// </summary>
        /// <param name="id">The DeletePaymentTerm identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> DeletePaymentTerm(Guid id);


        /// <summary>
        /// Check afenumber duplicate exist or not in database
        /// </summary>
        /// <param name="id">The id identifier.</param>
        /// <param name="name">The name identifier.</param>
        /// <returns>if exist then return true else false</returns>
        ApiResponseModel IsDuplicatePaymentTermsName(string name, Guid id);


        ApiResponseModel GetPaymentTermsbyId(Guid Id);


    }

    public class PaymentTermRepo : IPaymentTermRepo
    {
        private readonly ILogger<PaymentTermRepo> _logger;
        public RogueDbContext db;
        private readonly IBillDotComRepository _BillDotComRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public PaymentTermRepo(ILogger<PaymentTermRepo> logger, RogueDbContext _db, IBillDotComRepository billDotComRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _BillDotComRepository = billDotComRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel SavePaymentTerm(PaymentTermViewModel request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsDuplicate = false;
                if (request.PaymentCycleId != Guid.Empty)
                    IsDuplicate = db.PaymentCycle.Any(p => p.PaymentCycleName == request.PaymentTermName && p.VendorId == request.VendorId && p.PaymentCycleId != request.PaymentCycleId && p.Status != (int)StatusEnum.Deleted);
                else
                    IsDuplicate = db.PaymentCycle.Any(p => p.PaymentCycleName == request.PaymentTermName && p.VendorId == request.VendorId && p.Status != (int)StatusEnum.Deleted);
                if (IsDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Payment Term Name {CommonString.AlreadyExist}";
                    return response;
                }
                PaymentCycle paymentTerm;
                if (request.PaymentCycleId != Guid.Empty)//Update
                {
                    paymentTerm = db.PaymentCycle.FirstOrDefault(p => p.PaymentCycleId == request.PaymentCycleId);
                    paymentTerm.UpdatedBy = currentUserId;
                    paymentTerm.UpdatedDate = DateTime.Now;
                    db.Entry(paymentTerm).State = EntityState.Modified;
                }
                else //Insert
                {
                    paymentTerm = new PaymentCycle
                    {
                        CreatedBy = currentUserId,
                        CreatedDate = DateTime.Now,
                        Status = (int)StatusEnum.Active
                    };
                    db.PaymentCycle.Add(paymentTerm);
                }
                paymentTerm.PaymentCycleName = request.PaymentTermName;
                paymentTerm.VendorId = request.VendorId;
                db.SaveChanges();

                response.Message = $"Payment Term {CommonString.SaveMsg}";
                response.Data = paymentTerm.PaymentCycleId;
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Payment Term {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel CustomerSavePaymentTerm(PaymentTermViewModel request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsDuplicate = false;
                if (request.PaymentCycleId != Guid.Empty)
                    IsDuplicate = db.CustomerPaymentCycle.Any(p => p.PaymentCycleName == request.PaymentTermName && p.CustomerId == request.VendorId && p.PaymentCycleId != request.PaymentCycleId && p.Status != (int)StatusEnum.Deleted);
                else
                    IsDuplicate = db.CustomerPaymentCycle.Any(p => p.PaymentCycleName == request.PaymentTermName && p.CustomerId == request.VendorId && p.Status != (int)StatusEnum.Deleted);
                if (IsDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Payment Term Name {CommonString.AlreadyExist}";
                    return response;
                }
                CustomerPaymentCycle paymentTerm;
                if (request.PaymentCycleId != Guid.Empty)//Update
                {
                    paymentTerm = db.CustomerPaymentCycle.FirstOrDefault(p => p.PaymentCycleId == request.PaymentCycleId);
                    paymentTerm.UpdatedBy = currentUserId;
                    paymentTerm.UpdatedDate = DateTime.Now;
                    db.Entry(paymentTerm).State = EntityState.Modified;
                }
                else //Insert
                {
                    paymentTerm = new CustomerPaymentCycle
                    {
                        CreatedBy = currentUserId,
                        CreatedDate = DateTime.Now,
                        Status = (int)StatusEnum.Active
                    };
                    db.CustomerPaymentCycle.Add(paymentTerm);
                }
                paymentTerm.PaymentCycleName = request.PaymentTermName;
                paymentTerm.CustomerId = request.VendorId;
                db.SaveChanges();

                response.Message = $"Payment Term {CommonString.SaveMsg}";
                response.Data = paymentTerm.PaymentCycleId;
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Payment Term {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        #region  Configuration  Payment Term
        public ApiResponseModel GetAllPaymentTerms(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ConfigPaymentTermViewModelData paymentTermsData = new ConfigPaymentTermViewModelData();
                IQueryable<ConfigPaymentTermViewModel> paymentTerms = (from p in db.PaymentTerms
                                                                       where p.Status == (int)StatusEnum.Active
                                                                       select new ConfigPaymentTermViewModel()
                                                                       {
                                                                           Id = p.id,
                                                                           Name = p.name,
                                                                           NetDue = p.netDue
                                                                       });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    paymentTerms = paymentTerms.Where(e => e.Name.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                paymentTerms = paymentTerms.ApplyFiltering(searchRequest.request.Filters);
                paymentTermsData.Total = paymentTerms.Count();
                paymentTerms = paymentTerms.ApplySorting(searchRequest.request.Sorts);
                paymentTerms = paymentTerms.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                paymentTermsData.Data = paymentTerms.ToList();
                response.Data = paymentTermsData;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PaymentTermRepo GetAllPaymentTerms - {ex}");

                return null;
            }
        }

        public async Task<ApiResponseModel> SavePaymentTerm(ConfigPaymentTermViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PaymentTerms paymentTerm;
                if (request.Id != Guid.Empty)//Update
                {
                    paymentTerm = db.PaymentTerms.FirstOrDefault(p => p.id == request.Id);
                    paymentTerm.updatedTime = request.UpdatedDate;
                    db.Entry(paymentTerm).State = EntityState.Modified;
                }
                else //Insert
                {
                    paymentTerm = new PaymentTerms
                    {
                        id = Guid.NewGuid(),
                        createdTime = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.PaymentTerms.Add(paymentTerm);
                }
                paymentTerm.name = request.Name;
                paymentTerm.netDue = request.NetDue;

                db.SaveChanges();

                var apiResponse = await _BillDotComRepository.PaymentTermsSaveBillCom(request, paymentTerm.billComId);
                if (!string.IsNullOrEmpty(apiResponse?.response_data?.id))
                {
                    paymentTerm.billComId = apiResponse?.response_data?.id;
                    db.SaveChanges();
                    
                }
                response.Message = $"Payment Term {CommonString.SaveMsg}";
                response.Data = paymentTerm.id;



            }
            catch (Exception ex)
            {
                _logger.LogError($"PaymentTermRepo SavePaymentTerm - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Payment Term {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public async Task<ApiResponseModel> DeletePaymentTerm(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var paymentTerm =await db.PaymentTerms.FirstOrDefaultAsync(s => s.id == id);
                if (paymentTerm != null)
                {
                    paymentTerm.Status = (int)StatusEnum.Deleted;
                    db.Entry(paymentTerm).State = EntityState.Modified;
                    db.SaveChanges();
                    //await _BillDotComRepository.PaymentTermsDeleteBillCom(paymentTerm.billComId);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"PaymentTermRepo DeletePaymentTerm - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public ApiResponseModel IsDuplicatePaymentTermsName(string name, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                if (!string.IsNullOrEmpty(name))
                {
                    name = name.Trim().ToLower();
                }
                bool Isdup = db.PaymentTerms.Any(s => s.name.ToLower() == name && s.id != id && s.Status== (int)StatusEnum.Active);


                response.Data = Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PaymentTermRepo IsDuplicatePaymentTermsName - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public ApiResponseModel GetPaymentTermsbyId(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                response.Data = db.PaymentTerms.FirstOrDefault(s => s.id == id);

            }
            catch (Exception ex)
            {
                _logger.LogError($"PaymentTermRepo GetPaymentTermsbyId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        #endregion
    }
}
