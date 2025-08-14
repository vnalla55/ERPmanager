using System;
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
        ApiResponseModel GetTagsByDocumentId(long documentId);
        ApiResponseModel SearchTagsByTxt(string q, int page = 1);
    }
}
