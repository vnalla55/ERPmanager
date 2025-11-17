using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectDetailViewModel
    {
        public Guid ProjectId { get; set; } //For Saving Record

        public decimal SubTotalRawUnitCost { get; set; }

        public decimal SubTotalPrice { get; set; }

        public decimal TotalRawUnitCost { get; set; }

        public decimal TotalPriceToCustomer { get; set; }

        public List<ProjectBidItemListViewModel> projectBidItemListViewModels { get; set; }

        public bool IsSaveAsDraft { get; set; }

        public string SaveAsTemplate { get; set; }

        public Guid TemplateBidId { get; set; }

        public string TemplateName { get; set; }

        public List<SelectListItem> ListOfTemplate { get; set; }

        public List<SelectListItem> ListOfSaveAsTemplate { get; set; }

        public Guid TemplateProjectId { get; set; } //For Loading Template
        public string RedirectLocation { get; set; }

        public ProjectDetailViewModel()
        {
            projectBidItemListViewModels = new List<ProjectBidItemListViewModel>();
            ListOfTemplate = new List<SelectListItem>();
            ListOfSaveAsTemplate = new List<SelectListItem>();
        }
    }
}
