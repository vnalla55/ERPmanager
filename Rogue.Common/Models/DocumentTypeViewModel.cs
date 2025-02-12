using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class DocumentTypeViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string DocumentTypeName { get; set; }

        public Nullable<Guid> DocumentLocationId { get; set; }

        public string DocumentLocation { get; set; }

        public List<SelectListItem> ListOfDocumentLocation { get; set; }

        public DocumentTypeViewModel()
        {
            ListOfDocumentLocation = new List<SelectListItem>();
        }
    }

    public class DocumentTypeViewModelData
    {
        public List<DocumentTypeViewModel> Data { get; set; }

        public int Total { get; set; }
    }
}
