using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class MultipleAssignAssetsViewModel
    {
        public List<AssignAssetsViewModel> AssignAssets { get; set; }

        public MultipleAssignAssetsViewModel()
        {
            AssignAssets = new List<AssignAssetsViewModel>();
        }
    }
}
