using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<CustomerController> _logger;
        private readonly ICustomerRepo _customerRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly ICustomerForemanRepo _customerForemanRepo;
        private readonly IAFENumberRepo _afeNumberRepo;
        private readonly ILeaseLocationRepo _leaseLocationRepo;
        private readonly ICustomerPriceSheetRepo _customerPriceSheetRepo;
    

        public CustomerController(ILogger<CustomerController> logger, ICustomerPriceSheetRepo customerPriceSheetRepo, ICustomerRepo customerRepo, ILeaseLocationRepo leaseLocationRepo, IAFENumberRepo afeNumberRepo, ICustomerForemanRepo customerForemanRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _customerRepo = customerRepo;
            _customerForemanRepo = customerForemanRepo;
            _afeNumberRepo = afeNumberRepo;
            _leaseLocationRepo = leaseLocationRepo;
            _customerPriceSheetRepo = customerPriceSheetRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllCustomer

        /// <summary>
        /// Get all customer from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all customer if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllCustomer")]
        public IActionResult GetAllCustomer([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _customerRepo.GetAllCustomer(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController GetAllCustomer - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCustomerTree

        /// <summary>
        /// Get all customers with parent-child hierarchy for TreeList.
        /// </summary>
        /// <param name="request">SearchRequestModel containing filter/search parameters.</param>
        /// <returns>Flat list of customers for TreeList with parent-child linkage.</returns>
        [HttpPost]
        [Route("GetAllCustomerTree")]
        public IActionResult GetAllCustomerTree()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _customerRepo.GetAllCustomerTree(); // overload without parameters
                if (result != null)
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"CustomerController GetAllCustomerTree - {ex}");
            }

            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update customer in database.
        /// </summary>
        /// <param name="request"> <see cref="CustomerViewModel"/>The Customer model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code and if invalid input values response with bad request.
        /// - A 208 status code and if customer name already exist.
        /// - A 200 status code and response with insert or update account detail type message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        [Consumes("multipart/form-data")]
        public IActionResult Save([FromForm] CustomerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.CustomerName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                //if (!string.IsNullOrEmpty(request.Phone) && !request.Phone.All(Char.IsDigit))
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                //    return StatusCode(response.Code, response);
                //}
                if (request.IsSubCustomer==true && (!request.ParentCustomerId.HasValue || request.ParentCustomerId.Value <= 0))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.ParentCustomerIsRequired;
                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _customerRepo.IsDuplicateCustomer(request.CustomerName, request.CustomerId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Customer {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.CustomerId > 0)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _customerRepo.SaveCustomer(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get customer detail by perticular customer id from database.
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the customerId is 0 or less than 0.
        /// - A 404 status code if the customerId is invalid.
        /// - A 200 status code if the retrieval is successful, with the customer detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var cust = _customerRepo.GetCustomerNameByCustomerId(customerId);
                var customerName = "";
                if (cust != null) 
                {
                    customerName = cust.Data;
                }
                SearchRequestModel searchRequestForCustRep = new SearchRequestModel
                {
                    searchText = "",
                    request = new DataSourceRequestModel
                    {
                        Page = 1,
                        PageSize = 10,
                        Filters = new List<FilterDescriptorModel>(),
                        Sorts = new List<SortDescriptorModel>()
                    }
                };
                SearchRequestModel searchRequestForAFE = new SearchRequestModel
                {
                    searchText = "",
                    request = new DataSourceRequestModel
                    {
                        Page = 1,
                        PageSize = 10,
                        Filters = new List<FilterDescriptorModel>
                        {
                            new FilterDescriptorModel
                            {
                                Field = "CustomerName",
                                OperatorType = 8,
                                Value = customerName
                            }
                        },
                        Sorts = new List<SortDescriptorModel>()
                    }
                };
                SearchRequestModel searchRequestForLease = new SearchRequestModel
                {
                    searchText = "",
                    request = new DataSourceRequestModel
                    {
                        Page = 1,
                        PageSize = 10,
                        Filters = new List<FilterDescriptorModel>
                        {
                            new FilterDescriptorModel
                            {
                                Field = "CustomerName",
                                OperatorType = 8,
                                Value = customerName
                            }
                        },
                        Sorts = new List<SortDescriptorModel>()
                    }
                };
                SearchRequestModel searchRequestForPriceSheet = new SearchRequestModel
                {
                    searchText = "",
                    request = new DataSourceRequestModel
                    {
                        Page = 1,
                        PageSize = 10,
                        Filters = new List<FilterDescriptorModel>
                        {
                            new FilterDescriptorModel
                            {
                                Field = "CustomerName",
                                OperatorType = 8,
                                Value = customerName
                            }
                        },
                        Sorts = new List<SortDescriptorModel>()
                    }
                };
                response = _customerRepo.GetCustomer(customerId);
                var custRep = _customerForemanRepo.GetAllCustomerForeman(searchRequestForCustRep);
                var afe = _afeNumberRepo.GetAllAFENumbers(searchRequestForAFE);
                var lease = _leaseLocationRepo.GetAllLeaseLocation(searchRequestForLease);
                var pricesheet = _customerPriceSheetRepo.GetCustomerPriceSheet(customerId);
                response.Data.CustomerForeman = custRep.Data;
                response.Data.AFENumber = afe.Data;
                response.Data.LeaseLocation = lease.Data;
                response.Data.CustomerPriceSheetDetail = pricesheet.Data;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Delete customer detail by perticular customer id from database.
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the customerId is 0 or less than 0.
        /// - A 404 status code if the customerId is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerRepo.DeleteCustomer(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody]  List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!ids.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SearchRequestModel searchRequestForCustRep = new SearchRequestModel
                {
                    searchText = "",
                    request = new DataSourceRequestModel
                    {
                        Page = 1,
                        PageSize = 10,
                        Filters = new List<FilterDescriptorModel>(),
                        Sorts = new List<SortDescriptorModel>()
                    }
                };
                SearchRequestModel searchRequestForAFE = new SearchRequestModel
                {
                    searchText = "",
                    request = new DataSourceRequestModel
                    {
                        Page = 1,
                        PageSize = 10,
                        Filters = new List<FilterDescriptorModel>(),
                        Sorts = new List<SortDescriptorModel>()
                    }
                };
                SearchRequestModel searchRequestForLease = new SearchRequestModel
                {
                    searchText = "",
                    request = new DataSourceRequestModel
                    {
                        Page = 1,
                        PageSize = 10,
                        Filters = new List<FilterDescriptorModel>(),
                        Sorts = new List<SortDescriptorModel>()
                    }
                };
                var result = _customerRepo.Add();
                var custRep = _customerForemanRepo.GetAllCustomerForeman(searchRequestForCustRep);
                var afe = _afeNumberRepo.GetAllAFENumbers(searchRequestForAFE);
                var lease = _leaseLocationRepo.GetAllLeaseLocation(searchRequestForLease);
                result.CustomerForeman = custRep.Data;
                result.AFENumber = afe.Data;
                result.LeaseLocation = lease.Data;
                //result.CustomerPriceSheetDetail = _customerPriceSheetRepo.AddCustomerPriceSheetDetail(customerId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get Customer UOM Only

        /// <summary>
        /// Get customer UOM based on Customer identifier.
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is less than 0 or 0.
        /// - A 200 status code if the retrieval is successful, with customer UOM dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerUOMOnly")]
        public IActionResult GetCustomerUOMOnly(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _customerRepo.GetCustomerUOMOnly(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"PerDiemSettingController GetCustomerUOMOnly - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ImportExcelSave
        /// <summary>
        /// Imports and saves a list of cutomer price from an Excel file.
        /// </summary>
        /// <param name="request">A list of <see cref="CustomerPriceSheetDetailListViewModel"/> representing the holidays to be imported and saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the import operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the import process.
        /// </returns>
        [HttpPost]
        [Route("ImportExcelSave")]
        public async Task<IActionResult> ImportExcelSave([FromBody] List<CustomerViewModelExcelViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = await _customerRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
