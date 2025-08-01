using Rogue.Common.Models;
using System;

namespace Rogue.API.IRepository
{
    public interface IMasterCommonRepo
    {
        /// <summary>
        /// Get Dynamic column visible list base on it's grid name or current user
        /// </summary>
        /// <param name="gridName">Perticular page grid identifier</param>
        /// <param name="currentUserId">Current login userid</param>
        /// <returns></returns>
        ApiResponseModel GetGridViewColumnDynamic(string gridName);
    }
}
