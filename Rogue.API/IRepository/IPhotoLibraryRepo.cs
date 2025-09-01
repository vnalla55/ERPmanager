using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Rogue.Common.Models;

namespace Rogue.API.IRepository
{
    public interface IPhotoLibraryRepo
    {
        PhotoLibraryViewModel GetImagesByFilters(PhotoFilterViewModel request);

        PhotoLibraryViewModel FillCustomerMappingData(long branchLocationId);

        PhotoLibraryViewModel FillAFEMappingData(long branchLocationId, long customerId);

        PhotoLibraryViewModel FillServiceMappingData(Guid AFENumberId);
        ApiResponseModel SaveTags(PhotoTagModel tagModel);
        ApiResponseModel GetTagsAndCommentsByDocumentId(long documentId);
        ApiResponseModel SearchTagsByTxt(string q, int page = 1); 
        Task<ApiResponseModel> SearchJobTicketNo(string q, int v);
        Task<ApiResponseModel> GetUserAsync(string txt);
        Task<ApiResponseModel> SaveCommentAsync(CommentModel commentModel);
    }
}
