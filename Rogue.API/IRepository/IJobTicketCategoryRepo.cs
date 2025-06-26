using Rogue.Common.Models;

namespace Rogue.API.IRepository
{
    public interface IJobTicketCategoryRepo
    {
        /// <summary>
        /// Get all job ticket from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJobTicketCategories(SearchRequestModel searchRequest);
        ApiResponseModel GetJobTicketCategory(string Id);
        JobTicketCategoryViewModel Add();
        ApiResponseModel SaveJobTicketCategory(JobTicketCategoryViewModel request, string changesMadeBy);
    }
}
