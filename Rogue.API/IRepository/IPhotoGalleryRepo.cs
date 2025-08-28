using Microsoft.AspNetCore.Http;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rogue.API.IRepository
{
    public interface IPhotoGalleryRepo
    {
        Task<ApiResponseModel> GetImageToEditItemAsync(long imgId);
        Task<ApiResponseModel> save(List<IFormFile> files, string documentModel);
        Task<ApiResponseModel> SearchAFEAsync(string afe);  
        Task<ApiResponseModel> SearchServiceItemAsync(string serviceItem, string afeID);
        Task<ApiResponseModel> updateItemAsync(PhotoGalleryItemUpdateModel photoGalleryItem);
    }
}
