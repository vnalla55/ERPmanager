using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.DBModels;

namespace Rogue.Common.Models
{
    public class PhotoLibraryViewModel
    {
        public PhotoLibraryViewModel()
        {
            BranchLocations = new List<SelectListItem>();
            Customers = new List<SelectListItem>();
            ServiceItems = new List<SelectListItem>();
            AFEProjectNumbers = new List<SelectListItem>();
            Tags = new List<string>();
            Photos = new List<PhotoCardViewModel>(); 
        }


        public List<SelectListItem> BranchLocations { get; set; }
        public List<SelectListItem> Customers { get; set; }
        public List<SelectListItem> ServiceItems { get; set; }
        public List<SelectListItem> AFEProjectNumbers { get; set; }
        public List<string> Tags { get; set; }

        public long SelectedBranchLocationId { get; set; }
        public string SelectedBranchLocation { get; set; }
        public long SelectedCustomerId { get; set; }
        public string SelectedCustomer { get; set; }
        public Guid SelectedAFENumberId { get; set; }
        public string SelectedAFENumber { get; set; }
        public Guid SelectedServiceItemId { get; set; }
        public string SelectedServiceItem { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string SelectedTag { get; set; } 

        public List<PhotoCardViewModel> Photos { get; set; }

        public int TotalPages = 0;
        public int PageNumber = 0;
    }

    public class PhotoCardViewModel
    {
        public long ImageId { get; set; }
        public string ImageUrl { get; set; }
        public string AFENumber { get; set; }
        public string Customer { get; set; }
        public string BranchLocation { get; set; }
        public string ServiceItem { get; set; }
        public Nullable<DateTime> DateTaken { get; set; }
        public string Tags { get; set; }
        public string JobTicketNo { get; set; }
        public List<CommentViewModel> Comments { get; set; }
    }

    public class PhotoFilterViewModel
    {
        public long? BranchLocationId { get; set; } = 0;
        public long? CustomerId { get; set; } = 0;
        public string AFENumberId { get; set; } = "";
        public string ServiceItemId { get; set; } = "";
        public string Tag { get; set; } = "";
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string JobTicketId { get; set; } 
        public int PageNumber { get; set; } = 1;
    }

    public class PhotoTagModel
    {
        public long DocumentId { get; set; }
        public string Tags { get; set; }
    }


    public class CanvasModel
    {
        public string CanvasData { get; set; }
        public string FileName { get; set; }
    }

    public class PhotoCardPopModel 
    {
        List<string> Tags { get; set; } 
    }

    public class JobTicketNoSearchResult
    { 
        public Guid JobTicketId { get; set; }
        public string JobTicketNo { get; set; }
    }

    public class TagResult
    {
        public long DocumentId { get; set; }
        public string Tag { get; set; }
    }

    public class CommentModel
    {
        public string Comment { get; set; }
        public string CommentHtml { get; set; }
        public long DocumentId { get; set; }
        public string CreatedBy { get; set; } 
    }

    public class CommentViewModel
    {
        public string Comment { get; set; }
        public string CommentHtml { get; set; }
        public DateTime CreatedDate { get; set; }
        public long DocumentId { get; set; }
        public string CreatedBy { get; set; }
    }


    public class GifJobInfo
    {
        public int Progress { get; set; }
        public bool Completed { get; set; }
        public string FileUrl { get; set; }
        public string Error { get; set; }
    }

    public class GifRequest
    {
        public List<string> Urls { get; set; } = new List<string>();
        public int Fps { get; set; }
    }
}
